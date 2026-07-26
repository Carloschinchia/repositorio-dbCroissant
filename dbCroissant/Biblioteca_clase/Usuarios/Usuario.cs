using System;
using System.Collections.Generic;
using System.Text;
using Biblioteca_clase.DirecionUsuario;
using Biblioteca_clase.Pedidos;
namespace Biblioteca_clase.Usuarios;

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

    public List<DireccionUsuario> Direciones { get; set; } = new List<DireccionUsuario>();

    public List<Pedido> Pedidos { get; set; } = new List<Pedido>();
}