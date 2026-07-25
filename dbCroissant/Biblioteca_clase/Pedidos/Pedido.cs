using System;
using System.Collections.Generic;
using System.Text;

namespace Biblioteca_clase.Pedidos
{
    public class Pedido
    {
        public int PedidoID { get; set; }
        public DateTime FechaPedido { get; set; }
        public decimal ImporteTotal { get; set; }
        public string Estado { get; set; }

        public string ResumenPedido
        {
            get
            {
                return $"ID: {PedidoID}, Date: {FechaPedido:dd/MM/yyyy}, Amount: {ImporteTotal:N2}, {Estado}";
            }
        }
    }
}
