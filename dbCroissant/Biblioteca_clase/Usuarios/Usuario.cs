using System;
using System.Collections.Generic;
using System.Text;
using Biblioteca_clase.Direcciones; // <-- Aquí llamamos al espacio de nombres de Direccion

namespace Biblioteca_clase.Usuarios
{

    public class Usuario
    {
        public int UsuarioID { get; set; }
        public string? Correo { get; set; }
        public string? Contrasena { get; set; }
        public string? Nombre { get; set; }
        public string? Apellido { get; set; }
        public string? Numero { get; set; }
        public string? Imagen_perfil { get; set; }
        public bool Suscripcion { get; set; }



        // Lista de direcciones vinculada al usuario
        public List<Direccion> Direcciones { get; set; } = new List<Direccion>();
        //lista de pedidos
        public List<Biblioteca_clase.Pedidos.Pedido> Pedidos { get; set; } = new List<Biblioteca_clase.Pedidos.Pedido>();
    }
}