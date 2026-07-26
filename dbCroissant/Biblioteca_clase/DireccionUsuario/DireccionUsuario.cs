using System;
using System.Collections.Generic;
using System.Text;

namespace Biblioteca_clase.DirecionUsuario
{
    public class DireccionUsuario
    {
        public int Direccion_Usuario_id { get; set; }
        public int Direccion_id { get; set; }
        public int Usuario_id { get; set; }
        public bool Preferida {  get; set; }
        public string? Calle {  get; set; }
        public string? Nombre_pais {  get; set; }
        public string? Nombre_ciudad {  get; set; }
        public string? Codigo_postal { get; set; }
        public string? Tipo_Direccion { get; set; }

    }
}
