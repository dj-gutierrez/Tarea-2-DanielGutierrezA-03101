using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Tarea_2_DanielGutierrezA.Models
{
    public class Tarea
    {
        public int TareaId { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public string RepositorioURL { get; set; }
        public List<string> Lenguaje { get; set; }
        public int TipoTareaId { get; set; }
        public string AutorId { get; set; }
        public string AutorNombre { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaActualizacion { get; set; }
        public List<TareaReview> TareaReviews { get; set; } 
    }
}