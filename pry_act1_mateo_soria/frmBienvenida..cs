using pry_act1_mateo_soria;

namespace pry_Act1_Mateo_Soria
{
    public partial class frmBienvenida : Form
    {
        public frmBienvenida()
        {
            InitializeComponent();
        }

        private void lblUsuario_Click(object sender, EventArgs e)
        {

        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            frmSintelpart frmSintelpart = new frmSintelpart();
            frmSintelpart.ShowDialog();
        }

        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {
            if (txtUsuario.Text == "")
            {
                txtContraseña.Enabled = false;

            }
            else
            {
                txtContraseña.Enabled = true;
            }
        }
    }
}
