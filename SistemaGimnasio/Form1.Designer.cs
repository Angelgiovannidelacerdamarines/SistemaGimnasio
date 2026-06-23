namespace SistemaGimnasio
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtPeso = new System.Windows.Forms.TextBox();
            this.txtMinutos = new System.Windows.Forms.TextBox();
            this.cmbRutina = new System.Windows.Forms.ComboBox();
            this.btnRegistrarAtleta = new System.Windows.Forms.Button();
            this.btnRegistrarSesion = new System.Windows.Forms.Button();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblPeso = new System.Windows.Forms.Label();
            this.lblMinutos = new System.Windows.Forms.Label();
            this.lblRutina = new System.Windows.Forms.Label();
            this.lblResultado = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(135, 30);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(150, 22);
            this.txtNombre.TabIndex = 0;
            // 
            // txtPeso
            // 
            this.txtPeso.Location = new System.Drawing.Point(135, 70);
            this.txtPeso.Name = "txtPeso";
            this.txtPeso.Size = new System.Drawing.Size(150, 22);
            this.txtPeso.TabIndex = 1;
            // 
            // txtMinutos
            // 
            this.txtMinutos.Location = new System.Drawing.Point(135, 150);
            this.txtMinutos.Name = "txtMinutos";
            this.txtMinutos.Size = new System.Drawing.Size(150, 22);
            this.txtMinutos.TabIndex = 3;
            // 
            // cmbRutina
            // 
            this.cmbRutina.FormattingEnabled = true;
            this.cmbRutina.Items.AddRange(new object[] {
            "Boxeo",
            "Levantamiento de pesas",
            "Cardio / HIIT",
            "Sparring"});
            this.cmbRutina.Location = new System.Drawing.Point(135, 190);
            this.cmbRutina.Name = "cmbRutina";
            this.cmbRutina.Size = new System.Drawing.Size(150, 24);
            this.cmbRutina.TabIndex = 4;
            // 
            // btnRegistrarAtleta
            // 
            this.btnRegistrarAtleta.Location = new System.Drawing.Point(310, 30);
            this.btnRegistrarAtleta.Name = "btnRegistrarAtleta";
            this.btnRegistrarAtleta.Size = new System.Drawing.Size(140, 62);
            this.btnRegistrarAtleta.TabIndex = 2;
            this.btnRegistrarAtleta.Text = "Crear Atleta (Constructor)";
            this.btnRegistrarAtleta.UseVisualStyleBackColor = true;
            this.btnRegistrarAtleta.Click += new System.EventHandler(this.btnRegistrarAtleta_Click);
            // 
            // btnRegistrarSesion
            // 
            this.btnRegistrarSesion.Location = new System.Drawing.Point(310, 150);
            this.btnRegistrarSesion.Name = "btnRegistrarSesion";
            this.btnRegistrarSesion.Size = new System.Drawing.Size(140, 64);
            this.btnRegistrarSesion.TabIndex = 5;
            this.btnRegistrarSesion.Text = "Registrar Sesión (Sobrecarga)";
            this.btnRegistrarSesion.UseVisualStyleBackColor = true;
            this.btnRegistrarSesion.Click += new System.EventHandler(this.btnRegistrarSesion_Click);
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(30, 33);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(59, 16);
            this.lblNombre.TabIndex = 6;
            this.lblNombre.Text = "Nombre:";
            // 
            // lblPeso
            // 
            this.lblPeso.AutoSize = true;
            this.lblPeso.Location = new System.Drawing.Point(30, 73);
            this.lblPeso.Name = "lblPeso";
            this.lblPeso.Size = new System.Drawing.Size(70, 16);
            this.lblPeso.TabIndex = 7;
            this.lblPeso.Text = "Peso (Kg):";
            // 
            // lblMinutos
            // 
            this.lblMinutos.AutoSize = true;
            this.lblMinutos.Location = new System.Drawing.Point(30, 153);
            this.lblMinutos.Name = "lblMinutos";
            this.lblMinutos.Size = new System.Drawing.Size(56, 16);
            this.lblMinutos.TabIndex = 8;
            this.lblMinutos.Text = "Minutos:";
            // 
            // lblRutina
            // 
            this.lblRutina.AutoSize = true;
            this.lblRutina.Location = new System.Drawing.Point(30, 193);
            this.lblRutina.Name = "lblRutina";
            this.lblRutina.Size = new System.Drawing.Size(48, 16);
            this.lblRutina.TabIndex = 9;
            this.lblRutina.Text = "Rutina:";
            // 
            // lblResultado
            // 
            this.lblResultado.BackColor = System.Drawing.SystemColors.Info;
            this.lblResultado.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblResultado.Location = new System.Drawing.Point(33, 240);
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.Size = new System.Drawing.Size(417, 80);
            this.lblResultado.TabIndex = 10;
            this.lblResultado.Text = "Esperando acciones...";
            this.lblResultado.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(480, 350);
            this.Controls.Add(this.lblResultado);
            this.Controls.Add(this.lblRutina);
            this.Controls.Add(this.lblMinutos);
            this.Controls.Add(this.lblPeso);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.btnRegistrarSesion);
            this.Controls.Add(this.btnRegistrarAtleta);
            this.Controls.Add(this.cmbRutina);
            this.Controls.Add(this.txtMinutos);
            this.Controls.Add(this.txtPeso);
            this.Controls.Add(this.txtNombre);
            this.Name = "Form1";
            this.Text = "Sistema de Gimnasio - POO";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtPeso;
        private System.Windows.Forms.TextBox txtMinutos;
        private System.Windows.Forms.ComboBox cmbRutina;
        private System.Windows.Forms.Button btnRegistrarAtleta;
        private System.Windows.Forms.Button btnRegistrarSesion;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblPeso;
        private System.Windows.Forms.Label lblMinutos;
        private System.Windows.Forms.Label lblRutina;
        private System.Windows.Forms.Label lblResultado;
    }
}