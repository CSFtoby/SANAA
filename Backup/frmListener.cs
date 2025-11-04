using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OracleClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Diagnostics;
//
using System.Net;
using System.Net.Sockets;
using System.Threading;
using Aviad.Utils.Communication.Core;
using System.Xml;
using System.Web.Mail;
using System.Net.NetworkInformation;
using System.IO;

namespace Pry_SANAA_Interface
{
    public partial class frmListener : Form
    {
        string vl_enter = "\n";


        int vl_secuencia_pub = 0;
        int vl_operacion_pub = 1; //(0) Consulta, (1) Pago, (2) Reversion
        bool vl_conectado_db = false;
        ClientTerminal m_terminal = new ClientTerminal();

        int vl_cant_trans_send = 0;
        int vl_cant_trans_successfull_dia = 0;
        int vl_cant_trans_failure_dia = 0;
        int vl_cant_trans_failure_tmp = 0;

        int vl_cant_ping_router_failure = 0;
        int vl_cant_ping_host_failure = 0;
        int vl_cant_intentos_restabler_comun = 0;

        bool vl_semafaro = rojo;
        const bool rojo = false;
        const bool verde = true;

        public frmListener()
        {
            string modulename = Process.GetCurrentProcess().MainModule.ModuleName;
            string procname = System.IO.Path.GetFileNameWithoutExtension(modulename);
            if (Process.GetProcessesByName(procname).Length>1)
            {
                Application.Exit();
            }
            InitializeComponent();
            m_terminal.Connected += m_TerminalClient_Connected;
            m_terminal.Disconncted += m_TerminalClient_ConnectionDroped;
            m_terminal.MessageRecived += m_TerminalClient_MessageRecived;                                   

        }
        private void frmListener_Load(object sender, EventArgs e)
        {
            p_generar_log(DateTime.Now.ToString() + " Se abrió la aplicación.");

            p_recuperar_configuracion();
            InterfaceSANAA.vl_user = textBox_usuario_oracle.Text;
            InterfaceSANAA.vl_pass = textBox_contrasena_oracle.Text;
            InterfaceSANAA.vl_tnsnames = textBox_service_name.Text;

            label_logrouter.Text="Ping de Test al equipo "+txtIp_router.Text +" (Router "+txtProveedor_enlace.Text.Trim()+")";
            label_loghost.Text = "Ping de Test al equipo host " + txtIPAddress.Text;

            StatusLabel1.Text = ":: Usuario " + InterfaceSANAA.vl_user + "@" + InterfaceSANAA.vl_tnsnames;
            this.Text = this.Text + StatusLabel1.Text;
        }


        private void verificar_peticiones()
        {
            try
            {
                if (vl_semafaro == verde)
                {
                    if (InterfaceSANAA.connOracle.State.ToString().ToUpper() == "CLOSED")
                    {
                        InterfaceSANAA.connOracle.Open();
                    }
                    string sql = "select * from av_sanaa_envios where enviado_b='N' and expirada_b='N' and rownum=1 ORDER by secuencia";
                    OracleCommand cmd = new OracleCommand(sql, InterfaceSANAA.connOracle);
                    cmd.CommandType = CommandType.Text;
                    OracleDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {                        
                        if (vl_semafaro == verde)
                        {
                            p_semafaro(rojo);

                            if (int.Parse(dr["operacion"].ToString()) == 0)
                            {
                                p_enviar_trama_a_socket(dr["trama_enviada"].ToString(),
                                                        int.Parse(dr["secuencia"].ToString()),
                                                        int.Parse(dr["operacion"].ToString()));
                            }
                            if (int.Parse(dr["operacion"].ToString()) == 1)
                            {
                                p_enviar_trama_a_socket(dr["trama_enviada"].ToString(),
                                                        int.Parse(dr["secuencia"].ToString()),
                                                        int.Parse(dr["operacion"].ToString()));
                            }
                            if (int.Parse(dr["operacion"].ToString()) == 2)
                            {
                                p_enviar_trama_a_socket(dr["trama_enviada"].ToString(),
                                                        int.Parse(dr["secuencia"].ToString()),
                                                        int.Parse(dr["operacion"].ToString()));
                            }
                        }
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                p_generar_log(" Error en verificar_peticiones" + ex.Message + vl_enter);
            }
        }

        private void p_enviar_trama_a_socket(string pa_trama, int pa_secuencia, int pa_operacion)
        {
            p_contar_actividad("sending", pa_secuencia);
            p_generar_log("----------------------------------------------------------------------------------------------------------------------");
            int  vl_intentos=0;
            bool vl_resultado_trans = false;

            while (++vl_intentos <= 3)
            {
                if (p_conectar_socket() == true)
                {
                    m_terminal.SendMessage(pa_trama);
                    timer_ciclo_vida_trans.Enabled = true;
                    p_generar_log(pa_trama);
                    act_peticion_como_enviada(pa_secuencia);
                    vl_secuencia_pub = pa_secuencia;
                    vl_operacion_pub = pa_operacion;
                    vl_resultado_trans = true;
                    break;
                }
                else
                {
                    p_generar_log(DateTime.Now.ToString() + " Inteface SANAA - Conexion al socket falló - Intento " + vl_intentos.ToString());
                    vl_resultado_trans = false;
                    Thread.Sleep(1500);
                }
            }
            if (vl_resultado_trans)
            {
                p_contar_actividad("successful", pa_secuencia);
            }
            else
            {
                p_contar_actividad("failure", pa_secuencia);
                act_peticion_como_expirada(pa_secuencia);
                p_semafaro(verde);
            }                        
        }
        private bool p_conectar_socket()
        {
            try
            {
                string szIPSelected = txtIPAddress.Text;
                string szPort = txtPort.Text;
                int alPort = System.Convert.ToInt16(szPort, 10);
                IPAddress remoteIPAddress = System.Net.IPAddress.Parse(szIPSelected);
                m_terminal.Connect(remoteIPAddress, alPort);
                return true;
            }
            catch (SocketException se)
            {
                p_generar_log(DateTime.Now.ToString() + " Socket no disponible..." + vl_enter + se.Message);
                //timer_peticiones.Enabled = false;
                return false;
            }
        }
        private void p_desconectar_socket()
        {
            m_terminal.Close();
        }      
        void m_TerminalClient_Connected(Socket socket)
        {
            m_terminal.StartListen();
            button_iniciar.Enabled = false;
            button_detener.Enabled = true;
            p_generar_log(DateTime.Now.ToString() + "Conectado al socket");
        }
        void m_TerminalClient_ConnectionDroped(Socket socket)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new TCPTerminal_DisconnectDel(m_TerminalClient_ConnectionDroped), socket);
                return;
            }
            p_generar_log(DateTime.Now.ToString() + " Desconectado del socket por el host remoto.");
            p_semafaro(verde);
        }
        void m_TerminalClient_MessageRecived(string p_message)
        {
            timer_ciclo_vida_trans.Enabled = false;
            int vl_secuencia = 0;
            int vl_errornum;
            string vl_codcomer;
            string vl_codrespuesta;
            string vl_texto;

            try
            {
                p_generar_log("");
                p_generar_log(p_message);
                if (p_message.Substring(2, 3) == "xml")
                {
                    DataSet dsXML = new DataSet();
                    string xmlData = p_message;
                    System.IO.StringReader xmlSR = new System.IO.StringReader(xmlData);
                    dsXML.ReadXml(xmlSR, XmlReadMode.InferSchema);

                    vl_errornum = int.Parse(dsXML.Tables[0].Rows[0]["errorcode"].ToString());

                    
                    if (vl_errornum == 0 || vl_errornum==35)
                    {
                        vl_secuencia = int.Parse(dsXML.Tables[0].Rows[0]["bcid"].ToString());
                        try
                        {
                            act_resp_operacion_consulta(vl_secuencia,
                                                        vl_errornum,
                                                        p_message,
                                                        dsXML.Tables[0].Rows[0]["nombre"].ToString(),
                                                        dsXML.Tables[0].Rows[0]["dir1"].ToString(),
                                                        dsXML.Tables[0].Rows[0]["dir2"].ToString(),
                                                        dsXML.Tables[0].Rows[0]["cat"].ToString(),
                                                        dsXML.Tables[0].Rows[0]["subcat"].ToString(),
                                                        int.Parse(dsXML.Tables[0].Rows[0]["aviso"].ToString()),
                                                        dsXML.Tables[0].Rows[0]["pagado"].ToString(),
                                                        int.Parse(dsXML.Tables[0].Rows[0]["lect_act"].ToString()),
                                                        int.Parse(dsXML.Tables[0].Rows[0]["lect_ant"].ToString()),
                                                        int.Parse(dsXML.Tables[0].Rows[0]["consumo"].ToString()),
                                                        dsXML.Tables[0].Rows[0]["periodo"].ToString(),
                                                        float.Parse(dsXML.Tables[0].Rows[0]["agua"].ToString()),
                                                        float.Parse(dsXML.Tables[0].Rows[0]["alcan"].ToString()),
                                                        float.Parse(dsXML.Tables[0].Rows[0]["mora"].ToString()),
                                                        float.Parse(dsXML.Tables[0].Rows[0]["desc"].ToString()),
                                                        float.Parse(dsXML.Tables[0].Rows[0]["saldop"].ToString()),
                                                        float.Parse(dsXML.Tables[0].Rows[0]["totpa"].ToString()));
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                    else
                    {
                        vl_errornum = int.Parse(dsXML.Tables[0].Rows[0]["errorcode"].ToString());
                        //vl_codcomer = dsXML.Tables[0].Rows[0]["codcomer"].ToString();
                        act_resp_consulta_con_error(vl_errornum, p_message, vl_secuencia_pub);
                    }
                }
                // No xml
                else
                {
                    vl_texto = p_message.TrimStart(' ');
                    vl_secuencia = int.Parse(vl_texto.Substring(0, 20));
                    vl_codrespuesta = vl_texto.Substring(20, 3);
                    if (vl_operacion_pub == 1)
                    {
                        act_resp_operacion_pago(vl_secuencia, int.Parse(vl_codrespuesta), vl_texto);
                        if (vl_codrespuesta == "000")
                        {
                            Insertar_pago_sanaa(vl_secuencia);
                            vl_operacion_pub = 0;
                        }
                    }
                    if (vl_operacion_pub == 2)
                    {
                        act_resp_operacion_reversion(vl_secuencia, int.Parse(vl_codrespuesta), vl_texto);
                        if (vl_codrespuesta == "000")
                        {
                            act_reversion_av_pagos_sanaa(vl_secuencia);
                            vl_operacion_pub = 0;
                        }
                    }
                }
                p_desconectar_socket();
                p_semafaro(verde);
            }
            catch (Exception ex)
            {
                p_generar_log(ex.Message);
                //Aqui no se habia puesto el samaforo nuevamente en verde y no volvia a enviar transaccion
                p_semafaro(verde);
            }
        }

        #region M e t o d o s  y  P r o c.  ORACLE

        private void Insertar_pago_sanaa(int pa_secuencia)
        {

            try
            {
                if (InterfaceSANAA.connOracle.State.ToString().ToUpper() == "CLOSED")
                {
                    InterfaceSANAA.connOracle.Open();
                }
                string sql = "INSERT INTO av_pagos_sanaa (secuencia,codigo_agencia,usuario,fecha,hora,codigo_comercial,aviso,periodo,lectura_actual,lectura_anterior,consumo,agua,alcantarillado,reservado,mora,descuento_jubilado,saldo_pendiente,total_pagar,secuencia_movimiento_caja,situacion_movimiento) ";
                sql = sql + " SELECT :p_sec,codigo_agencia,usuario,fecha_agencia,sysdate,codigo_comercial,aviso,periodo,lectura_actual,lectura_anterior,consumo,agua,alcantarillado,reservado,mora,descuento_jubilado,saldo_pendiente,total_pagar,f_obt_sec_mov_pago_sanaa(:p_sec),1";
                sql = sql + "  FROM av_sanaa_envios ";
                sql = sql + "  where secuencia = (select secuencia_origen from av_sanaa_envios where secuencia=:p_sec)";

                OracleCommand cmd = new OracleCommand(sql, InterfaceSANAA.connOracle);
                cmd.CommandType = CommandType.Text;

                OracleParameter p_sec = new OracleParameter("p_sec", OracleType.Int32);
                cmd.Parameters.Add(p_sec);
                p_sec.Direction = ParameterDirection.Input;
                p_sec.Value = pa_secuencia;

                OracleDataReader dr = cmd.ExecuteReader();

            }
            catch (Exception ex)
            {
                p_generar_log(" Error en proce Insertas_pago_asp :" + ex.Message);
            }
        }
        private void act_peticion_como_enviada(int pa_secuencia)
        {
            try
            {
                if (InterfaceSANAA.connOracle.State.ToString().ToUpper() == "CLOSED")
                {
                    InterfaceSANAA.connOracle.Open();
                }
                string sql = "UPDATE av_sanaa_envios set ";
                sql = sql + "        enviado_b         ='S'";
                sql = sql + "  where secuencia=:p_sec";

                OracleCommand cmd = new OracleCommand(sql, InterfaceSANAA.connOracle);
                cmd.CommandType = CommandType.Text;

                OracleParameter p_sec = new OracleParameter("p_sec", OracleType.Int32);
                cmd.Parameters.Add(p_sec);
                p_sec.Direction = ParameterDirection.Input;
                p_sec.Value = pa_secuencia;

                OracleDataReader dr = cmd.ExecuteReader();
            }
            catch (Exception ex)
            {
                p_generar_log("Error en act_peticion_como_enviada : " + ex.Message);
            }
        }
        private void act_resp_operacion_pago(int pa_secuencia, int pa_errornum, string pa_trama_recibida)
        {
            try
            {
                if (InterfaceSANAA.connOracle.State.ToString().ToUpper() == "CLOSED")
                {
                    InterfaceSANAA.connOracle.Open();
                }
                string sql = "UPDATE av_sanaa_envios set ";
                sql = sql + "        errornum          =:p_errornum, ";
                sql = sql + "        trama_recibida    =:p_trama_recibida, ";
                sql = sql + "        enviado_b         ='S'";
                sql = sql + "  where enviado_b is not null ";
                sql = sql + "    and secuencia=:p_sec";

                OracleCommand cmd = new OracleCommand(sql, InterfaceSANAA.connOracle);
                cmd.CommandType = CommandType.Text;

                OracleParameter p_sec = new OracleParameter("p_sec", OracleType.Int32);
                cmd.Parameters.Add(p_sec);
                p_sec.Direction = ParameterDirection.Input;
                p_sec.Value = pa_secuencia;

                OracleParameter p_errornum = new OracleParameter("p_errornum", OracleType.Int32);
                cmd.Parameters.Add(p_errornum);
                p_errornum.Direction = ParameterDirection.Input;
                p_errornum.Value = pa_errornum;

                OracleParameter p_trama_recibida = new OracleParameter("p_trama_recibida", OracleType.VarChar, 2000);
                cmd.Parameters.Add(p_trama_recibida);
                p_trama_recibida.Direction = ParameterDirection.Input;
                p_trama_recibida.Value = pa_trama_recibida;

                OracleDataReader dr = cmd.ExecuteReader();

            }
            catch (Exception ex)
            {
                p_generar_log("Actualizar_respuesta_socket :" + ex.Message);
            }
        }
        private void act_resp_consulta_con_error(int pa_errornum, string pa_trama_recibida, int pa_secuencia)
        {

            try
            {
                if (InterfaceSANAA.connOracle.State.ToString().ToUpper() == "CLOSED")
                {
                    InterfaceSANAA.connOracle.Open();
                }
                string sql = "UPDATE av_sanaa_envios set ";
                sql = sql + "       errornum          =:p_errornum, ";
                sql = sql + "       trama_recibida    =:p_trama_recibida, ";
                sql = sql + "       enviado_b         ='S' ";
                sql = sql + " where secuencia=:p_secuecnia ";

                OracleCommand cmd = new OracleCommand(sql, InterfaceSANAA.connOracle);
                cmd.CommandType = CommandType.Text;

                OracleParameter p_errornum = new OracleParameter("p_errornum", OracleType.Int32);
                cmd.Parameters.Add(p_errornum);
                p_errornum.Direction = ParameterDirection.Input;
                p_errornum.Value = pa_errornum;

                OracleParameter p_trama_recibida = new OracleParameter("p_trama_recibida", OracleType.VarChar, 2000);
                cmd.Parameters.Add(p_trama_recibida);
                p_trama_recibida.Direction = ParameterDirection.Input;
                p_trama_recibida.Value = pa_trama_recibida;

                OracleParameter p_secuencia = new OracleParameter("p_secuecnia", OracleType.Int32);
                cmd.Parameters.Add(p_secuencia);
                p_secuencia.Direction = ParameterDirection.Input;
                p_secuencia.Value = pa_secuencia;

                OracleDataReader dr = cmd.ExecuteReader();
            }
            catch (Exception ex)
            {
                p_generar_log("Actualizar_respuesta_socket :" + ex.Message + vl_enter);
            }
        }
        private void act_resp_operacion_reversion(int pa_secuencia, int pa_errornum, string pa_trama_recibida)
        {
            try
            {
                if (InterfaceSANAA.connOracle.State.ToString().ToUpper() == "CLOSED")
                {
                    InterfaceSANAA.connOracle.Open();
                }
                string sql = "UPDATE av_sanaa_envios set ";
                sql = sql + "        errornum          =:p_errornum, ";
                sql = sql + "        trama_recibida    =:p_trama_recibida, ";
                sql = sql + "        enviado_b         ='S'";
                sql = sql + "  where enviado_b is not null ";
                sql = sql + "    and secuencia=:p_sec";

                OracleCommand cmd = new OracleCommand(sql, InterfaceSANAA.connOracle);
                cmd.CommandType = CommandType.Text;

                OracleParameter p_sec = new OracleParameter("p_sec", OracleType.Int32);
                cmd.Parameters.Add(p_sec);
                p_sec.Direction = ParameterDirection.Input;
                p_sec.Value = pa_secuencia;

                OracleParameter p_errornum = new OracleParameter("p_errornum", OracleType.Int32);
                cmd.Parameters.Add(p_errornum);
                p_errornum.Direction = ParameterDirection.Input;
                p_errornum.Value = pa_errornum;

                OracleParameter p_trama_recibida = new OracleParameter("p_trama_recibida", OracleType.VarChar, 2000);
                cmd.Parameters.Add(p_trama_recibida);
                p_trama_recibida.Direction = ParameterDirection.Input;
                p_trama_recibida.Value = pa_trama_recibida;

                OracleDataReader dr = cmd.ExecuteReader();
            }
            catch (Exception ex)
            {
                p_generar_log("Actualizar_respuesta_socket :" + ex.Message);
            }
        }
        private void act_reversion_av_pagos_sanaa(int pa_secuencia)
        {
            try
            {
                if (InterfaceSANAA.connOracle.State.ToString().ToUpper() == "CLOSED")
                {
                    InterfaceSANAA.connOracle.Open();
                }
                string sql = "UPDATE av_pagos_sanaa SET situacion_movimiento=5 where secuencia=:p_sec";
                OracleCommand cmd = new OracleCommand(sql, InterfaceSANAA.connOracle);
                cmd.CommandType = CommandType.Text;

                OracleParameter p_sec = new OracleParameter("p_sec", OracleType.Int32);
                cmd.Parameters.Add(p_sec);
                p_sec.Direction = ParameterDirection.Input;
                p_sec.Value = pa_secuencia;

                OracleDataReader dr = cmd.ExecuteReader();
            }
            catch (Exception ex)
            {
                p_generar_log(" Error en proce actualizar_pago_asp :" + ex.Message);
            }
        }
        private void act_peticion_como_expirada(int pa_secuencia)
        {
            try
            {
                if (InterfaceSANAA.connOracle.State.ToString().ToUpper() == "CLOSED")
                {
                    InterfaceSANAA.connOracle.Open();
                }
                string sql = "UPDATE av_sanaa_envios set ";
                sql = sql + "        expirada_b         ='S'";
                sql = sql + "  where secuencia=:p_sec";

                OracleCommand cmd = new OracleCommand(sql, InterfaceSANAA.connOracle);
                cmd.CommandType = CommandType.Text;

                OracleParameter p_sec = new OracleParameter("p_sec", OracleType.Int32);
                cmd.Parameters.Add(p_sec);
                p_sec.Direction = ParameterDirection.Input;
                p_sec.Value = pa_secuencia;
                OracleDataReader dr = cmd.ExecuteReader();
            }
            catch (Exception ex)
            {
                p_generar_log("Error en act_peticion_como_enviada : " + ex.Message);

            }
        }        
        private void act_resp_operacion_consulta(int pa_secuencia, int pa_errornum, string pa_trama_recibida, string pa_nombre, string pa_dir1, string pa_dir2, string pa_cat,
                                                 string pa_subcat, int pa_aviso, string pa_pagado, int pa_lect_act, int pa_lect_ant, int pa_consumo, string pa_periodo, float pa_agua,
                                                 float pa_alcantarillado, float pa_mora, float pa_descuento_jubilado, float pa_saldo_pendiente, float pa_total_pagar)
        {
            try
            {
                if (InterfaceSANAA.connOracle.State.ToString().ToUpper() == "CLOSED")
                {
                    InterfaceSANAA.connOracle.Open();
                }
                string sql = "UPDATE av_sanaa_envios set ";
                sql = sql + "        errornum          =:p_errornum, ";
                sql = sql + "        trama_recibida    =:p_trama_recibida, ";
                sql = sql + "        enviado_b         ='S', ";
                sql = sql + "        nombre_cliente    =:p_nombre_cliente, ";
                sql = sql + "        direccion_1       =:p_dir1, ";
                sql = sql + "        direccion_2       =:p_dir2, ";
                sql = sql + "        categoria         =:p_cat, ";
                sql = sql + "        sub_categoria     =:p_subcat, ";
                sql = sql + "        aviso             =:p_aviso, ";
                sql = sql + "        pagado            =:p_pagado, ";
                sql = sql + "        lectura_actual    =:p_lect_act, ";
                sql = sql + "        lectura_anterior  =:p_lect_ant, ";
                sql = sql + "        consumo           =:p_consumo, ";
                sql = sql + "        periodo           =:p_periodo, ";
                sql = sql + "        agua              =:p_agua, ";
                sql = sql + "        alcantarillado    =:p_alcantarillado, ";
                sql = sql + "        mora              =:p_mora, ";
                sql = sql + "        descuento_jubilado=:p_desc_jubilado, ";
                sql = sql + "        saldo_pendiente   =:p_saldo_pendiente, ";
                sql = sql + "        total_pagar       =:p_tot_pag ";
                sql = sql + "  where enviado_b is not null ";
                sql = sql + "    and secuencia=:p_sec";

                OracleCommand cmd = new OracleCommand(sql, InterfaceSANAA.connOracle);
                cmd.CommandType = CommandType.Text;

                OracleParameter p_sec = new OracleParameter("p_sec", OracleType.Int32);
                cmd.Parameters.Add(p_sec);
                p_sec.Direction = ParameterDirection.Input;
                p_sec.Value = pa_secuencia;

                OracleParameter p_errornum = new OracleParameter("p_errornum", OracleType.Int32);
                cmd.Parameters.Add(p_errornum);
                p_errornum.Direction = ParameterDirection.Input;
                p_errornum.Value = pa_errornum;

                OracleParameter p_trama_recibida = new OracleParameter("p_trama_recibida", OracleType.VarChar, 2000);
                cmd.Parameters.Add(p_trama_recibida);
                p_trama_recibida.Direction = ParameterDirection.Input;
                p_trama_recibida.Value = pa_trama_recibida;

                OracleParameter p_nombre_cliente = new OracleParameter("p_nombre_cliente", OracleType.VarChar, 100);
                cmd.Parameters.Add(p_nombre_cliente);
                p_nombre_cliente.Direction = ParameterDirection.Input;
                p_nombre_cliente.Value = pa_nombre;

                OracleParameter p_dir1 = new OracleParameter("p_dir1", OracleType.VarChar, 100);
                cmd.Parameters.Add(p_dir1);
                p_dir1.Direction = ParameterDirection.Input;
                p_dir1.Value = pa_dir1;

                OracleParameter p_dir2 = new OracleParameter("p_dir2", OracleType.VarChar, 100);
                cmd.Parameters.Add(p_dir2);
                p_dir2.Direction = ParameterDirection.Input;
                p_dir2.Value = pa_dir2;

                OracleParameter p_cat = new OracleParameter("p_cat", OracleType.VarChar, 100);
                cmd.Parameters.Add(p_cat);
                p_cat.Direction = ParameterDirection.Input;
                p_cat.Value = pa_cat;

                OracleParameter p_subcat = new OracleParameter("p_subcat", OracleType.VarChar, 100);
                cmd.Parameters.Add(p_subcat);
                p_subcat.Direction = ParameterDirection.Input;
                p_subcat.Value = pa_subcat;

                OracleParameter p_aviso = new OracleParameter("p_aviso", OracleType.Int32);
                cmd.Parameters.Add(p_aviso);
                p_aviso.Direction = ParameterDirection.Input;
                p_aviso.Value = pa_aviso;

                OracleParameter p_pagado = new OracleParameter("p_pagado", OracleType.VarChar, 2);
                cmd.Parameters.Add(p_pagado);
                p_pagado.Direction = ParameterDirection.Input;
                p_pagado.Value = pa_pagado;

                OracleParameter p_lect_act = new OracleParameter("p_lect_act", OracleType.Int32);
                cmd.Parameters.Add(p_lect_act);
                p_lect_act.Direction = ParameterDirection.Input;
                p_lect_act.Value = pa_lect_act;

                OracleParameter p_lect_ant = new OracleParameter("p_lect_ant", OracleType.Int32);
                cmd.Parameters.Add(p_lect_ant);
                p_lect_ant.Direction = ParameterDirection.Input;
                p_lect_ant.Value = pa_lect_ant;

                OracleParameter p_consumo = new OracleParameter("p_consumo", OracleType.Int32);
                cmd.Parameters.Add(p_consumo);
                p_consumo.Direction = ParameterDirection.Input;
                p_consumo.Value = pa_consumo;

                OracleParameter p_periodo = new OracleParameter("p_periodo", OracleType.VarChar, 100);
                cmd.Parameters.Add(p_periodo);
                p_periodo.Direction = ParameterDirection.Input;
                p_periodo.Value = pa_periodo;

                OracleParameter p_agua = new OracleParameter("p_agua", OracleType.Number);
                cmd.Parameters.Add(p_agua);
                p_agua.Direction = ParameterDirection.Input;
                p_agua.Value = pa_agua;

                OracleParameter p_alcantarillado = new OracleParameter("p_alcantarillado", OracleType.Number);
                cmd.Parameters.Add(p_alcantarillado);
                p_alcantarillado.Direction = ParameterDirection.Input;
                p_alcantarillado.Value = pa_alcantarillado;

                OracleParameter p_mora = new OracleParameter("p_mora", OracleType.Number);
                cmd.Parameters.Add(p_mora);
                p_mora.Direction = ParameterDirection.Input;
                p_mora.Value = pa_mora;

                OracleParameter p_desc_jubilado = new OracleParameter("p_desc_jubilado", OracleType.Number);
                cmd.Parameters.Add(p_desc_jubilado);
                p_desc_jubilado.Direction = ParameterDirection.Input;
                p_desc_jubilado.Value = pa_descuento_jubilado;

                OracleParameter p_saldo_pendiente = new OracleParameter("p_saldo_pendiente", OracleType.Number);
                cmd.Parameters.Add(p_saldo_pendiente);
                p_saldo_pendiente.Direction = ParameterDirection.Input;
                p_saldo_pendiente.Value = pa_saldo_pendiente;

                OracleParameter p_tot_pag = new OracleParameter("p_tot_pag", OracleType.Number);
                cmd.Parameters.Add(p_tot_pag);
                p_tot_pag.Direction = ParameterDirection.Input;
                p_tot_pag.Value = pa_total_pagar;

                OracleDataReader dr = cmd.ExecuteReader();

            }
            catch (Exception ex)
            {
                p_generar_log("Actualizar_respuesta_socket :" + ex.Message);
            }
        }
        #endregion
        
        #region Utilidades
        private void p_generar_log(string pa_texto)
        {
            string vl_file = Application.StartupPath + "\\logs\\" + "SANAA_" + DateTime.Now.ToString("ddMMyyyy") + ".trc";
            TextBox_log.AppendText(pa_texto + vl_enter);
            TextBox_log.SelectionStart = TextBox_log.Text.Length;
            TextBox_log.ScrollToCaret();
            TextBox_log.Refresh();
            if (File.Exists(vl_file))
            {
                StreamWriter sw;
                sw = File.AppendText(vl_file);
                sw.WriteLine(pa_texto);
                sw.Close();
            }
            else
            {
                StreamWriter sw = new StreamWriter(vl_file);
                sw.Close();
                sw.Dispose();
                sw = File.AppendText(vl_file);
                sw.WriteLine(pa_texto);
                sw.Close();
            }
        }
        private void p_generar_log_ping_router(string pa_texto)
        {
            txtLog_pingrouter.AppendText(pa_texto + vl_enter);
            txtLog_pingrouter.SelectionStart = txtLog_pingrouter.Text.Length;
            txtLog_pingrouter.ScrollToCaret();
            txtLog_pingrouter.Refresh();

            if (checkBox_generar_log_pingrouter.Checked)
            {
                string vl_file = Application.StartupPath + "\\logs\\" + "SANAA_Ping_Router_" + DateTime.Now.ToString("ddMMyyyy") + ".trc";
                if (File.Exists(vl_file))
                {
                    StreamWriter sw;
                    sw = File.AppendText(vl_file);
                    sw.WriteLine(pa_texto);
                    sw.Close();
                }
                else
                {
                    StreamWriter sw = new StreamWriter(vl_file);
                    sw.Close();
                    sw.Dispose();
                    sw = File.AppendText(vl_file);
                    sw.WriteLine(pa_texto);
                    sw.Close();
                }
            }
        }
        private void p_generar_log_ping_host(string pa_texto)
        {
            txtLog_pinghost.AppendText(pa_texto + vl_enter);
            txtLog_pinghost.SelectionStart = txtLog_pinghost.Text.Length;
            txtLog_pinghost.ScrollToCaret();
            txtLog_pinghost.Refresh();
            if (checkBox_generar_log_pinghost.Checked)
            {
                string vl_file = Application.StartupPath + "\\logs\\" + "SANAA_Ping_Host_" + DateTime.Now.ToString("ddMMyyyy") + ".trc";
                if (File.Exists(vl_file))
                {
                    StreamWriter sw;
                    sw = File.AppendText(vl_file);
                    sw.WriteLine(pa_texto);
                    sw.Close();
                }
                else
                {
                    StreamWriter sw = new StreamWriter(vl_file);
                    sw.Close();
                    sw.Dispose();
                    sw = File.AppendText(vl_file);
                    sw.WriteLine(pa_texto);
                    sw.Close();
                }
            }

        }
        private void p_recuperar_configuracion()
        {
            try //Si el archivo *.xml no existe
            {
                try
                {
                    XmlReader r = XmlReader.Create("Config_Sanaa.xml");
                    r.ReadStartElement("SANAA_Config");
                    textBox_nombre_empresa.Text = r.ReadElementString();
                    textBox_empresa_remota.Text = r.ReadElementString();
                    textBox_usuario_oracle.Text = r.ReadElementString();
                    textBox_contrasena_oracle.Text = r.ReadElementString();                    
                    textBox_service_name.Text = r.ReadElementString();
                    textBox_usuario_proxy.Text = r.ReadElementString();
                    textBox_contrasena_proxy.Text = r.ReadElementString();
                    textBox_urlproxy.Text = r.ReadElementString();
                    txtIPAddress.Text = r.ReadElementString();
                    txtPort.Text = r.ReadElementString();
                    txtIp_router.Text = r.ReadElementString();
                    txtProveedor_enlace.Text = r.ReadElementString();
                    r.Close();

                }
                catch (Exception ex)
                {
                    p_generar_log(ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se encontró el archivo de configuración del Inteface de Aguas de San Pedro", "Aviso:", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void p_semafaro(bool pa_color)
        {
            if (pa_color == verde)
            {
                vl_semafaro = verde;
                //semafaro_verde.Visible = true;
                //semafaro_rojo.Visible = false;
            }
            if (pa_color == rojo)
            {
                vl_semafaro = rojo;
                //semafaro_verde.Visible = false;
                //semafaro_rojo.Visible = true;
            }
        }
        private void p_send_email(string pa_subject, string pa_body)
        {
            try
            {
                MailMessage oMsg = new MailMessage();
                oMsg.From = txtCuenta_reporta.Text;
                oMsg.To = txtcuenta_recibe_alerta.Text;
                oMsg.Subject = pa_subject;
                oMsg.BodyFormat = MailFormat.Html;
                oMsg.Body = pa_body;                
                SmtpMail.SmtpServer = txtServidor_smtp.Text;
                SmtpMail.Send(oMsg);
                oMsg = null;
                //oAttch = null;
            }
            catch (Exception e)
            {
                p_generar_log(DateTime.Now.ToString() +" Error al intentar enviar un coreo :"+ e.Message);                
            }
        }        
        private void p_contar_actividad(string pa_evento, int pa_secuencia)
        {
            if (pa_evento == "sending")
            {
                ++vl_cant_trans_send;
                txtCant_tran_enviadas.Text = vl_cant_trans_send.ToString();
            }
            if (pa_evento == "successful")
            {
                vl_cant_trans_failure_tmp = 0;
                ++vl_cant_trans_successfull_dia;
                txtCant_tran_successful.Text = vl_cant_trans_successfull_dia.ToString();
            }
            if (pa_evento == "failure")
            {
                ++vl_cant_trans_failure_tmp;
                ++vl_cant_trans_failure_dia;
                txtCant_tran_failure.Text = vl_cant_trans_failure_dia.ToString();
            }
            if (pa_evento == "expirada")
            {
                ++vl_cant_trans_failure_tmp;
                --vl_cant_trans_successfull_dia;
                ++vl_cant_trans_failure_dia;

                txtCant_tran_successful.Text = vl_cant_trans_successfull_dia.ToString();
                txtCant_tran_failure.Text = vl_cant_trans_failure_dia.ToString();
            }
            if (vl_cant_trans_failure_tmp >= 3)
            {
                if (checkBox_activar_alertas.Checked)
                {
                    p_send_email("Reporte de Interface SANAA", "<HTML><BODY>El Interface SANAA comunica que hay transacciones de envio que no se repondieron, verificar si hay comunicacion con la Ip " + DateTime.Now.ToString() + "</BODY></HTML>");
                }
            }
        }
        private void p_visualizar_logs()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Seleccione un archivo trace (*.trc) del Interface Recargas Tigo";
            openFileDialog.InitialDirectory = Application.StartupPath + "\\logs";
            openFileDialog.Filter = "Trc Files (.trc)|*.trc|All Files (*.*)|*.*";
            openFileDialog.FilterIndex = 1;
            openFileDialog.Multiselect = false;
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                System.IO.StreamReader sr = new System.IO.StreamReader(openFileDialog.FileName);
                System.Diagnostics.Process.Start("notepad", openFileDialog.FileName.ToString());
                sr.Close();
            }
        }
        private void p_pingrouter()
        {            
            Ping PingEnviado = new Ping();
            string data = new String('a', 32);
            byte[] buffer = Encoding.ASCII.GetBytes(data);
            int timeout = 1000;
            PingReply PingRecibido = PingEnviado.Send(txtIp_router.Text, timeout, buffer);
            
            if (PingRecibido.Status == IPStatus.Success)
            {
                
                p_generar_log_ping_router(DateTime.Now.ToString() + " Respuesta desde " + txtIp_router.Text + " Bytes 32 Tiempo =" + PingRecibido.RoundtripTime.ToString());
                
            }
            else
            {
                ++vl_cant_ping_router_failure;
                p_generar_log_ping_router(DateTime.Now.ToString() + " Tiempo de espera agotado para esta solicitud " + txtIPAddress.Text);
                if (vl_cant_ping_router_failure>10)
                {
                    vl_cant_ping_router_failure=0;
                    if (checkBox_activar_alertas.Checked)
                    {
                        p_send_email("Reporte de Falla de Interface SANAA", "<HTML><BODY>El Interface SANAA comunica que el PING al router " + txtIp_router.Text + " ha fallado, verificar comunicación  " + DateTime.Now.ToString() + "</BODY></HTML>");
                    }
                }
                                
            }
        }
        private void p_ping_host_extendido()
        {
            Ping PingEnviado = new Ping();
            string data = new String('a', 32);
            byte[] buffer = Encoding.ASCII.GetBytes(data);
            int timeout = 1000;
            PingReply PingRecibido = PingEnviado.Send(txtIPAddress.Text, timeout, buffer);

            if (PingRecibido.Status == IPStatus.Success)
            {

                p_generar_log_ping_host(DateTime.Now.ToString() + " Respuesta desde " + txtIPAddress.Text + " Bytes 32 Tiempo =" + PingRecibido.RoundtripTime.ToString());

            }
            else
            {
                ++vl_cant_ping_router_failure;
                ++vl_cant_intentos_restabler_comun;
                p_generar_log_ping_host(DateTime.Now.ToString() + " Tiempo de espera agotado para esta solicitud " + txtIPAddress.Text);
                if (vl_cant_intentos_restabler_comun <= 3)
                {
                    p_intentar_restablecer_comun_host();
                }
                else
                {
                    if (vl_cant_ping_router_failure > 10)
                    {
                        vl_cant_ping_router_failure = 0;
                        if (checkBox_activar_alertas.Checked)
                        {
                            p_send_email("Reporte de Falla de Interface SANAA", "<HTML><BODY>El Interface SANAA comunica que el PING al host " + txtIPAddress.Text + " ha fallado, verificar comunicación  " + DateTime.Now.ToString() + "</BODY></HTML>");
                        }
                    }
                }

            }
        }
        private void p_pinghost()
        {
            p_generar_log("---------------------------------------------------------------------------------------------------------------------");
            p_generar_log(DateTime.Now.ToString() + " efectuando prueba de ping a la ip " + txtIPAddress.Text);
            Ping PingEnviado = new Ping();
            string data = new String('a', 32);
            byte[] buffer = Encoding.ASCII.GetBytes(data);
            int timeout = 1000;
            PingReply PingRecibido = PingEnviado.Send(txtIPAddress.Text, timeout, buffer);

            if (PingRecibido.Status == IPStatus.Success)
            {
                p_generar_log(DateTime.Now.ToString() + " Ping EXITOSO " + txtIPAddress.Text);

            }
            else
            {
                ++vl_cant_ping_host_failure;
                p_generar_log(DateTime.Now.ToString() + " Ping FALLIDO " + txtIPAddress.Text);
                if (vl_cant_ping_host_failure>=10)
                {
                    vl_cant_ping_host_failure = 0;
                    if (checkBox_activar_alertas.Checked)
                    {
                        p_send_email("Reporte de Falla de Interface SANAA", "<HTML><BODY>El Interface SANAA comunica que el PING a host " + txtIPAddress.Text + " ha fallado, verificar comunicación  " + DateTime.Now.ToString() + "</BODY></HTML>");
                    }
                }
                
            }
        }
        #endregion
        
        #region login y logout de Oracle
        private void p_login_base()
        {
            try
            {
                InterfaceSANAA.vl_user = textBox_usuario_oracle.Text;
                InterfaceSANAA.vl_pass = textBox_contrasena_oracle.Text;
                InterfaceSANAA.p_obtener_string_conexion_oracle(out InterfaceSANAA.string_db_oracle);
                InterfaceSANAA.connOracle = new OracleConnection(InterfaceSANAA.string_db_oracle);
                InterfaceSANAA.connOracle.Open();
                if (InterfaceSANAA.connOracle.State.ToString().ToUpper() == "OPEN")
                {
                    vl_conectado_db = true;

                }
            }
            catch (Exception ex)
            {
                p_generar_log(ex.Message + " " + ex.Source);                
                MessageBox.Show("" + ex.Message, "A v i s o", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
        }
        private void p_logout_base()
        {
            try
            {
                InterfaceSANAA.connOracle.Close();
                vl_conectado_db = false;
            }
            catch (Exception ex)
            {
                p_generar_log(ex.Message + " " + ex.Source);
                MessageBox.Show("" + ex.Message, "A v i s o", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
        }
        #endregion
        
        #region Varios
        private void timer_verificar_ping_Tick(object sender, EventArgs e)
        {
            p_pinghost();
        }
        private void timer_pingrouter_Tick(object sender, EventArgs e)
        {
            p_pingrouter();
            p_ping_host_extendido();
        }
        private void timer_peticiones_Tick(object sender, EventArgs e)
        {
            verificar_peticiones();
        }
        private void timer_ciclo_vida_trans_Tick(object sender, EventArgs e)
        {
            act_peticion_como_expirada(vl_secuencia_pub);
            p_generar_log(DateTime.Now.ToString() + " Transaccion expirada ..");
            timer_ciclo_vida_trans.Enabled = false;
            m_terminal.Close();
            p_desconectar_socket();
            p_semafaro(verde);
            p_contar_actividad("expirada", vl_secuencia_pub);
        }
        private void button_iniciar_Click(object sender, EventArgs e)
        {
            p_login_base();
            if (vl_conectado_db)
            {
                button_iniciar.Enabled = false;
                button_detener.Enabled = true;
                button_salir.Enabled = false;
                p_semafaro(verde);
                timer_peticiones.Enabled = true;
                timer_verificar_ping.Enabled = true;
                timer_pingrouter.Enabled = true;
                timer_verificar_ping_Tick(null, null);
                p_generar_log(DateTime.Now.ToString() + " Iniciando a escuchar peticiones de consulta ...! " + vl_enter);
          
            }
        }        
        private void button_detener_Click(object sender, EventArgs e)
        {
            try
            {
                p_logout_base();
                if (!vl_conectado_db)
                {
                    button_iniciar.Enabled = true;
                    button_detener.Enabled = false;
                    button_salir.Enabled = true;
                    p_generar_log(DateTime.Now.ToString() + " Listener detenido ...! ");
                }
            }
            catch (Exception ex)
            {
                p_generar_log(ex.Message);
            }
        }
        private void button_configuracion_Click(object sender, EventArgs e)
        {
            FrmConfiguracion form = new FrmConfiguracion();
            form.ShowDialog(); //Formulario modal
        }              
        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            button_salir_Click(null, null);
        }
        private void button_about_Click(object sender, EventArgs e)
        {
            SanaaAboutBox forma = new SanaaAboutBox();
            forma.ShowDialog();
        }
        private void button_salir_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("Desea salir del aplicativo ?", "Interface Coopsafa-SANAA", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
            {
                Application.Exit();
            }
        }
        private void visualizarLogsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            p_visualizar_logs();
        }
        private void limpiarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TextBox_log.Clear();
        }
        private void frmListener_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (e.CloseReason==CloseReason.TaskManagerClosing || e.CloseReason == CloseReason.UserClosing)
            {
                Application.Restart();
                button_iniciar_Click(null, null);
            }
            
            if (e.CloseReason== CloseReason.None)
            {
                if (checkBox_activar_alertas.Checked)
                {
                    p_send_email("Inteface SANAA cerrado inesperadamente", "Por favor levantar interface manualmente");
                }
            }
        }
        private void enviarCorreoDePruebaDeAlertasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("Enviar correo de prueba ?", "Interface Coopsafa-SANAA", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
            {
                p_send_email("Correo de Prueba de Funcionamiento de Alertas SANAA", "Correo de prueba");
            }
        }
        #endregion

        

        private void p_intentar_restablecer_comun_host()
        {
            string vl_ip = txtIPAddress.Text;            
            try
            {
                p_generar_log(DateTime.Now.ToString() + " Intentando establecer conexion via escritorio remoto, Intento 1");
                axMsRdpClient5NotSafeForScripting.Name = "conexion1";
                axMsRdpClient5NotSafeForScripting.Server = vl_ip;
                axMsRdpClient5NotSafeForScripting.UserName = "sagradafamilia";
                axMsRdpClient5NotSafeForScripting.Domain = "SANAA";                
                axMsRdpClient5NotSafeForScripting.Connect();
            }
            catch (Exception ex)
            {
                try
                {

                    //System.Threading.Thread.Sleep(3000);
                    p_generar_log(DateTime.Now.ToString() + " Intentando establecer conexion via escritorio remoto, Intento 2");
                    axMsRdpClient5NotSafeForScripting.Name = "conexion1";
                    axMsRdpClient5NotSafeForScripting.Server = vl_ip;
                    axMsRdpClient5NotSafeForScripting.UserName = "sagradafamilia";
                    axMsRdpClient5NotSafeForScripting.Domain = "SANAA";                    
                    axMsRdpClient5NotSafeForScripting.Connect();                    
                }
                catch
                {
                    try
                    {
                        //System.Threading.Thread.Sleep(3000);
                        p_generar_log(DateTime.Now.ToString() + " Intentando establecer conexion via escritorio remoto, Intento 3");
                        axMsRdpClient5NotSafeForScripting.Name = "conexion1";
                        axMsRdpClient5NotSafeForScripting.Server = vl_ip;
                        axMsRdpClient5NotSafeForScripting.UserName = "sagradafamilia";
                        axMsRdpClient5NotSafeForScripting.Domain = "SANAA";                        
                        axMsRdpClient5NotSafeForScripting.Connect();
                    }
                    catch
                    {
                        p_generar_log(DateTime.Now.ToString() + " 3 Intentos Fallidos para restablecer comunicacion con el Host");
                    }

                }

            }

        }
                
        private void axMsRdpClient5NotSafeForScripting_OnConnected(object sender, EventArgs e)
        {
            try
            {
                System.Threading.Thread.Sleep(1000);
                axMsRdpClient5NotSafeForScripting.Disconnect();
                p_generar_log(DateTime.Now.ToString()+" Se restablecio la comunicación al host usando el escritorio remoto ");
                vl_cant_intentos_restabler_comun = 0;
            }
            catch
            {

            }
        }

        private void label1_DoubleClick(object sender, EventArgs e)
        {
            p_intentar_restablecer_comun_host();
        }

        

        
    }
        
}
