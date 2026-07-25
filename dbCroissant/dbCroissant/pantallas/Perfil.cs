using Biblioteca_clase.Direcciones;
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
    public partial class Perfil : Form
    {
        private string rutaImagenSeleccionada = string.Empty;
        private Usuario usuario;
        private int contadorCampos = 0;
        private bool prefiereDomicilioInicial = false;
        private bool cargandoDatos = true; // Empieza en true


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

            // 2. Cargar imagen de perfil existente (Corrección de llaves aquí)
            if (!string.IsNullOrEmpty(usuario.Imagen_perfil))
            {
                if (System.IO.File.Exists(usuario.Imagen_perfil))
                {
                    pictureBoximagen.Image = Image.FromFile(usuario.Imagen_perfil);
                    pictureBoximagen.SizeMode = PictureBoxSizeMode.Zoom;
                    rutaImagenSeleccionada = usuario.Imagen_perfil; // Guardamos la ruta actual
                }
            }



            bool prefiereDomicilio = false;
            

            // 3. Recorremos las direcciones del usuario
            if (usuario.Direcciones != null)
            {
                foreach (var dir in usuario.Direcciones)
                {
                    string tipoLimpio = dir.TipoEntrega.Trim().ToLower();

                    if (tipoLimpio == "casa")
                    {
                        textBoxHome.Text = dir.DireccionCompleta;
                        if (dir.Preferida)
                        {
                            lblHome.Text += " ★";
                            prefiereDomicilio = true;
                        }
                    }
                    else if (tipoLimpio == "trabajo")
                    {
                        textBoxWork.Text = dir.DireccionCompleta;
                        if (dir.Preferida)
                        {
                            lblWork.Text += " ★";
                            prefiereDomicilio = true;
                        }
                    }
                }
            }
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

        private void buttonDireccion_Click(object sender, EventArgs e)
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

            this.panel1.Controls.Add(nuevaEtiqueta);
            this.panel1.Controls.Add(nuevoTextBox);

            this.panel1.AutoScrollMinSize = new Size(0, nuevoTextBox.Bottom);
            this.panel1.ScrollControlIntoView(nuevoTextBox);

            contadorCampos++;
        }
        private void Activar(Usuario usuario)
        {
            if (usuario == null || cargandoDatos) return;

            bool cambioControlEntrega = radioButtonDelivery.Checked != prefiereDomicilioInicial;

            // Se activa si cambió algún texto, la suscripción O si la ruta de la imagen cambió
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

                // Guardar la ruta física del archivo
                rutaImagenSeleccionada = buscarImagen.FileName;

                // Forzar la validación para activar el botón guardar tras elegir imagen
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

            UsuarioDAO usuarioDAO = new UsuarioDAO();
            usuarioDAO.ActualizarUsuario(
                textBoxcorreo.Text,
                textBoxNombre.Text,
                textBoxApellido.Text,
                textBoxNumero.Text,
                checkBoxsucrision.Checked,
                rutaImagenSeleccionada
            );

            MessageBox.Show("Se actualizó con éxito", "Éxito");

            // Actualizar el objeto local para simular la persistencia en esta sesión
            usuario.Nombre = textBoxNombre.Text;
            usuario.Apellido = textBoxApellido.Text;
            usuario.Numero = textBoxNumero.Text;
            usuario.Suscripcion = checkBoxsucrision.Checked;
            usuario.Imagen_perfil = rutaImagenSeleccionada;
            prefiereDomicilioInicial = radioButtonDelivery.Checked;
            Activar(usuario);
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
