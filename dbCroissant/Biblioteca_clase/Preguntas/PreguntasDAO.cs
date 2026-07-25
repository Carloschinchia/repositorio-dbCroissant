using Biblioteca_clase.Usuarios;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Biblioteca_clase.Preguntas
{
    public class PreguntasDAO : Conexion
    {
        public List<Pregunta> odtener_datos()
        {
            List<Pregunta> lista_preguntas = new List<Pregunta>();
            using (SqlConnection conexion = Obtener_Conexion())
            {
                conexion.Open();
                string consulta = "SELECT PreguntaID, Pregunta FROM Preguntas";
                using (SqlCommand comd = new SqlCommand(consulta, conexion))
                {
                    comd.CommandType = CommandType.Text;
                    using (SqlDataReader reader = comd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Pregunta pregunta = new Pregunta
                            {
                                PreguntaID = Convert.ToInt32(reader["PreguntaID"]),
                                PreguntaText = reader["Pregunta"].ToString()
                            };
                            lista_preguntas.Add(pregunta);
                        }

                    }
                }
                return lista_preguntas;
            }
        }
        // metodo pra insertar preguntas a los usuarios
        public void Insertar_usuario_pregunta(int usuarioId, int preguntaId, string respuesta)
        {
            using (SqlConnection conexion = Obtener_Conexion())
            {
                conexion.Open();
                string consulta = @"INSERT INTO Usuario_Pregunta (Usuario_id, PreguntaID, Respuesta)
                             VALUES (@UsuarioId, @PreguntaId, @Respuesta)";

                using (SqlCommand comd = new SqlCommand(consulta, conexion))
                {
                    comd.CommandType = CommandType.Text;
                    comd.Parameters.AddWithValue("@UsuarioId", usuarioId);
                    comd.Parameters.AddWithValue("@PreguntaId", preguntaId);
                    comd.Parameters.AddWithValue("@Respuesta", respuesta);

                    comd.ExecuteNonQuery(); // aquí SÍ usamos ExecuteNonQuery porque no esperamos datos de vuelta
                }
            }
        }
        // metodo para traer el texto de una pregunta puntual por su ID
        public string ObtenerTextoPorId(int preguntaId)
        {
            string texto = null;
            using (SqlConnection conexion = Obtener_Conexion())
            {
                conexion.Open();
                string consulta = "SELECT Pregunta FROM Preguntas WHERE PreguntaID = @id";

                using (SqlCommand cmd = new SqlCommand(consulta, conexion))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@id", preguntaId);

                    object valor = cmd.ExecuteScalar();
                    if (valor != null)
                        texto = valor.ToString();
                }
            }
            return texto;
        }
    }
}
