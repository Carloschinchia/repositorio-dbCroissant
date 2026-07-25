using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Biblioteca_clase.Direcciones
{
    internal class DireccionDAO : Conexion
    {
        // metodo para traerte las direcciones de la base de datos
        public List<Direccion> ObtenerDireccionesPorUsuario(int usuarioId)
        {
            List<Direccion> listaDirecciones = new List<Direccion>();
            using (SqlConnection conexion = Obtener_Conexion())
            {
                conexion.Open();
                string consulta = @"
                   SELECT 
                        du.Direccion_usuario_id,
                        du.Tipo_entrega,
                        du.Preferida,
                        d.Direccion,
                        d.Codigo_postal,
                        c.Nombre_ciudad,
                        p.Nombre_pais
                    FROM [Direccion_Usuario] du
                    INNER JOIN Direccion d ON du.Direccion_id = d.Direccion_id
                    INNER JOIN Ciudad c ON d.Ciudad_id = c.Ciudad_id
                    INNER JOIN Pais p ON c.Pais_id = p.Pais_id
                    WHERE du.Usuario_id = @UsuarioId";
                using (SqlCommand cmd = new SqlCommand(consulta, conexion))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@UsuarioId", usuarioId);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Direccion reg = new Direccion
                            {
                                DireccionUsuarioID = Convert.ToInt32(reader["Direccion_usuario_id"]),
                                TipoEntrega = reader["Tipo_entrega"].ToString() ?? "Otro",
                                Preferida = Convert.ToBoolean(reader["Preferida"]),

                                DireccionTexto = reader["Direccion"].ToString() ?? "",
                                CodigoPostal = reader["Codigo_postal"].ToString() ?? "",
                                NombreCiudad = reader["Nombre_ciudad"].ToString() ?? "",
                                NombrePais = reader["Nombre_pais"].ToString() ?? ""
                            };

                            listaDirecciones.Add(reg);
                        }
                    }
                }
            }
            return listaDirecciones;
        }
    }
}
