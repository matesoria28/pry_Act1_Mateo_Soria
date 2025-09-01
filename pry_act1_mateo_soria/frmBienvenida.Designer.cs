namespace pry_act1_mateo_soria
{
    partial class frmBienvenida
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
            lblSintepartSRL = new Label();
            lblBienvenido = new Label();
            SuspendLayout();
            // 
            // lblSintepartSRL
            // 
            lblSintepartSRL.AutoSize = true;
            lblSintepartSRL.Font = new Font("SansSerif", 40F, FontStyle.Bold, GraphicsUnit.Point, 2);
            lblSintepartSRL.Location = new Point(109, 65);
            lblSintepartSRL.Name = "lblSintepartSRL";
            lblSintepartSRL.Size = new Size(384, 63);
            lblSintepartSRL.TabIndex = 0;
            lblSintepartSRL.Text = "Sintepart SRL";
            lblSintepartSRL.Click += lblSintepartSRL_Click;
            // 
            // lblBienvenido
            // 
            lblBienvenido.AutoSize = true;
            lblBienvenido.Font = new Font("Segoe UI", 20F);
            lblBienvenido.Location = new Point(227, 202);
            lblBienvenido.Name = "lblBienvenido";
            lblBienvenido.Size = new Size(149, 37);
            lblBienvenido.TabIndex = 1;
            lblBienvenido.Text = "Bienvenido";
            // 
            // frmBienvenida
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.CornflowerBlue;
            ClientSize = new Size(604, 362);
            Controls.Add(lblBienvenido);
            Controls.Add(lblSintepartSRL);
            Font = new Font("Segoe UI", 9F);
            Name = "frmBienvenida";
            Text = "Bienvenida";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSintepartSRL;
        private Label lblBienvenido;
    }
}