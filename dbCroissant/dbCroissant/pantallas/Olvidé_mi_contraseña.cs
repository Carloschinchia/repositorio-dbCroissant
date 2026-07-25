using Biblioteca_clase.Preguntas;
using Biblioteca_clase.UsuarioPreguntas;
using Biblioteca_clase.Usuarios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace dbCroissant.pantallas
{
    public partial class Olvidé_mi_contraseña : Form
    {
        private UsuarioDAO usuarioDAO = new UsuarioDAO();
        private UsuarioPreguntaDAO usuarioPreguntaDAO = new UsuarioPreguntaDAO();
        private PreguntasDAO preguntasDAO = new PreguntasDAO();

        private UsuarioPregunta datosSeguridad;
        private string correoValidado;

        public Olvidé_mi_contraseña()
        {
            InitializeComponent();
            EstadoInicial();
        }

        private void EstadoInicial()
        {
            textBoxPregunta.Enabled = false;
            textBoxRespuesta.Enabled = false;
            textBoxConfirmarcontraseña.Enabled = false;
            textBoxNuevacontraseña.Enabled = false;
            buttonguardar.Enabled = false;
        }

        private void buttonVuscar_Click(object sender, EventArgs e)
        {
            string correo = textBoxemail.Text.Trim();

            if (string.IsNullOrEmpty(correo))
            {
                MessageBox.Show("Escribí tu correo electrónico.");
                return;
            }

            if (!Regex.IsMatch(correo, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Ingresá un correo electrónico válido.");
                return;
            }

            datosSeguridad = usuarioPreguntaDAO.ObtenerUsuarioPreguntaPorCorreo(correo);

            if (datosSeguridad != null)
            {
                correoValidado = correo;

                string textoPregunta = preguntasDAO.ObtenerTextoPorId(datosSeguridad.PreguntaID);
                textBoxPregunta.Text = textoPregunta;
                textBoxRespuesta.Enabled = true;
                textBoxNuevacontraseña.Enabled = true;
                textBoxConfirmarcontraseña.Enabled = true;
                buttonguardar.Enabled = true;

                MessageBox.Show("Correo encontrado. Respondé la pregunta de seguridad.");
            }
            else
            {
                MessageBox.Show("No encontramos una cuenta con ese correo.");
                EstadoInicial();
            }
        }

        private void buttonguardar_Click(object sender, EventArgs e)
        {
            if (datosSeguridad == null || string.IsNullOrEmpty(correoValidado))
            {
                MessageBox.Show("Primero verificá tu correo con el botón Vuscar.");
                return;
            }

            string respuesta = textBoxRespuesta.Text.Trim();
            if (string.IsNullOrEmpty(respuesta))
            {
                MessageBox.Show("Escribí la respuesta de seguridad.");
                return;
            }

            bool esCorrecta = usuarioPreguntaDAO.VerificarRespuesta(datosSeguridad, respuesta);

            if (!esCorrecta)
            {
                MessageBox.Show("La respuesta de seguridad no es correcta.");
                return;
            }

            string nueva = textBoxNuevacontraseña.Text;
            string confirmar = textBoxConfirmarcontraseña.Text;

            if (string.IsNullOrEmpty(nueva) || string.IsNullOrEmpty(confirmar))
            {
                MessageBox.Show("Completá la nueva contraseña y su confirmación.");
                return;
            }

            if (nueva.Length < 6)
            {
                MessageBox.Show("La contraseña debe tener al menos 6 caracteres.");
                return;
            }

            if (nueva != confirmar)
            {
                MessageBox.Show("Las contraseñas no coinciden.");
                return;
            }

            bool actualizado = usuarioDAO.ActualizarContrasena(correoValidado, nueva);

            if (actualizado)
            {
                MessageBox.Show("Contraseña actualizada con éxito. Ya podés iniciar sesión.");
                EstadoInicial();
                Inicio inicio = new Inicio();
                inicio.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("No se pudo actualizar la contraseña. Intentá de nuevo.");
            }
        }

        private void buttoncanseler_Click(object sender, EventArgs e)
        {
            Inicio ini = new Inicio();
            ini.Show();
            this.Hide();
        }
    }
}