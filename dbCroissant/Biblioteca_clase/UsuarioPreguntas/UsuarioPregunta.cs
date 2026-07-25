using System;
using System.Collections.Generic;
using System.Text;

namespace Biblioteca_clase.UsuarioPreguntas
{
    public class UsuarioPregunta
    {
        public int UsuarioPreguntaID { get; set; }
        public int UsuarioID { get; set; }
        public int PreguntaID { get; set; }
        public string Respuesta { get; set; }
    }
}
