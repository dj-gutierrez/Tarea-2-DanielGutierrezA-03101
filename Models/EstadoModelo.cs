using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Tarea_2_DanielGutierrezA.Models
{    

    /// <summary>
    /// Item del historial de búsquedas
    /// </summary>
    public class HistorialBusqueda
    {
        public string Busqueda { get; set; }
        public DateTime Fecha_busqueda { get; set; }
    }

    /// <summary>
    /// Tarea vista recientemente
    /// </summary>
    public class TareaReciente
    {
        public string TareaId { get; set; }
        public string Titulo { get; set; }
        public string TipoTarea { get; set; }
        public DateTime Fecha_Vista { get; set; }
    }
    public class Usuario
    {
        public string userId { get; set; }
        public string userName { get; set; } 
    }
}