using Biblioteca_clase.DirecionUsuario;
using Biblioteca_clase.Pedidos;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Cryptography;
using System.Text;

namespace Biblioteca_clase.Usuarios
{
    public class UsuarioDAO : Conexion
    {
        // metodo validar el inicio de sesion
        public Usuario ValidarYObtenerUsuario(string correo, string contrasenia)
        {
            Usuario usuario = null;

            using (SqlConnection conexion = Obtener_Conexion())
            {
                conexion.Open();
                string consulta = "SELECT Usuario_id, Correo, Contrasena, Nombre, Apellido, Numero, Imagen_perfil, Suscripcion FROM Usuario WHERE Correo = @correo AND Contrasena = @contrasenia";

                using (SqlCommand cmd = new SqlCommand(consulta, conexion))
                {
                    string contrasenaCifrada = Encriptar_Contraseña(contrasenia);

                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@correo", correo);
                    cmd.Parameters.AddWithValue("@contrasenia", contrasenaCifrada);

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
            } // conexión cerrada aquí

            if (usuario != null)
            {
                DireccionUsuarioDAO direccionDAO = new DireccionUsuarioDAO();
                usuario.Direciones = direccionDAO.Odtenerdirecion(usuario.UsuarioID);
            }

            if (usuario != null)
            {
                // cargar direcciones del usuario
                DireccionUsuarioDAO direccionDAO = new DireccionUsuarioDAO();
                usuario.Direciones = direccionDAO.Odtenerdirecion(usuario.UsuarioID);

                // cargar pedidos del usuario
                PedidoDAO pedidoDAO = new PedidoDAO();
                usuario.Pedidos = pedidoDAO.ObtenerPedidosPorUsuario(usuario.UsuarioID);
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
                    string contrasenaCifrada = Encriptar_Contraseña(usuario.Contrasena);

                    guardardatos.Parameters.AddWithValue("@Correo", usuario.Correo);
                    guardardatos.Parameters.AddWithValue("@Contrasena", contrasenaCifrada);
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

        // metodo para actualizar usuarios
        public void ActualizarUsuario(string correo, string nombre, string apellido, string numero, bool suscrip, string Imagen_perfil)
        {
            using (SqlConnection connection = Obtener_Conexion())
            {
                connection.Open();
                string consulta = "UPDATE Usuario SET Correo = @correo, Imagen_perfil = @Imagen_perfil, Nombre = @nombre, Apellido = @apellido, Numero = @numero, Suscripcion = @suscripcion WHERE Correo = @correo;";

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
        }

        // metodo para cambiar la contraseña
        public bool ActualizarContrasena(string correo, string nuevaContrasena)
        {
            int filasAfectadas;
            using (SqlConnection conexion = Obtener_Conexion())
            {
                conexion.Open();
                string consulta = "UPDATE Usuario SET Contrasena = @contrasena WHERE Correo = @correo";

                using (SqlCommand cmd = new SqlCommand(consulta, conexion))
                {
                    string contrasenaCifrada = Encriptar_Contraseña(nuevaContrasena);

                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@contrasena", contrasenaCifrada);
                    cmd.Parameters.AddWithValue("@correo", correo);

                    filasAfectadas = cmd.ExecuteNonQuery();
                }
            }
            return filasAfectadas > 0;
        }

        // metodo para que el correo no se repita
        public bool validarcorreo(string correo)
        {
            using (SqlConnection conexion = Obtener_Conexion())
            {
                conexion.Open();
                string consulata = "SELECT COUNT(*) FROM Usuario WHERE Correo = @Email";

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