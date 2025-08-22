namespace vistas.Formulario
{
    partial class frmPrincipalRegistro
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPrincipalRegistro));
            this.panel1 = new System.Windows.Forms.Panel();
            this.pnlPrincipal = new System.Windows.Forms.Panel();
            this.btncrearCuenta = new System.Windows.Forms.Button();
            this.btnInicarsesion = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.btnInicarsesion);
            this.panel1.Controls.Add(this.btncrearCuenta);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(200, 553);
            this.panel1.TabIndex = 0;
            // 
            // pnlPrincipal
            // 
            this.pnlPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPrincipal.Location = new System.Drawing.Point(200, 0);
            this.pnlPrincipal.Name = "pnlPrincipal";
            this.pnlPrincipal.Size = new System.Drawing.Size(642, 553);
            this.pnlPrincipal.TabIndex = 1;
            // 
            // btncrearCuenta
            // 
            this.btncrearCuenta.Location = new System.Drawing.Point(12, 482);
            this.btncrearCuenta.Name = "btncrearCuenta";
            this.btncrearCuenta.Size = new System.Drawing.Size(75, 23);
            this.btncrearCuenta.TabIndex = 0;
            this.btncrearCuenta.Text = "Crear Cuenta";
            this.btncrearCuenta.UseVisualStyleBackColor = true;
            this.btncrearCuenta.Click += new System.EventHandler(this.btncrearCuenta_Click);
            // 
            // btnInicarsesion
            // 
            this.btnInicarsesion.Location = new System.Drawing.Point(110, 482);
            this.btnInicarsesion.Name = "btnInicarsesion";
            this.btnInicarsesion.Size = new System.Drawing.Size(75, 23);
            this.btnInicarsesion.TabIndex = 1;
            this.btnInicarsesion.Text = "Inicar Sesion";
            this.btnInicarsesion.UseVisualStyleBackColor = true;
            this.btnInicarsesion.Click += new System.EventHandler(this.btnInicarsesion_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(28, 169);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(157, 152);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 7;
            this.pictureBox1.TabStop = false;
            // 
            // frmPrincipalRegistro
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(842, 553);
            this.Controls.Add(this.pnlPrincipal);
            this.Controls.Add(this.panel1);
            this.Name = "frmPrincipalRegistro";
            this.Text = "frmPrincipalRegistro";
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnInicarsesion;
        private System.Windows.Forms.Button btncrearCuenta;
        private System.Windows.Forms.Panel pnlPrincipal;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}