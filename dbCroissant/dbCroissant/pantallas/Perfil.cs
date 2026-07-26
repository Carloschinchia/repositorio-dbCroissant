using Biblioteca_clase.Usuarios;
using Biblioteca_clase.DirecionUsuario;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace dbCroissant.pantallas
{
    public partial class Perfil : Form
    {
        private string rutaImagenSeleccionada = string.Empty;
        private Usuario usuario;
        private int contadorCampos = 0;
        private bool prefiereDomicilioInicial = false;
        private bool cargandoDatos = true;

        // id de la direccion de casa y trabajo, para saber si insertar o actualizar
        private int direccionCasaId = 0;
        private int direccionTrabajoId = 0;

        // lista de los textbox extra con su id de direccion
        private List<(TextBox textBox, int direccionUsuarioId)> direccionesExtra = new List<(TextBox, int)>();

        public Perfil(Usuario usuarioValidado)
        {
            InitializeComponent();
            usuario = usuarioValidado;

            GetUsuario(usuario);
            cargandoDatos = false;

            Activar(usuario);
        }

        private void GetUsuario(Usuario usuario)
        {
            if (usuario == null) return;

            // 1. Datos básicos del usuario
            textBoxNombre.Text = usuario.Nombre;
            textBoxApellido.Text = usuario.Apellido;
            textBoxcorreo.Text = usuario.Correo;
            textBoxNumero.Text = usuario.Numero ?? "";
            checkBoxsucrision.Checked = usuario.Suscripcion;

            // 2. Cargar imagen de perfil existente
            if (!string.IsNullOrEmpty(usuario.Imagen_perfil))
            {
                if (System.IO.File.Exists(usuario.Imagen_perfil))
                {
                    pictureBoximagen.Image = Image.FromFile(usuario.Imagen_perfil);
                    pictureBoximagen.SizeMode = PictureBoxSizeMode.Zoom;
                    rutaImagenSeleccionada = usuario.Imagen_perfil;
                }
            }

            // 3. Preferencia de entrega (Delivery vs Pickup)
            bool prefiereDomicilio = usuario.Direciones != null &&
                                      usuario.Direciones.Exists(d =>
                                          d.Preferida &&
                                          (string.Equals(d.Tipo_Direccion, "casa", StringComparison.OrdinalIgnoreCase) ||
                                           string.Equals(d.Tipo_Direccion, "trabajo", StringComparison.OrdinalIgnoreCase)));

            prefiereDomicilioInicial = prefiereDomicilio;

            if (prefiereDomicilioInicial)
            {
                radioButtonDelivery.Checked = true;
                radioButtonPickup.Checked = false;
            }
            else
            {
                radioButtonPickup.Checked = true;
                radioButtonDelivery.Checked = false;
            }

            // 3.5 cargar direcciones en los textbox
            var casa = usuario.Direciones?.Find(d => string.Equals(d.Tipo_Direccion, "casa", StringComparison.OrdinalIgnoreCase));
            var trabajo = usuario.Direciones?.Find(d => string.Equals(d.Tipo_Direccion, "trabajo", StringComparison.OrdinalIgnoreCase));

            if (casa != null)
            {
                textBoxHome.Text = FormatearDireccion(casa);
                direccionCasaId = casa.Direccion_Usuario_id;
            }

            if (trabajo != null)
            {
                textBoxWork.Text = FormatearDireccion(trabajo);
                direccionTrabajoId = trabajo.Direccion_Usuario_id;
            }

            // direcciones extra que no son casa ni trabajo
            var extras = usuario.Direciones?.FindAll(d =>
                !string.Equals(d.Tipo_Direccion, "casa", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(d.Tipo_Direccion, "trabajo", StringComparison.OrdinalIgnoreCase));

            if (extras != null)
            {
                foreach (var extra in extras)
                {
                    AgregarCampoDireccionExtra(extra);
                }
            }

            // 4. Historial de pedidos cargado en el DataGridView
            dataGridViewtabla.DataSource = null;
            if (usuario.Pedidos != null && usuario.Pedidos.Count > 0)
            {
                dataGridViewtabla.DataSource = usuario.Pedidos;

                if (dataGridViewtabla.Columns["PedidoID"] != null)
                    dataGridViewtabla.Columns["PedidoID"].HeaderText = "ID Pedido";

                if (dataGridViewtabla.Columns["FechaPedido"] != null)
                    dataGridViewtabla.Columns["FechaPedido"].HeaderText = "Fecha";

                if (dataGridViewtabla.Columns["ImporteTotal"] != null)
                    dataGridViewtabla.Columns["ImporteTotal"].HeaderText = "Total";

                if (dataGridViewtabla.Columns["ResumenPedido"] != null)
                    dataGridViewtabla.Columns["ResumenPedido"].Visible = false;
            }
        }

        // metodo para pasar una direccion a una sola linea de texto
        private string FormatearDireccion(DireccionUsuario d)
        {
            if (d == null) return "";
            return $"{d.Calle}, {d.Nombre_ciudad}, {d.Codigo_postal}, {d.Nombre_pais}";
        }

        // metodo para separar la linea de texto en calle, ciudad, codigo postal y pais
        private (string calle, string ciudad, string codigoPostal, string pais) ParsearLinea(string texto)
        {
            var partes = texto.Split(',');
            string calle = partes.Length > 0 ? partes[0].Trim() : "";
            string ciudad = partes.Length > 1 ? partes[1].Trim() : "";
            string cp = partes.Length > 2 ? partes[2].Trim() : "";
            string pais = partes.Length > 3 ? partes[3].Trim() : "";
            return (calle, ciudad, cp, pais);
        }

        private void buttonDireccion_Click(object sender, EventArgs e)
        {
            AgregarCampoDireccionExtra(null);
        }

        // metodo para crear un textbox de direccion extra
        private void AgregarCampoDireccionExtra(DireccionUsuario direccionExistente)
        {
            Label nuevaEtiqueta = new Label();
            nuevaEtiqueta.Text = $"Extra {contadorCampos + 1}:";
            nuevaEtiqueta.Left = textBoxHome.Left - 90;
            nuevaEtiqueta.Top = textBoxWork.Bottom + 20 + (contadorCampos * 35);
            nuevaEtiqueta.Size = new Size(65, 20);

            TextBox nuevoTextBox = new TextBox();
            nuevoTextBox.Left = textBoxHome.Left;
            nuevoTextBox.Top = nuevaEtiqueta.Top;
            nuevoTextBox.Size = new Size(textBoxHome.Width, textBoxHome.Height);
            nuevoTextBox.TextChanged += (s, ev) => Activar(usuario);

            if (direccionExistente != null)
            {
                nuevoTextBox.Text = FormatearDireccion(direccionExistente);
            }

            this.panel1.Controls.Add(nuevaEtiqueta);
            this.panel1.Controls.Add(nuevoTextBox);

            this.panel1.AutoScrollMinSize = new Size(0, nuevoTextBox.Bottom);
            this.panel1.ScrollControlIntoView(nuevoTextBox);

            direccionesExtra.Add((nuevoTextBox, direccionExistente?.Direccion_Usuario_id ?? 0));

            contadorCampos++;
        }

        private void Activar(Usuario usuario)
        {
            if (usuario == null || cargandoDatos) return;

            bool cambioControlEntrega = radioButtonDelivery.Checked != prefiereDomicilioInicial;

            if (textBoxNombre.Text != usuario.Nombre ||
                textBoxApellido.Text != usuario.Apellido ||
                textBoxcorreo.Text != usuario.Correo ||
                textBoxNumero.Text != usuario.Numero ||
                checkBoxsucrision.Checked != usuario.Suscripcion ||
                rutaImagenSeleccionada != usuario.Imagen_perfil ||
                cambioControlEntrega)
            {
                buttonGuardar.Enabled = true;
            }
            else
            {
                buttonGuardar.Enabled = false;
            }
        }

        private void buttonsuvirhimagen_Click(object sender, EventArgs e)
        {
            OpenFileDialog buscarImagen = new OpenFileDialog();
            buscarImagen.Filter = "Archivos de Imagen (*.jpg; *.jpeg; *.png; *.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
            buscarImagen.Title = "Seleccione una imagen para cargar";

            if (buscarImagen.ShowDialog() == DialogResult.OK)
            {
                pictureBoximagen.Image = Image.FromFile(buscarImagen.FileName);
                pictureBoximagen.SizeMode = PictureBoxSizeMode.Zoom;

                rutaImagenSeleccionada = buscarImagen.FileName;

                Activar(usuario);
            }
        }

        private void buttonGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(rutaImagenSeleccionada))
            {
                MessageBox.Show("Por favor, seleccione una imagen de perfil.", "Validación");
                return;
            }

            try
            {
                UsuarioDAO usuarioDAO = new UsuarioDAO();
                usuarioDAO.ActualizarUsuario(
                    textBoxcorreo.Text,
                    textBoxNombre.Text,
                    textBoxApellido.Text,
                    textBoxNumero.Text,
                    checkBoxsucrision.Checked,
                    rutaImagenSeleccionada
                );

                DireccionUsuarioDAO direccionDAO = new DireccionUsuarioDAO();

                // guardar si prefiere delivery o pickup
                direccionDAO.ActualizarPreferenciaEntrega(usuario.UsuarioID, radioButtonDelivery.Checked);

                // guardar direccion de casa
                if (!string.IsNullOrWhiteSpace(textBoxHome.Text))
                {
                    var (calle, ciudad, cp, pais) = ParsearLinea(textBoxHome.Text);
                    direccionDAO.GuardarDireccion(direccionCasaId, usuario.UsuarioID, "casa", calle, ciudad, cp, pais);
                }

                // guardar direccion de trabajo
                if (!string.IsNullOrWhiteSpace(textBoxWork.Text))
                {
                    var (calle, ciudad, cp, pais) = ParsearLinea(textBoxWork.Text);
                    direccionDAO.GuardarDireccion(direccionTrabajoId, usuario.UsuarioID, "trabajo", calle, ciudad, cp, pais);
                }

                // guardar direcciones extra
                foreach (var (textBox, id) in direccionesExtra)
                {
                    if (!string.IsNullOrWhiteSpace(textBox.Text))
                    {
                        var (calle, ciudad, cp, pais) = ParsearLinea(textBox.Text);
                        direccionDAO.GuardarDireccion(id, usuario.UsuarioID, "otro", calle, ciudad, cp, pais);
                    }
                }

                MessageBox.Show("Se actualizó con éxito", "Éxito");

                usuario.Nombre = textBoxNombre.Text;
                usuario.Apellido = textBoxApellido.Text;
                usuario.Numero = textBoxNumero.Text;
                usuario.Suscripcion = checkBoxsucrision.Checked;
                usuario.Imagen_perfil = rutaImagenSeleccionada;
                prefiereDomicilioInicial = radioButtonDelivery.Checked;
                Activar(usuario);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar los cambios: " + ex.Message, "Error");
            }
        }

        private void textBoxNombre_TextChanged(object sender, EventArgs e)
        {
            Activar(usuario);
        }

        private void buttonRegresar_Click(object sender, EventArgs e)
        {
            Inicio ini = new Inicio();
            ini.Show();
            this.Hide();
        }

        private void textBoxApellido_TextChanged_1(object sender, EventArgs e)
        {
            Activar(usuario);
        }

        private void textBoxcorreo_TextChanged(object sender, EventArgs e)
        {
            Activar(usuario);
        }

        private void textBoxNumero_TextChanged(object sender, EventArgs e)
        {
            Activar(usuario);
        }

        private void checkBoxsucrision_CheckedChanged(object sender, EventArgs e)
        {
            Activar(usuario);
        }

        private void radioButtonPickup_CheckedChanged(object sender, EventArgs e)
        {
            Activar(usuario);
        }

        private void radioButtonDelivery_CheckedChanged(object sender, EventArgs e)
        {
            Activar(usuario);
        }
    }
}