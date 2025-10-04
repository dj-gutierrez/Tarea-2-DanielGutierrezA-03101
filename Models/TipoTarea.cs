using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Tarea_2_DanielGutierrezA.Models
{
    public class TipoTarea
    {
        public int TipTareaId { get; set; }
        public string Nombre { get; set; }
        public TipoTarea() { 

        }
    }

    public class DataTipoTarea
    {
        // Almacenamiento temporal en memoria (por aplicación)
        private const string APP_KEY = "TipoTareas";

        /// <summary>
        /// Devuelve la lista de tipos de tarea.
        /// Si no existe en memoria, la inicializa.
        /// </summary>
        public static List<TipoTarea> ObtenerTipos()
        {
            if (HttpContext.Current.Application[APP_KEY] == null)
            {
                var tipos = ObtenerTiposIniciales();
                HttpContext.Current.Application[APP_KEY] = tipos;
            }

            return (List<TipoTarea>)HttpContext.Current.Application[APP_KEY];
        }

        /// <summary>
        /// Obtiene el nombre de un tipo de tarea a partir de su ID.
        /// </summary>
        public static string ObtenerNombrePorId(int id)
        {
            var tipos = ObtenerTipos();
            var tipo = tipos.FirstOrDefault(t => t.TipTareaId == id);
            return tipo != null ? tipo.Nombre : "No encontrado";
        }

        /// <summary>
        /// Inicializa la lista de tipos de tarea por defecto.
        /// </summary>
        private static List<TipoTarea> ObtenerTiposIniciales()
        {
            return new List<TipoTarea>
            {
                new TipoTarea { TipTareaId = 1, Nombre = "Consola" },
                new TipoTarea { TipTareaId = 2, Nombre = "Web" },
                new TipoTarea { TipTareaId = 3, Nombre = "API" },
                new TipoTarea { TipTareaId = 4, Nombre = "Móvil / App nativa" },
            };
        }
    }
}