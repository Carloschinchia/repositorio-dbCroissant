using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Biblioteca_clase.UsuarioPreguntas
{
    public class UsuarioPreguntaDAO : Conexion
    {
        // netodo para sacar las preguntas atraves del correo
        public  UsuarioPregunta ObtenerUsuarioPreguntaPorCorreo(string correo)
        {
            UsuarioPregunta resultado = null;
            using (SqlConnection conexion = Obtener_Conexion())
            {
                conexion.Open();
                string consulta = @"
                            SELECT up.Usuario_Pregunta_id, up.Usuario_id, up.PreguntaID, up.Respuesta
                            FROM Usuario u
                            INNER JOIN Usuario_Pregunta up ON u.Usuario_id = up.Usuario_id
                            WHERE u.Correo = @correo";
                using (SqlCommand cmd = new SqlCommand(consulta, conexion))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@correo", correo);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            resultado = new UsuarioPregunta
                            {
                                UsuarioPreguntaID = Convert.ToInt32(reader["Usuario_Pregunta_id"]),
                                UsuarioID = Convert.ToInt32(reader["Usuario_id"]),
                                PreguntaID = Convert.ToInt32(reader["PreguntaID"]),
                                Respuesta = reader["Respuesta"].ToString()
                            };
                        }
                    }
                }
                return resultado;
            }
        }
        // 2. Verificar la respuesta ingresada contra la guardada
        public bool VerificarRespuesta(UsuarioPregunta datos, string respuestaIngresada)
        {
            if (datos == null || string.IsNullOrEmpty(datos.Respuesta))
                return false;

            return string.Equals(datos.Respuesta.Trim(), respuestaIngresada.Trim(),
                                  StringComparison.OrdinalIgnoreCase);
        }
    }
}
