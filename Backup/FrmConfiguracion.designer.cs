namespace Pry_SANAA_Interface
{
    partial class FrmConfiguracion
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmConfiguracion));
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.textBox_ip_proxy = new System.Windows.Forms.TextBox();
            this.textBox_contrasena_proxy = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.textBox_usuario_proxy = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox_service_name = new System.Windows.Forms.TextBox();
            this.textBox_contrasena_oracle = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.textBox_usuario_oracle = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.label8 = new System.Windows.Forms.Label();
            this.textBox_nombre_empresa = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.textBox_empresa_remota = new System.Windows.Forms.TextBox();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.button_cerrar = new System.Windows.Forms.Button();
            this.buttonGuardar = new System.Windows.Forms.Button();
            this.txtPuertoSocket = new System.Windows.Forms.TextBox();
            this.txtIpSocket = new System.Windows.Forms.TextBox();
            this.txtProveedor = new System.Windows.Forms.TextBox();
            this.txtIpRouter = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 71);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(49, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "Ip:puerto";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.label13);
            this.groupBox3.Controls.Add(this.label1);
            this.groupBox3.Controls.Add(this.label9);
            this.groupBox3.Controls.Add(this.textBox_ip_proxy);
            this.groupBox3.Controls.Add(this.textBox_contrasena_proxy);
            this.groupBox3.Controls.Add(this.label10);
            this.groupBox3.Controls.Add(this.textBox_usuario_proxy);
            this.groupBox3.Location = new System.Drawing.Point(291, 103);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(256, 105);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Datos Servidor Proxy ";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(10, 90);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(239, 13);
            this.label13.TabIndex = 6;
            this.label13.Text = "Nota : para este servicio no es requerido este info";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(10, 48);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(82, 13);
            this.label9.TabIndex = 2;
            this.label9.Text = "Password Proxy";
            // 
            // textBox_ip_proxy
            // 
            this.textBox_ip_proxy.Location = new System.Drawing.Point(107, 67);
            this.textBox_ip_proxy.Name = "textBox_ip_proxy";
            this.textBox_ip_proxy.Size = new System.Drawing.Size(134, 20);
            this.textBox_ip_proxy.TabIndex = 5;
            this.toolTip1.SetToolTip(this.textBox_ip_proxy, "Ip y puerto del proxy");
            // 
            // textBox_contrasena_proxy
            // 
            this.textBox_contrasena_proxy.Location = new System.Drawing.Point(107, 44);
            this.textBox_contrasena_proxy.Name = "textBox_contrasena_proxy";
            this.textBox_contrasena_proxy.PasswordChar = '*';
            this.textBox_contrasena_proxy.Size = new System.Drawing.Size(134, 20);
            this.textBox_contrasena_proxy.TabIndex = 3;
            this.toolTip1.SetToolTip(this.textBox_contrasena_proxy, "Password del usuario ");
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(10, 25);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(72, 13);
            this.label10.TabIndex = 0;
            this.label10.Text = "Usuario Proxy";
            // 
            // textBox_usuario_proxy
            // 
            this.textBox_usuario_proxy.Location = new System.Drawing.Point(107, 21);
            this.textBox_usuario_proxy.Name = "textBox_usuario_proxy";
            this.textBox_usuario_proxy.Size = new System.Drawing.Size(134, 20);
            this.textBox_usuario_proxy.TabIndex = 1;
            this.toolTip1.SetToolTip(this.textBox_usuario_proxy, "Usuario del proxy coopsafa");
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.InitialImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.InitialImage")));
            this.pictureBox1.Location = new System.Drawing.Point(5, 6);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(52, 51);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.textBox_service_name);
            this.groupBox1.Controls.Add(this.textBox_contrasena_oracle);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.textBox_usuario_oracle);
            this.groupBox1.Location = new System.Drawing.Point(19, 103);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(256, 105);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Datos Usuario BD";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(10, 72);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(47, 13);
            this.label7.TabIndex = 4;
            this.label7.Text = "Alias BD";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(10, 49);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(87, 13);
            this.label4.TabIndex = 2;
            this.label4.Text = "Password Oracle";
            // 
            // textBox_service_name
            // 
            this.textBox_service_name.Location = new System.Drawing.Point(107, 68);
            this.textBox_service_name.Name = "textBox_service_name";
            this.textBox_service_name.Size = new System.Drawing.Size(134, 20);
            this.textBox_service_name.TabIndex = 5;
            this.toolTip1.SetToolTip(this.textBox_service_name, "Alias de base de datos al que se conectará");
            // 
            // textBox_contrasena_oracle
            // 
            this.textBox_contrasena_oracle.Location = new System.Drawing.Point(107, 45);
            this.textBox_contrasena_oracle.Name = "textBox_contrasena_oracle";
            this.textBox_contrasena_oracle.PasswordChar = '*';
            this.textBox_contrasena_oracle.Size = new System.Drawing.Size(134, 20);
            this.textBox_contrasena_oracle.TabIndex = 3;
            this.toolTip1.SetToolTip(this.textBox_contrasena_oracle, "Contraseña del usuario de base de datos con que se conectara a la Alias DB");
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(10, 26);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(77, 13);
            this.label3.TabIndex = 0;
            this.label3.Text = "Usuario Oracle";
            // 
            // textBox_usuario_oracle
            // 
            this.textBox_usuario_oracle.Location = new System.Drawing.Point(107, 22);
            this.textBox_usuario_oracle.Name = "textBox_usuario_oracle";
            this.textBox_usuario_oracle.Size = new System.Drawing.Size(134, 20);
            this.textBox_usuario_oracle.TabIndex = 1;
            this.toolTip1.SetToolTip(this.textBox_usuario_oracle, "Usuario de base de datos con que se conectara a la Alias DB");
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.Window;
            this.panel1.Controls.Add(this.pictureBox2);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.textBox_nombre_empresa);
            this.panel1.Location = new System.Drawing.Point(-1, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(592, 62);
            this.panel1.TabIndex = 7;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.InitialImage = ((System.Drawing.Image)(resources.GetObject("pictureBox2.InitialImage")));
            this.pictureBox2.Location = new System.Drawing.Point(481, -1);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(107, 61);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 2;
            this.pictureBox2.TabStop = false;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(57, 32);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(242, 13);
            this.label8.TabIndex = 0;
            this.label8.Text = "Configuración Interface Coopsafa-SANAA";
            // 
            // textBox_nombre_empresa
            // 
            this.textBox_nombre_empresa.BackColor = System.Drawing.SystemColors.Window;
            this.textBox_nombre_empresa.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_nombre_empresa.Enabled = false;
            this.textBox_nombre_empresa.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_nombre_empresa.ForeColor = System.Drawing.Color.Black;
            this.textBox_nombre_empresa.Location = new System.Drawing.Point(60, 10);
            this.textBox_nombre_empresa.Name = "textBox_nombre_empresa";
            this.textBox_nombre_empresa.ReadOnly = true;
            this.textBox_nombre_empresa.Size = new System.Drawing.Size(348, 17);
            this.textBox_nombre_empresa.TabIndex = 17;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(5, 68);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(157, 13);
            this.label5.TabIndex = 0;
            this.label5.Text = "Nombre Empresa Remota :";
            // 
            // textBox_empresa_remota
            // 
            this.textBox_empresa_remota.BackColor = System.Drawing.SystemColors.Info;
            this.textBox_empresa_remota.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_empresa_remota.Enabled = false;
            this.textBox_empresa_remota.Location = new System.Drawing.Point(165, 68);
            this.textBox_empresa_remota.Name = "textBox_empresa_remota";
            this.textBox_empresa_remota.ReadOnly = true;
            this.textBox_empresa_remota.Size = new System.Drawing.Size(290, 13);
            this.textBox_empresa_remota.TabIndex = 45;
            // 
            // toolTip1
            // 
            this.toolTip1.ShowAlways = true;
            // 
            // button_cerrar
            // 
            this.button_cerrar.BackColor = System.Drawing.Color.YellowGreen;
            this.button_cerrar.Location = new System.Drawing.Point(304, 333);
            this.button_cerrar.Name = "button_cerrar";
            this.button_cerrar.Size = new System.Drawing.Size(108, 30);
            this.button_cerrar.TabIndex = 6;
            this.button_cerrar.Text = "&Cerrar";
            this.toolTip1.SetToolTip(this.button_cerrar, "Cerrar la ventana.");
            this.button_cerrar.UseVisualStyleBackColor = false;
            this.button_cerrar.Click += new System.EventHandler(this.button_cerrar_Click);
            // 
            // buttonGuardar
            // 
            this.buttonGuardar.BackColor = System.Drawing.Color.YellowGreen;
            this.buttonGuardar.Location = new System.Drawing.Point(149, 333);
            this.buttonGuardar.Name = "buttonGuardar";
            this.buttonGuardar.Size = new System.Drawing.Size(149, 30);
            this.buttonGuardar.TabIndex = 5;
            this.buttonGuardar.Text = "Actualizar Configuración";
            this.toolTip1.SetToolTip(this.buttonGuardar, "Guardar permanentemente la configuración ingresada");
            this.buttonGuardar.UseVisualStyleBackColor = false;
            this.buttonGuardar.Click += new System.EventHandler(this.buttonGuardar_Click);
            // 
            // txtPuertoSocket
            // 
            this.txtPuertoSocket.Location = new System.Drawing.Point(107, 45);
            this.txtPuertoSocket.Name = "txtPuertoSocket";
            this.txtPuertoSocket.Size = new System.Drawing.Size(134, 20);
            this.txtPuertoSocket.TabIndex = 3;
            this.toolTip1.SetToolTip(this.txtPuertoSocket, "Puerto donde escucha el socket");
            // 
            // txtIpSocket
            // 
            this.txtIpSocket.Location = new System.Drawing.Point(107, 22);
            this.txtIpSocket.Name = "txtIpSocket";
            this.txtIpSocket.Size = new System.Drawing.Size(134, 20);
            this.txtIpSocket.TabIndex = 1;
            this.toolTip1.SetToolTip(this.txtIpSocket, "Ip del equipo o host donde corre el socket");
            // 
            // txtProveedor
            // 
            this.txtProveedor.Location = new System.Drawing.Point(107, 45);
            this.txtProveedor.Name = "txtProveedor";
            this.txtProveedor.Size = new System.Drawing.Size(134, 20);
            this.txtProveedor.TabIndex = 3;
            this.toolTip1.SetToolTip(this.txtProveedor, "Nombre de la empresa proveedora del enlace");
            // 
            // txtIpRouter
            // 
            this.txtIpRouter.Location = new System.Drawing.Point(107, 22);
            this.txtIpRouter.Name = "txtIpRouter";
            this.txtIpRouter.Size = new System.Drawing.Size(134, 20);
            this.txtIpRouter.TabIndex = 1;
            this.toolTip1.SetToolTip(this.txtIpRouter, "Ip del equipo de comunicación (Router) del proveedor");
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.txtPuertoSocket);
            this.groupBox2.Controls.Add(this.label11);
            this.groupBox2.Controls.Add(this.txtIpSocket);
            this.groupBox2.Location = new System.Drawing.Point(19, 228);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(256, 86);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Datos del Socket Remoto";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(10, 49);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(38, 13);
            this.label6.TabIndex = 2;
            this.label6.Text = "Puerto";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(10, 26);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(58, 13);
            this.label11.TabIndex = 0;
            this.label11.Text = "Ip del Host";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.label2);
            this.groupBox4.Controls.Add(this.txtProveedor);
            this.groupBox4.Controls.Add(this.label12);
            this.groupBox4.Controls.Add(this.txtIpRouter);
            this.groupBox4.Location = new System.Drawing.Point(291, 228);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(256, 86);
            this.groupBox4.TabIndex = 4;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Datos del Proveedor Enlace";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(10, 49);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(48, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Empresa";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(10, 26);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(68, 13);
            this.label12.TabIndex = 0;
            this.label12.Text = "Ip del Router";
            // 
            // FrmConfiguracion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(593, 412);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.buttonGuardar);
            this.Controls.Add(this.button_cerrar);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.textBox_empresa_remota);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmConfiguracion";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Configuración Interfase SANAA";
            this.Load += new System.EventHandler(this.FrmConfiguracion_Load);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox textBox_ip_proxy;
        private System.Windows.Forms.TextBox textBox_contrasena_proxy;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox textBox_usuario_proxy;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox_service_name;
        private System.Windows.Forms.TextBox textBox_contrasena_oracle;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBox_usuario_oracle;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox textBox_nombre_empresa;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBox_empresa_remota;
        private System.Windows.Forms.Button button_cerrar;
        private System.Windows.Forms.Button buttonGuardar;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtPuertoSocket;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtIpSocket;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtProveedor;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtIpRouter;
        private System.Windows.Forms.Label label13;
    }
}