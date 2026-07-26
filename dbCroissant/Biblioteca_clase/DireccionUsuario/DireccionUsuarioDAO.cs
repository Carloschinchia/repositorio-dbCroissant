using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace Biblioteca_clase.DirecionUsuario
{
    public class DireccionUsuarioDAO : Conexion
    {
        // ==========================================================
        // MÉTODO EXISTENTE: trae todas las direcciones de un usuario
        // (Casa, Trabajo, y cualquier "extra" que tenga guardada)
        // ==========================================================
        public List<DireccionUsuario> Odtenerdirecion(int id_usuario)
        {
            List<DireccionUsuario> listadirecion = new List<DireccionUsuario>();
            using (SqlConnection conexion = Obtener_Conexion())
            {
                conexion.Open();
                string consulta = "SELECT Direccion_Usuario.Direccion_usuario_id AS id, Direccion.Tipo_Direccion, " +
                    "Direccion_Usuario.Preferida, Direccion_Usuario.Calle, \r\nDireccion_Usuario.Nombre_pais," +
                    " Direccion_Usuario.Nombre_ciudad, Direccion_Usuario.Codigo_postal FROM Direccion_Usuario\r\nINNER " +
                    "JOIN Direccion ON Direccion_Usuario.Direccion_id = Direccion.Direccion_id " +
                    "WHERE Direccion_Usuario.Usuario_id = @id_usuario;";

                using (SqlCommand cmd = new SqlCommand(consulta, conexion))
                {
                    cmd.CommandType = System.Data.CommandType.Text;
                    cmd.Parameters.AddWithValue("@id_usuario", id_usuario);

                    using (SqlDataReader rider = cmd.ExecuteReader())
                    {
                        while (rider.Read())
                        {
                            DireccionUsuario direcionUsuario = new DireccionUsuario
                            {
                                Direccion_Usuario_id = Convert.ToInt32(rider["id"]),
                                Tipo_Direccion = rider["Tipo_Direccion"].ToString(),
                                Preferida = Convert.ToBoolean(rider["Preferida"]),
                                Calle = rider["Calle"].ToString(),
                                Nombre_ciudad = rider["Nombre_ciudad"].ToString(),
                                Nombre_pais = rider["Nombre_pais"].ToString(),
                                Codigo_postal = rider["Codigo_postal"].ToString(),
                            };
                            listadirecion.Add(direcionUsuario);
                        }
                    }
                }
            }
            return listadirecion;
        }

        // ==========================================================
        // MÉTODO EXISTENTE: marca como "Preferida" la dirección de
        // casa/trabajo cuando el usuario elige "Delivery"
        // ==========================================================
        public void ActualizarPreferenciaEntrega(int id_usuario, bool prefiereDomicilio)
        {
            using (SqlConnection conexion = Obtener_Conexion())
            {
                conexion.Open();

                // Primero quitamos "Preferida" de TODAS las direcciones del usuario
                string limpiar = "UPDATE Direccion_Usuario SET Preferida = 0 WHERE Usuario_id = @id_usuario;";
                using (SqlCommand cmdLimpiar = new SqlCommand(limpiar, conexion))
                {
                    cmdLimpiar.Parameters.AddWithValue("@id_usuario", id_usuario);
                    cmdLimpiar.ExecuteNonQuery();
                }

                // Si el usuario prefiere domicilio, marcamos una (casa o trabajo) como preferida
                if (prefiereDomicilio)
                {
                    string marcar = @"
                        UPDATE TOP (1) Direccion_Usuario
                        SET Preferida = 1
                        FROM Direccion_Usuario
                        INNER JOIN Direccion ON Direccion_Usuario.Direccion_id = Direccion.Direccion_id
                        WHERE Direccion_Usuario.Usuario_id = @id_usuario
                        AND (Direccion.Tipo_Direccion = 'casa' OR Direccion.Tipo_Direccion = 'trabajo');";

                    using (SqlCommand cmdMarcar = new SqlCommand(marcar, conexion))
                    {
                        cmdMarcar.Parameters.AddWithValue("@id_usuario", id_usuario);
                        cmdMarcar.ExecuteNonQuery();
                    }
                }
            }
        }

        // ==========================================================
        // MÉTODO NUEVO (privado, uso interno):
        // La tabla "Direccion" funciona como catálogo de tipos
        // (una fila por cada tipo: "casa", "trabajo", "otro").
        // Esta función busca si ya existe el tipo pedido; si existe,
        // devuelve su Direccion_id. Si NO existe, lo crea y devuelve
        // el id recién creado.
        // ==========================================================
        private int ObtenerOCrearDireccionId(SqlConnection conexion, string tipoDireccion)
        {
            // 1. Buscamos si el tipo ya existe en la tabla Direccion
            string consultaSelect = "SELECT Direccion_id FROM Direccion WHERE Tipo_Direccion = @tipo";
            using (SqlCommand cmdSelect = new SqlCommand(consultaSelect, conexion))
            {
                cmdSelect.Parameters.AddWithValue("@tipo", tipoDireccion);
                object resultado = cmdSelect.ExecuteScalar();

                // Si SÍ existe, devolvemos su id directamente
                if (resultado != null)
                    return Convert.ToInt32(resultado);
            }

            // 2. Si NO existe, lo insertamos y devolvemos el id que SQL le asignó
            string consultaInsert = "INSERT INTO Direccion (Tipo_Direccion) OUTPUT INSERTED.Direccion_id VALUES (@tipo)";
            using (SqlCommand cmdInsert = new SqlCommand(consultaInsert, conexion))
            {
                cmdInsert.Parameters.AddWithValue("@tipo", tipoDireccion);
                return (int)cmdInsert.ExecuteScalar();
            }
        }

        // ==========================================================
        // MÉTODO NUEVO (público): guarda o actualiza una dirección
        // - Si "direccionUsuarioId" es 0        -> es una dirección NUEVA -> INSERT
        // - Si "direccionUsuarioId" es mayor a 0 -> ya existe            -> UPDATE
        // ==========================================================
        public void GuardarDireccion(int direccionUsuarioId, int usuarioId, string tipoDireccion, string calle, string ciudad, string codigoPostal, string pais)
        {
            using (SqlConnection conexion = Obtener_Conexion())
            {
                conexion.Open();

                // Obtenemos (o creamos) el id del tipo de dirección: casa / trabajo / otro
                int direccionId = ObtenerOCrearDireccionId(conexion, tipoDireccion);

                if (direccionUsuarioId > 0)
                {
                    // YA EXISTE esta dirección en la BD -> actualizamos sus datos
                    string consultaUpdate = @"UPDATE Direccion_Usuario
                        SET Calle = @calle, Nombre_ciudad = @ciudad, Codigo_postal = @cp, Nombre_pais = @pais, Direccion_id = @direccionId
                        WHERE Direccion_usuario_id = @id";

                    using (SqlCommand cmd = new SqlCommand(consultaUpdate, conexion))
                    {
                        cmd.Parameters.AddWithValue("@calle", calle);
                        cmd.Parameters.AddWithValue("@ciudad", ciudad);
                        cmd.Parameters.AddWithValue("@cp", codigoPostal);
                        cmd.Parameters.AddWithValue("@pais", pais);
                        cmd.Parameters.AddWithValue("@direccionId", direccionId);
                        cmd.Parameters.AddWithValue("@id", direccionUsuarioId);
                        cmd.ExecuteNonQuery();
                    }
                }
                else
                {
                    // NO EXISTE todavía -> insertamos una fila nueva
                    string consultaInsert = @"INSERT INTO Direccion_Usuario (Direccion_id, Usuario_id, Preferida, Calle, Nombre_pais, Nombre_ciudad, Codigo_postal)
                        VALUES (@direccionId, @usuarioId, 0, @calle, @pais, @ciudad, @cp)";

                    using (SqlCommand cmd = new SqlCommand(consultaInsert, conexion))
                    {
                        cmd.Parameters.AddWithValue("@direccionId", direccionId);
                        cmd.Parameters.AddWithValue("@usuarioId", usuarioId);
                        cmd.Parameters.AddWithValue("@calle", calle);
                        cmd.Parameters.AddWithValue("@pais", pais);
                        cmd.Parameters.AddWithValue("@ciudad", ciudad);
                        cmd.Parameters.AddWithValue("@cp", codigoPostal);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}