using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Tarea_2_DanielGutierrezA.Models.ViewModel
{
    public class TareaViewModel 
    {
        //public int TareaId { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public string RepositorioURL { get; set; }
        public List<string> Lenguaje { get; set; }
        public int TipoTareaId { get; set; } 
    }
}