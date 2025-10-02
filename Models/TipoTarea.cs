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
        private static List<TipoTarea> _tipos = new List<TipoTarea>();
        static DataTipoTarea()
        {
            InicializarTipoTarea();
        } 

        public static List<TipoTarea> ObtTipoTareas
        {
            get
            {
                if (HttpContext.Current.Application["TipoTareas"] == null)
                {
                    _tipos = ObtTipoTareaInicial();
                    HttpContext.Current.Application["TipoTareas"] = _tipos;
                }
                return (List<TipoTarea>)HttpContext.Current.Application["TipoTareas"];
            }
        }
        public static string ObtenerNombrePorId(int id)
        {
            var tipo = ObtTipoTareas.FirstOrDefault(t => t.TipTareaId == id);
            return tipo != null ? tipo.Nombre : "No encontrado";
        }
        private static void InicializarTipoTarea()
        {
            if (HttpContext.Current.Application["Products"] == null)
            {
                HttpContext.Current.Application["Products"] = ObtTipoTareaInicial();
            }
        }
        private static List<TipoTarea> ObtTipoTareaInicial()
        {
            return new List<TipoTarea>
            {
                new TipoTarea { TipTareaId = 1, Nombre = "Consola" },
                new TipoTarea { TipTareaId = 2, Nombre = "Web"},
                new TipoTarea { TipTareaId = 3, Nombre = "API" },
                new TipoTarea { TipTareaId = 4, Nombre = "Móvil / App nativa" },
            };
        } 
    }
}