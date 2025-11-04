namespace Pry_SANAA_Interface
{
    partial class frmListener
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmListener));
            this.button_salir = new System.Windows.Forms.Button();
            this.button_detener = new System.Windows.Forms.Button();
            this.button_iniciar = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.textBox_service_name = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.TextBox_log = new System.Windows.Forms.RichTextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtProveedor_enlace = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtIp_router = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtIPAddress = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtPort = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.textBox_urlproxy = new System.Windows.Forms.TextBox();
            this.txtCant_tran_failure = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtCant_tran_enviadas = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtCant_tran_successful = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.checkBox_activar_alertas = new System.Windows.Forms.CheckBox();
            this.label17 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.txtServidor_smtp = new System.Windows.Forms.TextBox();
            this.txtcuenta_recibe_alerta = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.txtCuenta_reporta = new System.Windows.Forms.TextBox();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.StatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.timer_peticiones = new System.Windows.Forms.Timer(this.components);
            this.textBox_contrasena_sanaa = new System.Windows.Forms.TextBox();
            this.textBox_usuario_sanaa = new System.Windows.Forms.TextBox();
            this.textBox_contrasena_proxy = new System.Windows.Forms.TextBox();
            this.textBox_usuario_proxy = new System.Windows.Forms.TextBox();
            this.textBox_contrasena_oracle = new System.Windows.Forms.TextBox();
            this.textBox_usuario_oracle = new System.Windows.Forms.TextBox();
            this.button_about = new System.Windows.Forms.Button();
            this.button_configuracion = new System.Windows.Forms.Button();
            this.timer_verificar_ping = new System.Windows.Forms.Timer(this.components);
            this.timer_ciclo_vida_trans = new System.Windows.Forms.Timer(this.components);
            this.textBox_empresa_remota = new System.Windows.Forms.TextBox();
            this.textBox_nombre_empresa = new System.Windows.Forms.TextBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.utilidadesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.visualizarLogsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.limpiarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.enviarCorreoDePruebaDeAlertasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.salirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.txtLog_pingrouter = new System.Windows.Forms.RichTextBox();
            this.label_logrouter = new System.Windows.Forms.Label();
            this.timer_pingrouter = new System.Windows.Forms.Timer(this.components);
            this.txtLog_pinghost = new System.Windows.Forms.RichTextBox();
            this.label_loghost = new System.Windows.Forms.Label();
            this.checkBox_generar_log_pingrouter = new System.Windows.Forms.CheckBox();
            this.checkBox_generar_log_pinghost = new System.Windows.Forms.CheckBox();
            this.axMsRdpClient5NotSafeForScripting = new AxMSTSCLib.AxMsRdpClient5NotSafeForScripting();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.axMsRdpClient5NotSafeForScripting)).BeginInit();
            this.SuspendLayout();
            // 
            // button_salir
            // 
            this.button_salir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_salir.BackColor = System.Drawing.Color.YellowGreen;
            this.button_salir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_salir.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_salir.ForeColor = System.Drawing.Color.Black;
            this.button_salir.Image = ((System.Drawing.Image)(resources.GetObject("button_salir.Image")));
            this.button_salir.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_salir.Location = new System.Drawing.Point(844, 394);
            this.button_salir.Name = "button_salir";
            this.button_salir.Size = new System.Drawing.Size(153, 44);
            this.button_salir.TabIndex = 14;
            this.button_salir.Text = "&Salir";
            this.button_salir.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_salir.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button_salir.UseVisualStyleBackColor = false;
            this.button_salir.Click += new System.EventHandler(this.button_salir_Click);
            // 
            // button_detener
            // 
            this.button_detener.BackColor = System.Drawing.Color.YellowGreen;
            this.button_detener.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_detener.Enabled = false;
            this.button_detener.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_detener.ForeColor = System.Drawing.Color.Black;
            this.button_detener.Image = ((System.Drawing.Image)(resources.GetObject("button_detener.Image")));
            this.button_detener.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_detener.Location = new System.Drawing.Point(172, 204);
            this.button_detener.Name = "button_detener";
            this.button_detener.Size = new System.Drawing.Size(153, 45);
            this.button_detener.TabIndex = 5;
            this.button_detener.Text = "&Detener Listener";
            this.button_detener.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_detener.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button_detener.UseVisualStyleBackColor = false;
            this.button_detener.Click += new System.EventHandler(this.button_detener_Click);
            // 
            // button_iniciar
            // 
            this.button_iniciar.BackColor = System.Drawing.Color.YellowGreen;
            this.button_iniciar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.button_iniciar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_iniciar.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_iniciar.ForeColor = System.Drawing.Color.Black;
            this.button_iniciar.Image = ((System.Drawing.Image)(resources.GetObject("button_iniciar.Image")));
            this.button_iniciar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_iniciar.Location = new System.Drawing.Point(12, 204);
            this.button_iniciar.Name = "button_iniciar";
            this.button_iniciar.Size = new System.Drawing.Size(153, 45);
            this.button_iniciar.TabIndex = 4;
            this.button_iniciar.Text = "&Iniciar Listener";
            this.button_iniciar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_iniciar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button_iniciar.UseVisualStyleBackColor = false;
            this.button_iniciar.Click += new System.EventHandler(this.button_iniciar_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(9, 265);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(101, 18);
            this.label6.TabIndex = 6;
            this.label6.Text = "Conectado a :";
            // 
            // textBox_service_name
            // 
            this.textBox_service_name.BackColor = System.Drawing.SystemColors.Info;
            this.textBox_service_name.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_service_name.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_service_name.Location = new System.Drawing.Point(120, 261);
            this.textBox_service_name.Name = "textBox_service_name";
            this.textBox_service_name.ReadOnly = true;
            this.textBox_service_name.Size = new System.Drawing.Size(133, 28);
            this.textBox_service_name.TabIndex = 7;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(7, 290);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(164, 20);
            this.label5.TabIndex = 8;
            this.label5.Text = "Log de Intercambio";
            // 
            // TextBox_log
            // 
            this.TextBox_log.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.TextBox_log.BackColor = System.Drawing.Color.White;
            this.TextBox_log.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextBox_log.Location = new System.Drawing.Point(9, 315);
            this.TextBox_log.Name = "TextBox_log";
            this.TextBox_log.ReadOnly = true;
            this.TextBox_log.Size = new System.Drawing.Size(827, 255);
            this.TextBox_log.TabIndex = 9;
            this.TextBox_log.Text = "";
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.Transparent;
            this.groupBox2.Controls.Add(this.txtProveedor_enlace);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.txtIp_router);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.txtIPAddress);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.txtPort);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.groupBox2.Location = new System.Drawing.Point(196, 55);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(264, 137);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Equipo Remoto";
            // 
            // txtProveedor_enlace
            // 
            this.txtProveedor_enlace.BackColor = System.Drawing.Color.White;
            this.txtProveedor_enlace.Location = new System.Drawing.Point(111, 106);
            this.txtProveedor_enlace.Name = "txtProveedor_enlace";
            this.txtProveedor_enlace.ReadOnly = true;
            this.txtProveedor_enlace.Size = new System.Drawing.Size(126, 20);
            this.txtProveedor_enlace.TabIndex = 7;
            // 
            // label7
            // 
            this.label7.Location = new System.Drawing.Point(20, 106);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(85, 20);
            this.label7.TabIndex = 6;
            this.label7.Text = "Proveedor";
            // 
            // txtIp_router
            // 
            this.txtIp_router.BackColor = System.Drawing.Color.White;
            this.txtIp_router.Location = new System.Drawing.Point(111, 79);
            this.txtIp_router.Name = "txtIp_router";
            this.txtIp_router.ReadOnly = true;
            this.txtIp_router.Size = new System.Drawing.Size(126, 20);
            this.txtIp_router.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(20, 79);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(85, 20);
            this.label4.TabIndex = 4;
            this.label4.Text = "Router remoto";
            // 
            // txtIPAddress
            // 
            this.txtIPAddress.BackColor = System.Drawing.Color.White;
            this.txtIPAddress.Location = new System.Drawing.Point(111, 26);
            this.txtIPAddress.Name = "txtIPAddress";
            this.txtIPAddress.ReadOnly = true;
            this.txtIPAddress.Size = new System.Drawing.Size(126, 20);
            this.txtIPAddress.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(20, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Equipo Remoto :";
            this.label1.DoubleClick += new System.EventHandler(this.label1_DoubleClick);
            // 
            // txtPort
            // 
            this.txtPort.BackColor = System.Drawing.Color.White;
            this.txtPort.Location = new System.Drawing.Point(111, 52);
            this.txtPort.Name = "txtPort";
            this.txtPort.ReadOnly = true;
            this.txtPort.Size = new System.Drawing.Size(126, 20);
            this.txtPort.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(20, 52);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 20);
            this.label2.TabIndex = 2;
            this.label2.Text = "Puerto :";
            // 
            // groupBox3
            // 
            this.groupBox3.BackColor = System.Drawing.Color.Transparent;
            this.groupBox3.Controls.Add(this.textBox_urlproxy);
            this.groupBox3.Controls.Add(this.txtCant_tran_failure);
            this.groupBox3.Controls.Add(this.label8);
            this.groupBox3.Controls.Add(this.txtCant_tran_enviadas);
            this.groupBox3.Controls.Add(this.label9);
            this.groupBox3.Controls.Add(this.txtCant_tran_successful);
            this.groupBox3.Controls.Add(this.label10);
            this.groupBox3.Controls.Add(this.groupBox5);
            this.groupBox3.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.groupBox3.Location = new System.Drawing.Point(473, 53);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(525, 139);
            this.groupBox3.TabIndex = 3;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Actividad ";
            // 
            // textBox_urlproxy
            // 
            this.textBox_urlproxy.BackColor = System.Drawing.Color.White;
            this.textBox_urlproxy.Location = new System.Drawing.Point(353, 108);
            this.textBox_urlproxy.Name = "textBox_urlproxy";
            this.textBox_urlproxy.ReadOnly = true;
            this.textBox_urlproxy.Size = new System.Drawing.Size(166, 20);
            this.textBox_urlproxy.TabIndex = 7;
            this.textBox_urlproxy.Visible = false;
            // 
            // txtCant_tran_failure
            // 
            this.txtCant_tran_failure.BackColor = System.Drawing.Color.White;
            this.txtCant_tran_failure.Location = new System.Drawing.Point(442, 75);
            this.txtCant_tran_failure.Name = "txtCant_tran_failure";
            this.txtCant_tran_failure.ReadOnly = true;
            this.txtCant_tran_failure.Size = new System.Drawing.Size(56, 20);
            this.txtCant_tran_failure.TabIndex = 6;
            this.txtCant_tran_failure.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label8
            // 
            this.label8.Location = new System.Drawing.Point(350, 75);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(99, 20);
            this.label8.TabIndex = 5;
            this.label8.Text = "No Respondidas :";
            // 
            // txtCant_tran_enviadas
            // 
            this.txtCant_tran_enviadas.BackColor = System.Drawing.Color.White;
            this.txtCant_tran_enviadas.Location = new System.Drawing.Point(442, 29);
            this.txtCant_tran_enviadas.Name = "txtCant_tran_enviadas";
            this.txtCant_tran_enviadas.ReadOnly = true;
            this.txtCant_tran_enviadas.Size = new System.Drawing.Size(56, 20);
            this.txtCant_tran_enviadas.TabIndex = 2;
            this.txtCant_tran_enviadas.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label9
            // 
            this.label9.Location = new System.Drawing.Point(350, 29);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(86, 20);
            this.label9.TabIndex = 1;
            this.label9.Text = "Trans Enviadas :";
            // 
            // txtCant_tran_successful
            // 
            this.txtCant_tran_successful.BackColor = System.Drawing.Color.White;
            this.txtCant_tran_successful.Location = new System.Drawing.Point(442, 52);
            this.txtCant_tran_successful.Name = "txtCant_tran_successful";
            this.txtCant_tran_successful.ReadOnly = true;
            this.txtCant_tran_successful.Size = new System.Drawing.Size(56, 20);
            this.txtCant_tran_successful.TabIndex = 4;
            this.txtCant_tran_successful.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label10
            // 
            this.label10.Location = new System.Drawing.Point(350, 52);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(85, 20);
            this.label10.TabIndex = 3;
            this.label10.Text = "Respondidas :";
            // 
            // groupBox5
            // 
            this.groupBox5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox5.BackColor = System.Drawing.Color.Transparent;
            this.groupBox5.Controls.Add(this.checkBox_activar_alertas);
            this.groupBox5.Controls.Add(this.label17);
            this.groupBox5.Controls.Add(this.label14);
            this.groupBox5.Controls.Add(this.txtServidor_smtp);
            this.groupBox5.Controls.Add(this.txtcuenta_recibe_alerta);
            this.groupBox5.Controls.Add(this.label16);
            this.groupBox5.Controls.Add(this.txtCuenta_reporta);
            this.groupBox5.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.groupBox5.Location = new System.Drawing.Point(6, 16);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(338, 115);
            this.groupBox5.TabIndex = 0;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Servicio SMTP";
            // 
            // checkBox_activar_alertas
            // 
            this.checkBox_activar_alertas.AutoSize = true;
            this.checkBox_activar_alertas.Checked = true;
            this.checkBox_activar_alertas.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox_activar_alertas.Location = new System.Drawing.Point(15, 89);
            this.checkBox_activar_alertas.Name = "checkBox_activar_alertas";
            this.checkBox_activar_alertas.Size = new System.Drawing.Size(147, 17);
            this.checkBox_activar_alertas.TabIndex = 6;
            this.checkBox_activar_alertas.Text = "Activar alertas  por correo";
            this.checkBox_activar_alertas.UseVisualStyleBackColor = true;
            // 
            // label17
            // 
            this.label17.Location = new System.Drawing.Point(8, 64);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(100, 20);
            this.label17.TabIndex = 4;
            this.label17.Text = "Cuenta que recibe :";
            // 
            // label14
            // 
            this.label14.Location = new System.Drawing.Point(8, 19);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(84, 20);
            this.label14.TabIndex = 0;
            this.label14.Text = "Servidor ó Ip :";
            // 
            // txtServidor_smtp
            // 
            this.txtServidor_smtp.BackColor = System.Drawing.Color.White;
            this.txtServidor_smtp.Location = new System.Drawing.Point(120, 18);
            this.txtServidor_smtp.Name = "txtServidor_smtp";
            this.txtServidor_smtp.ReadOnly = true;
            this.txtServidor_smtp.Size = new System.Drawing.Size(212, 20);
            this.txtServidor_smtp.TabIndex = 1;
            this.txtServidor_smtp.Text = "correo.sagradafamilia.hn";
            // 
            // txtcuenta_recibe_alerta
            // 
            this.txtcuenta_recibe_alerta.BackColor = System.Drawing.Color.White;
            this.txtcuenta_recibe_alerta.Location = new System.Drawing.Point(121, 64);
            this.txtcuenta_recibe_alerta.Name = "txtcuenta_recibe_alerta";
            this.txtcuenta_recibe_alerta.ReadOnly = true;
            this.txtcuenta_recibe_alerta.Size = new System.Drawing.Size(211, 20);
            this.txtcuenta_recibe_alerta.TabIndex = 5;
            this.txtcuenta_recibe_alerta.Text = "giovany_paredes@sagradafamilia.hn";
            // 
            // label16
            // 
            this.label16.Location = new System.Drawing.Point(8, 40);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(109, 20);
            this.label16.TabIndex = 2;
            this.label16.Text = "Cuenta que reporta :";
            // 
            // txtCuenta_reporta
            // 
            this.txtCuenta_reporta.BackColor = System.Drawing.Color.White;
            this.txtCuenta_reporta.Location = new System.Drawing.Point(121, 40);
            this.txtCuenta_reporta.Name = "txtCuenta_reporta";
            this.txtCuenta_reporta.ReadOnly = true;
            this.txtCuenta_reporta.Size = new System.Drawing.Size(211, 20);
            this.txtCuenta_reporta.TabIndex = 3;
            this.txtCuenta_reporta.Text = "tecnologia_informatica@sagradafamilia.hn";
            // 
            // statusStrip1
            // 
            this.statusStrip1.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.StatusLabel1});
            this.statusStrip1.Location = new System.Drawing.Point(0, 721);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1007, 22);
            this.statusStrip1.TabIndex = 61;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // StatusLabel1
            // 
            this.StatusLabel1.Name = "StatusLabel1";
            this.StatusLabel1.Size = new System.Drawing.Size(109, 17);
            this.StatusLabel1.Text = "toolStripStatusLabel1";
            // 
            // timer_peticiones
            // 
            this.timer_peticiones.Interval = 3000;
            this.timer_peticiones.Tick += new System.EventHandler(this.timer_peticiones_Tick);
            // 
            // textBox_contrasena_sanaa
            // 
            this.textBox_contrasena_sanaa.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.textBox_contrasena_sanaa.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_contrasena_sanaa.Location = new System.Drawing.Point(935, 481);
            this.textBox_contrasena_sanaa.Name = "textBox_contrasena_sanaa";
            this.textBox_contrasena_sanaa.ReadOnly = true;
            this.textBox_contrasena_sanaa.Size = new System.Drawing.Size(60, 13);
            this.textBox_contrasena_sanaa.TabIndex = 67;
            this.textBox_contrasena_sanaa.Visible = false;
            // 
            // textBox_usuario_sanaa
            // 
            this.textBox_usuario_sanaa.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.textBox_usuario_sanaa.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_usuario_sanaa.Location = new System.Drawing.Point(935, 462);
            this.textBox_usuario_sanaa.Name = "textBox_usuario_sanaa";
            this.textBox_usuario_sanaa.ReadOnly = true;
            this.textBox_usuario_sanaa.Size = new System.Drawing.Size(60, 13);
            this.textBox_usuario_sanaa.TabIndex = 66;
            this.textBox_usuario_sanaa.Visible = false;
            // 
            // textBox_contrasena_proxy
            // 
            this.textBox_contrasena_proxy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.textBox_contrasena_proxy.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_contrasena_proxy.Location = new System.Drawing.Point(935, 557);
            this.textBox_contrasena_proxy.Name = "textBox_contrasena_proxy";
            this.textBox_contrasena_proxy.ReadOnly = true;
            this.textBox_contrasena_proxy.Size = new System.Drawing.Size(60, 13);
            this.textBox_contrasena_proxy.TabIndex = 65;
            this.textBox_contrasena_proxy.Visible = false;
            // 
            // textBox_usuario_proxy
            // 
            this.textBox_usuario_proxy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.textBox_usuario_proxy.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_usuario_proxy.Location = new System.Drawing.Point(935, 538);
            this.textBox_usuario_proxy.Name = "textBox_usuario_proxy";
            this.textBox_usuario_proxy.ReadOnly = true;
            this.textBox_usuario_proxy.Size = new System.Drawing.Size(60, 13);
            this.textBox_usuario_proxy.TabIndex = 64;
            this.textBox_usuario_proxy.Visible = false;
            // 
            // textBox_contrasena_oracle
            // 
            this.textBox_contrasena_oracle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.textBox_contrasena_oracle.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_contrasena_oracle.Location = new System.Drawing.Point(935, 519);
            this.textBox_contrasena_oracle.Name = "textBox_contrasena_oracle";
            this.textBox_contrasena_oracle.ReadOnly = true;
            this.textBox_contrasena_oracle.Size = new System.Drawing.Size(60, 13);
            this.textBox_contrasena_oracle.TabIndex = 63;
            this.textBox_contrasena_oracle.Visible = false;
            // 
            // textBox_usuario_oracle
            // 
            this.textBox_usuario_oracle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.textBox_usuario_oracle.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_usuario_oracle.Location = new System.Drawing.Point(935, 500);
            this.textBox_usuario_oracle.Name = "textBox_usuario_oracle";
            this.textBox_usuario_oracle.ReadOnly = true;
            this.textBox_usuario_oracle.Size = new System.Drawing.Size(60, 13);
            this.textBox_usuario_oracle.TabIndex = 62;
            this.textBox_usuario_oracle.Visible = false;
            // 
            // button_about
            // 
            this.button_about.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_about.BackColor = System.Drawing.Color.YellowGreen;
            this.button_about.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_about.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_about.ForeColor = System.Drawing.Color.Black;
            this.button_about.Location = new System.Drawing.Point(842, 353);
            this.button_about.Name = "button_about";
            this.button_about.Size = new System.Drawing.Size(153, 35);
            this.button_about.TabIndex = 13;
            this.button_about.Text = "&Acerca del Producto";
            this.button_about.UseVisualStyleBackColor = false;
            this.button_about.Click += new System.EventHandler(this.button_about_Click);
            // 
            // button_configuracion
            // 
            this.button_configuracion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_configuracion.AutoEllipsis = true;
            this.button_configuracion.BackColor = System.Drawing.Color.YellowGreen;
            this.button_configuracion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_configuracion.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_configuracion.ForeColor = System.Drawing.Color.Black;
            this.button_configuracion.Location = new System.Drawing.Point(842, 314);
            this.button_configuracion.Name = "button_configuracion";
            this.button_configuracion.Size = new System.Drawing.Size(153, 35);
            this.button_configuracion.TabIndex = 12;
            this.button_configuracion.Text = "&Configuración";
            this.button_configuracion.UseVisualStyleBackColor = false;
            this.button_configuracion.Click += new System.EventHandler(this.button_configuracion_Click);
            // 
            // timer_verificar_ping
            // 
            this.timer_verificar_ping.Interval = 180000;
            this.timer_verificar_ping.Tick += new System.EventHandler(this.timer_verificar_ping_Tick);
            // 
            // timer_ciclo_vida_trans
            // 
            this.timer_ciclo_vida_trans.Interval = 7000;
            this.timer_ciclo_vida_trans.Tick += new System.EventHandler(this.timer_ciclo_vida_trans_Tick);
            // 
            // textBox_empresa_remota
            // 
            this.textBox_empresa_remota.BackColor = System.Drawing.SystemColors.Info;
            this.textBox_empresa_remota.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_empresa_remota.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_empresa_remota.Location = new System.Drawing.Point(12, 150);
            this.textBox_empresa_remota.Name = "textBox_empresa_remota";
            this.textBox_empresa_remota.ReadOnly = true;
            this.textBox_empresa_remota.Size = new System.Drawing.Size(179, 13);
            this.textBox_empresa_remota.TabIndex = 1;
            this.textBox_empresa_remota.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox_nombre_empresa
            // 
            this.textBox_nombre_empresa.BackColor = System.Drawing.SystemColors.Info;
            this.textBox_nombre_empresa.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_nombre_empresa.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_nombre_empresa.Location = new System.Drawing.Point(11, 55);
            this.textBox_nombre_empresa.Name = "textBox_nombre_empresa";
            this.textBox_nombre_empresa.ReadOnly = true;
            this.textBox_nombre_empresa.Size = new System.Drawing.Size(174, 13);
            this.textBox_nombre_empresa.TabIndex = 0;
            this.textBox_nombre_empresa.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox2.Enabled = false;
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(10, 72);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(70, 74);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 72;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Enabled = false;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(86, 72);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(98, 74);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 71;
            this.pictureBox1.TabStop = false;
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.utilidadesToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1007, 24);
            this.menuStrip1.TabIndex = 76;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // utilidadesToolStripMenuItem
            // 
            this.utilidadesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.visualizarLogsToolStripMenuItem,
            this.limpiarToolStripMenuItem,
            this.enviarCorreoDePruebaDeAlertasToolStripMenuItem,
            this.toolStripSeparator1,
            this.salirToolStripMenuItem});
            this.utilidadesToolStripMenuItem.Name = "utilidadesToolStripMenuItem";
            this.utilidadesToolStripMenuItem.Size = new System.Drawing.Size(65, 20);
            this.utilidadesToolStripMenuItem.Text = "Utilidades";
            // 
            // visualizarLogsToolStripMenuItem
            // 
            this.visualizarLogsToolStripMenuItem.Name = "visualizarLogsToolStripMenuItem";
            this.visualizarLogsToolStripMenuItem.Size = new System.Drawing.Size(252, 22);
            this.visualizarLogsToolStripMenuItem.Text = "Visualizar Logs";
            this.visualizarLogsToolStripMenuItem.Click += new System.EventHandler(this.visualizarLogsToolStripMenuItem_Click);
            // 
            // limpiarToolStripMenuItem
            // 
            this.limpiarToolStripMenuItem.Name = "limpiarToolStripMenuItem";
            this.limpiarToolStripMenuItem.Size = new System.Drawing.Size(252, 22);
            this.limpiarToolStripMenuItem.Text = "Limpiar log de Intercambio";
            this.limpiarToolStripMenuItem.Click += new System.EventHandler(this.limpiarToolStripMenuItem_Click);
            // 
            // enviarCorreoDePruebaDeAlertasToolStripMenuItem
            // 
            this.enviarCorreoDePruebaDeAlertasToolStripMenuItem.Name = "enviarCorreoDePruebaDeAlertasToolStripMenuItem";
            this.enviarCorreoDePruebaDeAlertasToolStripMenuItem.Size = new System.Drawing.Size(252, 22);
            this.enviarCorreoDePruebaDeAlertasToolStripMenuItem.Text = "Enviar correo de prueba de alertas";
            this.enviarCorreoDePruebaDeAlertasToolStripMenuItem.Click += new System.EventHandler(this.enviarCorreoDePruebaDeAlertasToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(249, 6);
            // 
            // salirToolStripMenuItem
            // 
            this.salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            this.salirToolStripMenuItem.Size = new System.Drawing.Size(252, 22);
            this.salirToolStripMenuItem.Text = "Salir";
            this.salirToolStripMenuItem.Click += new System.EventHandler(this.salirToolStripMenuItem_Click);
            // 
            // toolStrip1
            // 
            this.toolStrip1.Location = new System.Drawing.Point(0, 24);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(1007, 25);
            this.toolStrip1.TabIndex = 77;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // txtLog_pingrouter
            // 
            this.txtLog_pingrouter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtLog_pingrouter.BackColor = System.Drawing.Color.White;
            this.txtLog_pingrouter.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLog_pingrouter.Location = new System.Drawing.Point(12, 598);
            this.txtLog_pingrouter.Name = "txtLog_pingrouter";
            this.txtLog_pingrouter.ReadOnly = true;
            this.txtLog_pingrouter.Size = new System.Drawing.Size(386, 90);
            this.txtLog_pingrouter.TabIndex = 11;
            this.txtLog_pingrouter.Text = "";
            // 
            // label_logrouter
            // 
            this.label_logrouter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label_logrouter.AutoSize = true;
            this.label_logrouter.BackColor = System.Drawing.Color.Transparent;
            this.label_logrouter.Font = new System.Drawing.Font("Arial Unicode MS", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_logrouter.Location = new System.Drawing.Point(7, 575);
            this.label_logrouter.Name = "label_logrouter";
            this.label_logrouter.Size = new System.Drawing.Size(100, 16);
            this.label_logrouter.TabIndex = 10;
            this.label_logrouter.Text = "label titulo log";
            this.label_logrouter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // timer_pingrouter
            // 
            this.timer_pingrouter.Interval = 10000;
            this.timer_pingrouter.Tick += new System.EventHandler(this.timer_pingrouter_Tick);
            // 
            // txtLog_pinghost
            // 
            this.txtLog_pinghost.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtLog_pinghost.BackColor = System.Drawing.Color.White;
            this.txtLog_pinghost.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLog_pinghost.Location = new System.Drawing.Point(418, 598);
            this.txtLog_pinghost.Name = "txtLog_pinghost";
            this.txtLog_pinghost.ReadOnly = true;
            this.txtLog_pinghost.Size = new System.Drawing.Size(386, 90);
            this.txtLog_pinghost.TabIndex = 78;
            this.txtLog_pinghost.Text = "";
            // 
            // label_loghost
            // 
            this.label_loghost.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label_loghost.AutoSize = true;
            this.label_loghost.BackColor = System.Drawing.Color.Transparent;
            this.label_loghost.Font = new System.Drawing.Font("Arial Unicode MS", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_loghost.Location = new System.Drawing.Point(418, 575);
            this.label_loghost.Name = "label_loghost";
            this.label_loghost.Size = new System.Drawing.Size(100, 16);
            this.label_loghost.TabIndex = 79;
            this.label_loghost.Text = "label titulo log";
            this.label_loghost.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // checkBox_generar_log_pingrouter
            // 
            this.checkBox_generar_log_pingrouter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.checkBox_generar_log_pingrouter.AutoSize = true;
            this.checkBox_generar_log_pingrouter.BackColor = System.Drawing.Color.Transparent;
            this.checkBox_generar_log_pingrouter.Checked = true;
            this.checkBox_generar_log_pingrouter.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox_generar_log_pingrouter.Location = new System.Drawing.Point(12, 694);
            this.checkBox_generar_log_pingrouter.Name = "checkBox_generar_log_pingrouter";
            this.checkBox_generar_log_pingrouter.Size = new System.Drawing.Size(134, 17);
            this.checkBox_generar_log_pingrouter.TabIndex = 80;
            this.checkBox_generar_log_pingrouter.Text = "Generar log en archivo";
            this.checkBox_generar_log_pingrouter.UseVisualStyleBackColor = false;
            // 
            // checkBox_generar_log_pinghost
            // 
            this.checkBox_generar_log_pinghost.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.checkBox_generar_log_pinghost.AutoSize = true;
            this.checkBox_generar_log_pinghost.BackColor = System.Drawing.Color.Transparent;
            this.checkBox_generar_log_pinghost.Checked = true;
            this.checkBox_generar_log_pinghost.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox_generar_log_pinghost.Location = new System.Drawing.Point(421, 694);
            this.checkBox_generar_log_pinghost.Name = "checkBox_generar_log_pinghost";
            this.checkBox_generar_log_pinghost.Size = new System.Drawing.Size(134, 17);
            this.checkBox_generar_log_pinghost.TabIndex = 81;
            this.checkBox_generar_log_pinghost.Text = "Generar log en archivo";
            this.checkBox_generar_log_pinghost.UseVisualStyleBackColor = false;
            // 
            // axMsRdpClient5NotSafeForScripting
            // 
            this.axMsRdpClient5NotSafeForScripting.Enabled = true;
            this.axMsRdpClient5NotSafeForScripting.Location = new System.Drawing.Point(511, 204);
            this.axMsRdpClient5NotSafeForScripting.Name = "axMsRdpClient5NotSafeForScripting";
            this.axMsRdpClient5NotSafeForScripting.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("axMsRdpClient5NotSafeForScripting.OcxState")));
            this.axMsRdpClient5NotSafeForScripting.Size = new System.Drawing.Size(192, 192);
            this.axMsRdpClient5NotSafeForScripting.TabIndex = 82;
            this.axMsRdpClient5NotSafeForScripting.Visible = false;
            this.axMsRdpClient5NotSafeForScripting.OnConnected += new System.EventHandler(this.axMsRdpClient5NotSafeForScripting_OnConnected);
            // 
            // frmListener
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Pry_SANAA_Interface.Properties.Resources.fondo_500x375;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1007, 743);
            this.Controls.Add(this.axMsRdpClient5NotSafeForScripting);
            this.Controls.Add(this.checkBox_generar_log_pinghost);
            this.Controls.Add(this.checkBox_generar_log_pingrouter);
            this.Controls.Add(this.label_loghost);
            this.Controls.Add(this.txtLog_pinghost);
            this.Controls.Add(this.label_logrouter);
            this.Controls.Add(this.txtLog_pingrouter);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.textBox_empresa_remota);
            this.Controls.Add(this.button_about);
            this.Controls.Add(this.textBox_nombre_empresa);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.button_configuracion);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.textBox_contrasena_sanaa);
            this.Controls.Add(this.textBox_usuario_sanaa);
            this.Controls.Add(this.textBox_contrasena_proxy);
            this.Controls.Add(this.textBox_usuario_proxy);
            this.Controls.Add(this.textBox_contrasena_oracle);
            this.Controls.Add(this.textBox_usuario_oracle);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.textBox_service_name);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.TextBox_log);
            this.Controls.Add(this.button_salir);
            this.Controls.Add(this.button_detener);
            this.Controls.Add(this.button_iniciar);
            this.DoubleBuffered = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "frmListener";
            this.Text = "Interface SANAA";
            this.Load += new System.EventHandler(this.frmListener_Load);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmListener_FormClosed);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.axMsRdpClient5NotSafeForScripting)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button_salir;
        private System.Windows.Forms.Button button_detener;
        private System.Windows.Forms.Button button_iniciar;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox textBox_service_name;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.RichTextBox TextBox_log;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtIPAddress;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.CheckBox checkBox_activar_alertas;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtServidor_smtp;
        private System.Windows.Forms.TextBox txtcuenta_recibe_alerta;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txtCuenta_reporta;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.Timer timer_peticiones;
        private System.Windows.Forms.TextBox textBox_contrasena_sanaa;
        private System.Windows.Forms.TextBox textBox_usuario_sanaa;
        private System.Windows.Forms.TextBox textBox_contrasena_proxy;
        private System.Windows.Forms.TextBox textBox_usuario_proxy;
        private System.Windows.Forms.TextBox textBox_contrasena_oracle;
        private System.Windows.Forms.TextBox textBox_usuario_oracle;
        private System.Windows.Forms.TextBox textBox_urlproxy;
        private System.Windows.Forms.ToolStripStatusLabel StatusLabel1;
        private System.Windows.Forms.Button button_about;
        private System.Windows.Forms.Button button_configuracion;
        private System.Windows.Forms.Timer timer_verificar_ping;
        private System.Windows.Forms.Timer timer_ciclo_vida_trans;
        private System.Windows.Forms.TextBox textBox_empresa_remota;
        private System.Windows.Forms.TextBox textBox_nombre_empresa;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem utilidadesToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem salirToolStripMenuItem;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripMenuItem visualizarLogsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem limpiarToolStripMenuItem;
        private System.Windows.Forms.RichTextBox txtLog_pingrouter;
        private System.Windows.Forms.Label label_logrouter;
        private System.Windows.Forms.TextBox txtIp_router;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Timer timer_pingrouter;
        private System.Windows.Forms.TextBox txtProveedor_enlace;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ToolStripMenuItem enviarCorreoDePruebaDeAlertasToolStripMenuItem;
        private System.Windows.Forms.TextBox txtCant_tran_failure;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtCant_tran_enviadas;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtCant_tran_successful;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.RichTextBox txtLog_pinghost;
        private System.Windows.Forms.Label label_loghost;
        private System.Windows.Forms.CheckBox checkBox_generar_log_pingrouter;
        private System.Windows.Forms.CheckBox checkBox_generar_log_pinghost;
        private AxMSTSCLib.AxMsRdpClient5NotSafeForScripting axMsRdpClient5NotSafeForScripting;
    }
}

