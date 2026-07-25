using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace Biblioteca_clase.Pedidos
{
    public class PedidoDAO : Conexion
    {
        public List<Pedido> ObtenerPedidosPorUsuario(int usuarioId)
        {
            List<Pedido> lista_pedidos = new List<Pedido>();
            using(SqlConnection conexion = Obtener_Conexion())
            {
                conexion.Open();
                string consulta = @"SELECT Pedido_id, Fecha_pedido, Importe_total, Estado 
                                    FROM Pedido 
                                    WHERE Usuario_id = @usuarioId 
                                    ORDER BY Fecha_pedido DESC";
                try
                {
                    using (SqlCommand cmd = new SqlCommand(consulta, conexion))
                    {
                        cmd.Parameters.AddWithValue("@usuarioId", usuarioId);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Pedido ped = new Pedido
                                {
                                    PedidoID = Convert.ToInt32(reader["Pedido_id"]),
                                    FechaPedido = Convert.ToDateTime(reader["Fecha_pedido"]),
                                    ImporteTotal = Convert.ToDecimal(reader["Importe_total"]),
                                    Estado = reader["Estado"].ToString() ?? "Pending"
                                };
                                lista_pedidos.Add(ped);
                            }
                        }
                    }
                }
                catch (Exception ex) { 
                MessageBox.Show(ex.Message);
                }
            }
            return lista_pedidos;
        }
    }
}
