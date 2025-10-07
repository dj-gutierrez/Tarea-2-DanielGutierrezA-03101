using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using Tarea_2_DanielGutierrezA.Models;

namespace Tarea_2_DanielGutierrezA.Repository
{
    public class TareaDB
    {
        private readonly string _jsonFilePath;

        public TareaDB()
        {
            _jsonFilePath = HttpContext.Current.Server.MapPath("~/App_Data/tareas.json");
            ExisteOCrearJsonFile();
        }
        /// <summary>
        /// Verifica si el archivo JSON existe; si no, lo crea vacío.
        /// </summary>
        private void ExisteOCrearJsonFile()
        {
            var directory = Path.GetDirectoryName(_jsonFilePath);
            if (!Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            if (!File.Exists(_jsonFilePath))
                File.WriteAllText(_jsonFilePath, "[]");
        }
        /// <summary>
        /// Carga todas las tareas desde el archivo JSON.
        /// </summary>
        public List<Tarea> ObtlistTareas()
        {
            try
            {
                var json = File.ReadAllText(_jsonFilePath);
                return JsonConvert.DeserializeObject<List<Tarea>>(json) ?? new List<Tarea>();
            }
            catch
            {
                return new List<Tarea>();
            }
        }

        /// <summary>
        /// Guarda la lista completa de tareas en el archivo JSON.
        /// </summary>
        public void GuardarListTareas(List<Tarea> ptareas)
        {
            var json = JsonConvert.SerializeObject(ptareas, Formatting.Indented);
            File.WriteAllText(_jsonFilePath, json);
        }

        /// <summary>
        /// Agrega una nueva tarea.
        /// </summary>
        public void Agregar(Tarea pnuevaTarea)
        {
            var tareas = ObtlistTareas();
            tareas.Add(pnuevaTarea);
            GuardarListTareas(tareas);
        }

        /// <summary>
        /// Elimina una tarea por ID.
        /// </summary>
        public bool Eliminar(int pid)
        {
            var tareas = ObtlistTareas();
            var tarea  = tareas.FirstOrDefault(t => t.TareaId == pid);
            if (tarea == null)
                return false;

            tareas.Remove(tarea);
            GuardarListTareas(tareas);
            return true;
        }

        /// <summary>
        /// Actualiza una tarea existente.
        /// </summary>
        public bool Actualizar(Tarea ptareaActualizada)
        {
            var tareas = ObtlistTareas();
            var tarea = tareas.FirstOrDefault(t => t.TareaId == ptareaActualizada.TareaId);
            if (tarea == null)
                return false;

            // Copiamos los nuevos valores
            tarea.Titulo         = ptareaActualizada.Titulo;
            tarea.Descripcion    = ptareaActualizada.Descripcion;
            tarea.Lenguaje       = ptareaActualizada.Lenguaje;
            tarea.RepositorioURL = ptareaActualizada.RepositorioURL;
            tarea.TipoTareaId    = ptareaActualizada.TipoTareaId;
            tarea.TareaReviews = ptareaActualizada.TareaReviews;
            tarea.FechaActualizacion = DateTime.Now;
            GuardarListTareas(tareas);
            return true;
        }

        /// <summary>
        /// Obtiene una tarea específica por su ID.
        /// </summary>
        public Tarea ObtTareaId(int id)
        {
            return ObtlistTareas().FirstOrDefault(t => t.TareaId == id);
        }
    }
}