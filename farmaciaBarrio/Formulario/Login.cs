using farmaciaBarrio.Formulario;
using FarmaciaBarrio.Modelos;
using FarmaciaBarrio.Negocio;

namespace farmaciaBarrio
{
    public partial class Login : Form
    {
        private readonly UsuarioBLL _usuarioBll = new UsuarioBLL();

        public Login()
        {
            InitializeComponent();
        }

        private void lblcontrasena_Click(object sender, EventArgs e)
        {

        }

    

        private async void btnIngresar_Click(object sender, EventArgs e)
        {

            btnIngresar.Enabled = false;
            try
            {
                Usuario usuario = await _usuarioBll.IniciarSesionAsync(txtUsuario.Text, txtcontrasena.Text);

                Inventario frmPrincipal = new Inventario(usuario);
                this.Hide();
                frmPrincipal.FormClosed += (s, args) => this.Close();
                frmPrincipal.Show();
            }
            catch (ReglaFarmaciaException ex)
            {
                MessageBox.Show(ex.Message, "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error de conexión: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnIngresar.Enabled = true;
            }
        }
    }
}

