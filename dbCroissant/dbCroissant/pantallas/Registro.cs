using Biblioteca_clase.Preguntas;
using Biblioteca_clase.Usuarios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace dbCroissant.pantallas
{
    public partial class Registro : Form
    {
        UsuarioDAO usuarioDAO = new UsuarioDAO();
        public Registro()
        {
            InitializeComponent();

            PreguntasDAO dao = new PreguntasDAO();
            List<Pregunta> lista_preguntas = dao.odtener_datos();
            comboBoxPreguntaseguridad.DataSource = lista_preguntas;
            comboBoxPreguntaseguridad.DisplayMember = "PreguntaText";
            comboBoxPreguntaseguridad.ValueMember = "PreguntaID";
        }

        private void buttonRegistar_Click(object sender, EventArgs e)
        {
            // Traemos y limpiamos los valores primero
            string nombres = textBoxNombre.Text.Trim();
            string apellidos = textBoxApellido.Text.Trim();
            string correo = textBoxCorreo.Text.Trim().ToLower();
            string contraceña = textBoxcontarseña.Text;
            string verificacion = textBoxverificasioncontarseña.Text;
            string respuesta = textBoxRespuesta.Text.Trim();
            string imagenmm = @"C:\Users\Carlo\Downloads\perfil.jpg";

            // Validación: nombre obligatorio
            if (string.IsNullOrWhiteSpace(nombres))
            {
                MessageBox.Show("Por favor escriba su nombre.");
                return;
            }

            // Validación: apellido obligatorio
            if (string.IsNullOrWhiteSpace(apellidos))
            {
                MessageBox.Show("Por favor escriba su apellido.");
                return;
            }

            // Validación: correo obligatorio
            if (string.IsNullOrWhiteSpace(correo))
            {
                MessageBox.Show("Por favor escriba su correo.");
                return;
            }

            // (Opcional pero recomendado) Validar formato de correo
            if (!correo.Contains("@") || !correo.Contains("."))
            {
                MessageBox.Show("Por favor escriba un correo válido.");
                return;
            }

            // Validación: correo ya registrado
            bool correoexistente = usuarioDAO.validarcorreo(correo);
            if (correoexistente)
            {
                MessageBox.Show("Este correo ya está registrado.");
                return;
            }

            // Validación: contraseña obligatoria
            if (string.IsNullOrWhiteSpace(contraceña))
            {
                MessageBox.Show("Por favor escriba una contraseña.");
                return;
            }

            // Validación: confirmación de contraseña obligatoria
            if (string.IsNullOrWhiteSpace(verificacion))
            {
                MessageBox.Show("Por favor confirme su contraseña.");
                return;
            }

            // Validación: contraseñas coinciden
            if (contraceña != verificacion)
            {
                MessageBox.Show("Las contraseñas no coinciden.");
                return;
            }

            // (Opcional) Longitud mínima de contraseña
            if (contraceña.Length < 6)
            {
                MessageBox.Show("La contraseña debe tener al menos 6 caracteres.");
                return;
            }

            // Validación: pregunta de seguridad obligatoria
            if (comboBoxPreguntaseguridad.SelectedValue == null)
            {
                MessageBox.Show("Selecciona una pregunta de seguridad.");
                return;
            }

            // Validación: respuesta obligatoria
            if (string.IsNullOrWhiteSpace(respuesta))
            {
                MessageBox.Show("Por favor escriba la respuesta a la pregunta de seguridad.");
                return;
            }

            // ---- Si todo pasó, procedemos a registrar ----

            // 1. Armar el objeto Usuario con lo que escribió el usuario
            Usuario nuevoUsuario = new Usuario
            {
                Nombre = nombres,
                Apellido = apellidos,
                Correo = correo,
                Suscripcion = checkBoxSuscripcion.Checked,
                Contrasena = contraceña,
                Imagen_perfil = imagenmm
            };

            // 2. Insertar el usuario y obtener su Id nuevo
            int usuarioId = usuarioDAO.Insertar_usuario(nuevoUsuario);

            // 3. Tomar la pregunta seleccionada
            int preguntaId = (int)comboBoxPreguntaseguridad.SelectedValue;

            // 4. Insertar en Usuario_Pregunta usando el Id que acabamos de generar
            PreguntasDAO preguntasDao = new PreguntasDAO();
            preguntasDao.Insertar_usuario_pregunta(usuarioId, preguntaId, respuesta);

            MessageBox.Show("¡Usuario registrado con éxito!");
            Inicio inicio = new Inicio();
            inicio.Show();
            this.Hide();
        }

        private void buttonCanselar_Click(object sender, EventArgs e)
        {
            Inicio ini = new Inicio();
            ini.Show();
            this.Hide();
        }
    }
}
