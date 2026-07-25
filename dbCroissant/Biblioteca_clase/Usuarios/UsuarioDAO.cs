using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using static System.ComponentModel.Design.ObjectSelectorEditor;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Biblioteca_clase.Usuarios 
{
    public class UsuarioDAO : Conexion
    {

        // metodo balidar el inisio de cesion
        public Usuario ValidarYObtenerUsuario(string correo, string contrasenia)
        {
            Usuario usuario = null;
            using (SqlConnection conexion = Obtener_Conexion())
            {
                conexion.Open();
                string consulta = "SELECT Usuario_id, Correo, Contrasena, Nombre, Apellido, Numero, Imagen_perfil, Suscripcion FROM Usuario WHERE Correo = @correo AND Contrasena = @contrasenia";

                using (SqlCommand cmd = new SqlCommand(consulta, conexion))
                {
                    // AQUÍ ENCRIPTAMOS LA CONTRASEÑA QUE ESCRIBIÓ EL USUARIO EN EL LOGIN
                    string contrasenaCifrada = Encriptar_Contraseña(contrasenia);

                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@correo", correo);
                    cmd.Parameters.AddWithValue("@contrasenia", contrasenaCifrada); // <-- Comparamos contra la cifrada

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            usuario = new Usuario
                            {
                                UsuarioID = Convert.ToInt32(reader["Usuario_id"]),
                                Contrasena = reader["Contrasena"].ToString(),
                                Correo = reader["Correo"].ToString(),
                                Nombre = reader["Nombre"].ToString(),
                                Apellido = reader["Apellido"].ToString(),
                                Numero = reader["Numero"] == DBNull.Value ? null : reader["Numero"].ToString(),
                                Imagen_perfil = reader["Imagen_perfil"] == DBNull.Value ? null : reader["Imagen_perfil"].ToString(),
                                Suscripcion = Convert.ToBoolean(reader["Suscripcion"])
                            };
                        }
                    }
                }
            }
            if (usuario != null)
            {
                // Instanciamos el DAO de direcciones que acabas de crear
                Biblioteca_clase.Direcciones.DireccionDAO dirDao = new Biblioteca_clase.Direcciones.DireccionDAO();

                // Ejecutamos la consulta con INNER JOIN y guardamos el resultado en el usuario
                usuario.Direcciones = dirDao.ObtenerDireccionesPorUsuario(usuario.UsuarioID);
            }
            // pedidos
            if (usuario != null)
            {
                // Carga de direcciones existente
                Biblioteca_clase.Direcciones.DireccionDAO dirDao = new Biblioteca_clase.Direcciones.DireccionDAO();
                usuario.Direcciones = dirDao.ObtenerDireccionesPorUsuario(usuario.UsuarioID);

                // ¡NUEVO!: Carga de historial de pedidos
                Biblioteca_clase.Pedidos.PedidoDAO pedDao = new Biblioteca_clase.Pedidos.PedidoDAO();
                usuario.Pedidos = pedDao.ObtenerPedidosPorUsuario(usuario.UsuarioID);
            }
            return usuario;
        }

        // metodo para guardar usuario
        public int Insertar_usuario(Usuario usuario)
        {
            int nuevoId = 0;

            using (SqlConnection conexion = Obtener_Conexion())
            {
                conexion.Open();
                string consulta = @"INSERT INTO Usuario (Correo, Contrasena, Nombre, Apellido, Numero, Imagen_perfil, Suscripcion)
                     OUTPUT INSERTED.Usuario_id
                     VALUES (@Correo, @Contrasena, @Nombre, @Apellido, @Numero, @Imagen_perfil, @Suscripcion)";

                using (SqlCommand guardardatos = new SqlCommand(consulta, conexion))
                {
                    // AQUÍ ENCRIPTAMOS LA CONTRASEÑA ANTES DE GUARDARLA
                    string contrasenaCifrada = Encriptar_Contraseña(usuario.Contrasena);

                    guardardatos.Parameters.AddWithValue("@Correo", usuario.Correo);
                    guardardatos.Parameters.AddWithValue("@Contrasena", contrasenaCifrada); // <-- Pasamos la cifrada
                    guardardatos.Parameters.AddWithValue("@Nombre", usuario.Nombre);
                    guardardatos.Parameters.AddWithValue("@Apellido", usuario.Apellido);
                    guardardatos.Parameters.AddWithValue("@Numero", (object?)usuario.Numero ?? DBNull.Value);
                    guardardatos.Parameters.AddWithValue("@Imagen_perfil", (object?)usuario.Imagen_perfil ?? DBNull.Value);
                    guardardatos.Parameters.AddWithValue("@Suscripcion", usuario.Suscripcion);

                    nuevoId = (int)guardardatos.ExecuteScalar();
                }
            }
            return nuevoId;
        }

        // metodo para atualisar usuarios
        public void ActualizarUsuario(string correo, string nombre, string apellido, string numero, bool suscrip, string Imagen_perfil)
        {

            using (SqlConnection connection = Obtener_Conexion())
            {
                connection.Open();
                string consulta = "UPDATE Usuario SET Correo = @correo, Imagen_perfil =@Imagen_perfil, Nombre = @nombre, Apellido = @apellido, Numero = @numero, Suscripcion = @suscripcion WHERE Correo = @correo;";

                try
                {
                    using (SqlCommand command = new SqlCommand(consulta, connection))
                    {
                        command.Parameters.AddWithValue("@correo", correo);
                        command.Parameters.AddWithValue("@nombre", nombre);
                        command.Parameters.AddWithValue("@apellido", apellido);
                        command.Parameters.AddWithValue("@numero", numero);
                        command.Parameters.AddWithValue("@suscripcion", suscrip);
                        command.Parameters.AddWithValue("@Imagen_perfil", Imagen_perfil);
                        command.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al actualizar: " + ex.Message);
                }
            }
        }
        // metodo para cambiar la contraceña
        public bool ActualizarContrasena(string correo, string nuevaContrasena)
        {
            int filasAfectadas;
            using (SqlConnection conexion = Obtener_Conexion())
            {
                conexion.Open();
                string consulta = "UPDATE Usuario SET Contrasena = @contrasena WHERE Correo = @correo";

                using (SqlCommand cmd = new SqlCommand(consulta, conexion))
                {
                    // AQUÍ ENCRIPTAMOS LA NUEVA CONTRASEÑA
                    string contrasenaCifrada = Encriptar_Contraseña(nuevaContrasena);

                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@contrasena", contrasenaCifrada); // <-- Guardamos la cifrada
                    cmd.Parameters.AddWithValue("@correo", correo);

                    filasAfectadas = cmd.ExecuteNonQuery();
                }
            }
            return filasAfectadas > 0;
        }
        // metodo para que el coreo no se repita y que 
        public bool validarcorreo(string correo) 
        { 
            using (SqlConnection conexion = Obtener_Conexion())
            {
                conexion.Open();
                string consulata = "SELECT COUNT(*) FROM Usuario WHERE Correo= @Email";

                using (SqlCommand cmd = new SqlCommand(consulata, conexion))
                {
                    cmd.Parameters.AddWithValue("@Email", correo);
                    int cantidad = (int)cmd.ExecuteScalar();
                    return cantidad > 0;  
                }
            }
        }
        // metodo para cifrar la contraseña 
        public string Encriptar_Contraseña(string contraceña)
        {
            using (SHA256 encriptar = SHA256.Create())
            {
                byte[] bytes = encriptar.ComputeHash(Encoding.UTF8.GetBytes(contraceña));
                return Convert.ToBase64String(bytes);
            }
        }

    }
}
