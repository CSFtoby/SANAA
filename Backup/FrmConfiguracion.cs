using System;
using System.Windows;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;   
using System.Text;
using System.Windows.Forms;
using System.Xml;

namespace Pry_SANAA_Interface
{
    public partial class FrmConfiguracion : Form
    {
        public int counter = 0;
        public readonly int maxCounter = 250;
    


        public FrmConfiguracion()
        {            
            InitializeComponent();                       
        }

        private void FrmConfiguracion_Load(object sender, EventArgs e)
        {
            recuperar_configuracion();            
        }

        private void recuperar_configuracion()
        {
            try //Si el archivo *.xml no existe
            {
                XmlReader r = XmlReader.Create("Config_sanaa.xml");
                r.ReadStartElement("SANAA_Config");
                textBox_nombre_empresa.Text = r.ReadElementString();
                textBox_empresa_remota.Text = r.ReadElementString();
                textBox_usuario_oracle.Text = r.ReadElementString();                
                textBox_contrasena_oracle.Text = r.ReadElementString();
                textBox_service_name.Text = r.ReadElementString();                                
                textBox_usuario_proxy.Text = r.ReadElementString();
                textBox_contrasena_proxy.Text = r.ReadElementString();
                textBox_ip_proxy.Text = r.ReadElementString();
                txtIpSocket.Text = r.ReadElementString();
                txtPuertoSocket.Text = r.ReadElementString();
                txtIpRouter.Text = r.ReadElementString();
                txtProveedor.Text = r.ReadElementString();
                r.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Aviso:", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

       
        
        
        private void buttonGuardar_Click(object sender, EventArgs e)
        {
           

            if (DialogResult.Yes == MessageBox.Show("Actualizar la configuración ?", "Aviso", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
            {
                XmlWriter w = XmlWriter.Create("Config_sanaa.xml");
                w.WriteStartElement("SANAA_Config");
                w.WriteElementString("NombreEmpresa", textBox_nombre_empresa.Text);
                w.WriteElementString("NombreEmpresaRemota", textBox_empresa_remota.Text);
                w.WriteElementString("usuarioOracle", textBox_usuario_oracle.Text);
                w.WriteElementString("contrasenaOracle", textBox_contrasena_oracle.Text);                                
                w.WriteElementString("ServiceName", textBox_service_name.Text);
                w.WriteElementString("UsuarioProxy", textBox_usuario_proxy.Text);
                w.WriteElementString("contrasenaProxy", textBox_contrasena_proxy.Text);
                w.WriteElementString("IpProxy", textBox_ip_proxy.Text);
                w.WriteElementString("IpSocket", txtIpSocket.Text);
                w.WriteElementString("PuertoSocket", txtPuertoSocket.Text);
                w.WriteElementString("IpRouter", txtIpRouter.Text);
                w.WriteElementString("Proveedor", txtProveedor.Text);
                w.WriteEndElement();
                w.Close();
                MessageBox.Show("Configuración actualizada satisfactoriamente !", "Aviso:", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
                Application.Restart();

                
            }
        }

        private void button_cerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
       
          
    }
}
