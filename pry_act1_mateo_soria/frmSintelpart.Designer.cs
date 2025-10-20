namespace pry_act1_mateo_soria
{
    partial class frmSintelpart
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
            lblBienvenido = new Label();
            lblSintelpart = new Label();
            SuspendLayout();
            // 
            // lblBienvenido
            // 
            lblBienvenido.AutoSize = true;
            lblBienvenido.Font = new Font("Segoe UI", 20F);
            lblBienvenido.Location = new Point(221, 50);
            lblBienvenido.Name = "lblBienvenido";
            lblBienvenido.Size = new Size(149, 37);
            lblBienvenido.TabIndex = 1;
            lblBienvenido.Text = "Bienvenido";
            lblBienvenido.Click += lblBienvenido_Click;
            // 
            // lblSintelpart
            // 
            lblSintelpart.AutoSize = true;
            lblSintelpart.Font = new Font("Segoe UI", 30F, FontStyle.Bold);
            lblSintelpart.Location = new Point(160, 141);
            lblSintelpart.Name = "lblSintelpart";
            lblSintelpart.Size = new Size(288, 54);
            lblSintelpart.TabIndex = 2;
            lblSintelpart.Text = "Sintelpart SRL";
            // 
            // frmSintelpart
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.CornflowerBlue;
            ClientSize = new Size(604, 362);
            Controls.Add(lblSintelpart);
            Controls.Add(lblBienvenido);
            Font = new Font("Segoe UI", 9F);
            Name = "frmSintelpart";
            Text = "Bienvenida";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblBienvenido;
        private Label lblSintelpart;
    }
}