using Biblioteca_clase.Usuarios;
using dbCroissant.pantallas;

namespace dbCroissant
{
    public partial class Inicio : Form
    {
        UsuarioDAO usuarioDAO = new UsuarioDAO();
        public Inicio()
        {
            InitializeComponent();
        }


        private void buttonLogin_Click(object sender, EventArgs e)
        {
            string correoInput = textBoxEmail.Text.Trim();
            string contraseniaInput = textBoxContraceña.Text.Trim();

            // Validamos en la BD
            Usuario usuarioValidado = usuarioDAO.ValidarYObtenerUsuario(correoInput, contraseniaInput);

            if (usuarioValidado != null)
            {
                // Si el usuario existe, abrimos la siguiente pantalla y le enviamos los datos
                Perfil pantallaPerfil = new Perfil(usuarioValidado);

                this.Hide(); // Ocultamos el login
                pantallaPerfil.Show(); // Mostramos el perfil con los datos
            }
            else
            {
                MessageBox.Show("Correo o contraseña incorrectos. Intenta de nuevo.");
            }
        }

        private void buttoncrearcuenta_Click(object sender, EventArgs e)
        {
            Registro registro = new Registro();
            registro.Show();
            this.Hide();
        }

        private void linkLabelolvidastecontaseña_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Olvidé_mi_contraseña olvide = new Olvidé_mi_contraseña();
            olvide.Show();
            this.Hide();
        }

     
    }
}
