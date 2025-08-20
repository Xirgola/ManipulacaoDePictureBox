namespace ManipulacaoDePictureBox
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblTemperatura = new System.Windows.Forms.Label();
            this.txbTemperatura = new System.Windows.Forms.TextBox();
            this.BtnVerificar = new System.Windows.Forms.Button();
            this.pibFoto = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.lblDia = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pibFoto)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Mongolian Baiti", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(63, 26);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(332, 30);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Verificador de temperatura";
            // 
            // lblTemperatura
            // 
            this.lblTemperatura.AutoSize = true;
            this.lblTemperatura.Location = new System.Drawing.Point(32, 152);
            this.lblTemperatura.Name = "lblTemperatura";
            this.lblTemperatura.Size = new System.Drawing.Size(229, 20);
            this.lblTemperatura.TabIndex = 1;
            this.lblTemperatura.Text = "Digite a temperatura(em °C):";
            // 
            // txbTemperatura
            // 
            this.txbTemperatura.Location = new System.Drawing.Point(267, 143);
            this.txbTemperatura.Name = "txbTemperatura";
            this.txbTemperatura.Size = new System.Drawing.Size(128, 29);
            this.txbTemperatura.TabIndex = 2;
            // 
            // BtnVerificar
            // 
            this.BtnVerificar.Location = new System.Drawing.Point(93, 225);
            this.BtnVerificar.Name = "BtnVerificar";
            this.BtnVerificar.Size = new System.Drawing.Size(282, 39);
            this.BtnVerificar.TabIndex = 3;
            this.BtnVerificar.Text = "Verificar Temperatura";
            this.BtnVerificar.UseVisualStyleBackColor = true;
            this.BtnVerificar.Click += new System.EventHandler(this.BtnVerificar_Click);
            // 
            // pibFoto
            // 
            this.pibFoto.Location = new System.Drawing.Point(93, 306);
            this.pibFoto.Name = "pibFoto";
            this.pibFoto.Size = new System.Drawing.Size(282, 117);
            this.pibFoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pibFoto.TabIndex = 4;
            this.pibFoto.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(401, 26);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(60, 40);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 5;
            this.pictureBox2.TabStop = false;
            // 
            // lblDia
            // 
            this.lblDia.AutoSize = true;
            this.lblDia.Location = new System.Drawing.Point(34, 439);
            this.lblDia.Name = "lblDia";
            this.lblDia.Size = new System.Drawing.Size(14, 20);
            this.lblDia.TabIndex = 6;
            this.lblDia.Text = ".";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(678, 495);
            this.Controls.Add(this.lblDia);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pibFoto);
            this.Controls.Add(this.BtnVerificar);
            this.Controls.Add(this.txbTemperatura);
            this.Controls.Add(this.lblTemperatura);
            this.Controls.Add(this.lblTitulo);
            this.Font = new System.Drawing.Font("Mongolian Baiti", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.Name = "Form1";
            this.Text = "manipulação de PictureBox";
            ((System.ComponentModel.ISupportInitialize)(this.pibFoto)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblTemperatura;
        private System.Windows.Forms.TextBox txbTemperatura;
        private System.Windows.Forms.Button BtnVerificar;
        private System.Windows.Forms.PictureBox pibFoto;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label lblDia;
    }
}

