using System;
using System.Collections.Generic;
using System.Text;

namespace Biblioteca_clase.Direcciones
{
    public class Direccion
    {
        public int DireccionUsuarioID { get; set; }
        public string TipoEntrega { get; set; }
        public bool Preferida { get; set; }

        public string DireccionTexto { get; set; } 
        public string CodigoPostal { get; set; }  
        public string NombreCiudad { get; set; }   
        public string NombrePais { get; set; }


        public string DireccionCompleta => $"{DireccionTexto}, {NombreCiudad}, {CodigoPostal}, {NombrePais}";
    }
}
