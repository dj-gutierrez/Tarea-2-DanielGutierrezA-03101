using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Tarea_2_DanielGutierrezA.Models
{
    public class TareaReview
    {
        public string UserId { get; set; }
        public string UserNombre { get; set; }
        public int Puntaje { get; set; }
        public string Comentario { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}