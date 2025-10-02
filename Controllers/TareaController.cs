
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;
using Tarea_2_DanielGutierrezA.Models;
using Tarea_2_DanielGutierrezA.Models.ViewModel;

namespace Tarea_2_DanielGutierrezA.Controllers
{
    public class TareaController : Controller
    {
        private string JsonFilePath
        {
            get
            {
                return Server.MapPath("~/App_Data/tareas.json");
            }
        }
        private SelectList _tipoTarea;
        //private readonly string jsonFilePath;
        public TareaController()
        { 
            // Ruta del archivo JSON donde se guardarán las tareas
            //jsonFilePath = HttpContext.Server.MapPath("~/App_Data/tarea.json");
            //ExisteOCrearJsonFile();
        }
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            base.OnActionExecuting(filterContext);
            ExisteOCrearJsonFile();

            List<TipoTarea> tipos = DataTipoTarea.ObtTipoTareas; 
            Session["SessionTipoTarea"] = tipos;
            ViewData["TipoTarea"] = new SelectList(tipos, "TipTareaId", "Nombre");
        }
        // GET: Tarea
        public ActionResult Index()
        {
            List<TipoTarea> tipos = Session["SessionTipoTarea"] as List<TipoTarea>;
            ViewData["TipoTarea"] = new SelectList(tipos, "TipTareaId", "Nombre");
            return View();
        }

        // GET: Tarea/Details/5
        public ActionResult Detalle(int id)
        {
            return View();
        }

        // GET: Tarea/Create
        public ActionResult Crear()
        {
            //List<TipoTarea> tipos = DataTipoTarea.ObtTipoTareas; 
            //ViewData["TipoTarea"] = new SelectList(tipos, "TipTareaId", "Nombre"); ;
            return View();
        }

        // POST: Tarea/Create
        [HttpPost]
        public ActionResult Crear(TareaViewModel modelo)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Json(new { success = false, message = "Datos inválidos" });
                }

                var tarea = cargarTarea();

                var nuevaTarea = new Tarea
                {
                    TareaId = 0,//Guid.NewGuid().ToString(),
                    Titulo = modelo.Titulo,
                    Descripcion = modelo.Descripcion,
                    Lenguaje = modelo.Lenguaje,
                    RepositorioURL = modelo.RepositorioURL,
                    TipoTareaId = modelo.TipoTareaId,
                    AutorId = User.Identity.Name, // ID del usuario autenticado
                    AutorNombre = User.Identity.Name,//GetCurrentUserName(),
                    FechaCreacion = DateTime.Now,
                    TareaReviews = new List<TareaReview>()
                };

                tarea.Add(nuevaTarea);
                guardarTareas(tarea);

                return Json(new { success = true, message = "Tarea registrada exitosamente", taskId = nuevaTarea.TareaId });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al registrar la tarea: " + ex.Message });
            }
        }

        // GET: Tarea/Edit/5
        public ActionResult Editar(int id)
        {

            //List<TipoTarea> tipos = Session["SessionTipoTarea"] as List<TipoTarea>;
            //ViewData["TipoTarea"] = new SelectList(tipos, "TipTareaId", "Nombre");
            return View();
        }

        // POST: Tarea/Edit/5
        [HttpPut]
        public JsonResult Editar(int id, TareaViewModel model)
        {
            try
            {
                var tareas = cargarTarea();
                var tarea = tareas.FirstOrDefault(t => t.TareaId == id);

                if (tarea == null)
                {
                    Response.StatusCode = 404;
                    return Json(new { success = false, message = "Tarea no encontrada" });
                }

                // Verificar que el usuario sea el propietario
                if (tarea.AutorId != User.Identity.Name)
                {
                    Response.StatusCode = 403;
                    return Json(new { success = false, message = "No tienes permisos para editar esta tarea" });
                }

                tarea.Titulo = model.Titulo;
                tarea.Descripcion = model.Descripcion;
                tarea.Lenguaje = model.Lenguaje;
                tarea.RepositorioURL = model.RepositorioURL;
                tarea.TipoTareaId = model.TipoTareaId;
                tarea.FechaActualizacion = DateTime.Now;

                guardarTareas(tareas);

                return Json(new { success = true, message = "Tarea actualizada exitosamente" });
            }
            catch (Exception ex)
            {
                Response.StatusCode = 500;
                return Json(new { success = false, message = "Error al actualizar la tarea: " + ex.Message });
            }
        }

        // DELETE: Eliminar tarea
        [HttpDelete]
        public JsonResult Eliminar(int id)
        {
            try
            {
                var tareas = cargarTarea();
                var tarea = tareas.FirstOrDefault(t => t.TareaId == id);

                if (tarea == null)
                {
                    Response.StatusCode = 404;
                    return Json(new { success = false, message = "Tarea no encontrada" });
                }

                // Verificar que el usuario sea el propietario
                if (tarea.AutorId != User.Identity.Name)
                {
                    Response.StatusCode = 403;
                    return Json(new { success = false, message = "No tienes permisos para eliminar esta tarea" });
                }

                tareas.Remove(tarea);
                guardarTareas(tareas);

                return Json(new { success = true, message = "Tarea eliminada exitosamente" });
            }
            catch (Exception ex)
            {
                Response.StatusCode = 500;
                return Json(new { success = false, message = "Error al eliminar la tarea: " + ex.Message });
            }
        }
       
        
        // GET: Obtener todas las tareas
        [HttpGet]
        [AllowAnonymous]
        public JsonResult ObtTareas()
        {
            try
            {
                var tareas = cargarTarea();
                var currentUserId = User.Identity.IsAuthenticated ? User.Identity.Name : null; 

                var listTarea = tareas.Select(t => new
                {
                    t.TareaId,
                    t.TareaReviews,
                    t.Titulo,
                    t.Descripcion,
                    t.RepositorioURL,
                    t.Lenguaje,
                    t.TipoTareaId,
                    t.AutorNombre,
                    t.FechaCreacion,
                    TipoTareaDes = DataTipoTarea.ObtenerNombrePorId(t.TipoTareaId),
                    AverageRating = t.TareaReviews.Any() ? t.TareaReviews.Average(r => r.Puntaje) : 0,
                    RatingCount = t.TareaReviews.Count,
                    IsCurrentUserOwner = currentUserId != null && t.AutorId == currentUserId
                }).OrderByDescending(t => t.FechaCreacion).ToList();

                return Json(listTarea, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Response.StatusCode = 500;
                return Json(new { success = false, message = "Error al cargar las tareas: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // GET: Obtener tarea por ID
        [HttpGet]
        public JsonResult ObtTarea(int id)
        {
            try
            {
                var tareas = cargarTarea();
                var tarea = tareas.FirstOrDefault(t => t.TareaId == id);
                var tipTarea = DataTipoTarea.ObtenerNombrePorId(tarea.TipoTareaId);

                if (tarea == null)
                {
                    Response.StatusCode = 404;
                    return Json(new { success = false, message = "Tarea no encontrada" }, JsonRequestBehavior.AllowGet);
                }

                var currentUserId = User.Identity.Name;
                var taskDetail = new
                {
                    tarea.TareaId,
                    tarea.Titulo,
                    tarea.Descripcion,
                    tarea.Lenguaje,
                    tarea.RepositorioURL,
                    tarea.AutorNombre,
                    tarea.FechaCreacion,
                    tarea.TipoTareaId,
                    TipoTareaDes = tipTarea,
                    AverageRating = tarea.TareaReviews.Any() ? tarea.TareaReviews.Average(r => r.Puntaje) : 0,
                    RatingCount = tarea.TareaReviews.Count,
                    IsCurrentUserOwner = tarea.AutorId == currentUserId,
                    Comments = tarea.TareaReviews.Select(r => new
                    {
                        r.UserNombre,
                        r.Puntaje,
                        r.Comentario,
                        r.FechaCreacion
                    }).OrderByDescending(r => r.FechaCreacion)
                };

                return Json(taskDetail, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Response.StatusCode = 500;
                return Json(new { success = false, message = "Error: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        // Métodos auxiliares privados
        private void ExisteOCrearJsonFile()
        {
            var directory = Path.GetDirectoryName(JsonFilePath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            if (!System.IO.File.Exists(JsonFilePath))
            {
                System.IO.File.WriteAllText(JsonFilePath, "[]");
            }
        }
        private List<Tarea> cargarTarea()
        {
            try
            {
                var json = System.IO.File.ReadAllText(JsonFilePath);
                return JsonConvert.DeserializeObject<List<Tarea>>(json) ?? new List<Tarea>();
            }
            catch
            {
                return new List<Tarea>();
            }
        }

        private void guardarTareas(List<Tarea> tarea)
        {
            var json = JsonConvert.SerializeObject(tarea, Formatting.Indented);
            System.IO.File.WriteAllText(JsonFilePath, json);
        }

        private string GetCurrentUserName()
        {
            // Aquí deberías obtener el nombre del usuario desde tu sistema de autenticación
            // Por ejemplo, desde una base de datos o claims
            return User.Identity.Name; // Simplificado para el ejemplo
        }
    }
}
