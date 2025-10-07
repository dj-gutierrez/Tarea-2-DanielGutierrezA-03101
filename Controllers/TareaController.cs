
using IdGen;
using Microsoft.AspNet.Identity;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;
using System.Web.UI;
using Tarea_2_DanielGutierrezA.Models;
using Tarea_2_DanielGutierrezA.Models.ViewModel;
using Tarea_2_DanielGutierrezA.Repository;
using Tarea_2_DanielGutierrezA.Services;

namespace Tarea_2_DanielGutierrezA.Controllers
{
    public class TareaController : Controller
    { 
        //Instancia para obtener las tareas del JSON
        private readonly TareaDB _tareadb = new TareaDB();
        //Instancia para manejar la gestion de estado
        private GestionEstado _gestionEstado; 
        // Instancia del generador de IDs
        private static readonly IdGenerator Secuencias = new IdGenerator(0); 
        //Contructor
        public TareaController()
        {
        }
        // <summary>
        /// Obtiene el StateManager para el usuario actual
        /// ÚNICO punto donde se usa Identity - solo para obtener UserId
        /// </summary> 
        private GestionEstado EstadoSesion
        {
            get
            {
                if (_gestionEstado == null)
                {
                    var user = new Usuario
                    {
                        userId   = User?.Identity?.GetUserId(),
                        userName = User?.Identity?.Name
                    };
                    _gestionEstado = new GestionEstado(user);
                }

                return _gestionEstado;
            }
        }
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            base.OnActionExecuting(filterContext); 

            List<TipoTarea> tipos = DataTipoTarea.ObtenerTipos(); 
            Session["SessionTipoTarea"] = tipos; 
        } 
        // GET: Tarea
        public ActionResult Index(string buscar, int? tipoTarea, string autor, string orden)
        {
            var usr_autenticado = EstadoSesion.UsuarioAutenticado();
            // Solo usuarios autenticados tienen gestión de estado 
            if (usr_autenticado)//User.Identity.IsAuthenticated
            {
                var estado = EstadoSesion;

                // Guardar búsqueda en historial si existe
                if (!string.IsNullOrEmpty(buscar))
                {
                    estado.AgregarHistorialBusquedad(buscar);
                }

                // Pasar historial reciente a la vista
                ViewBag.RecentSearches = estado.ObtHistorialBusqueda().Take(10);
                ViewBag.UserId         = EstadoSesion.ObtUsuario().userId; 
            }

            ViewBag.Buscar    = buscar;
            ViewBag.TipoTarea = tipoTarea;
            ViewBag.Autor     = autor;
            ViewBag.Orden     = orden;
            ViewBag.IsAuthenticated = usr_autenticado;// User.Identity.IsAuthenticated;
            List<TipoTarea> tipos = Session["SessionTipoTarea"] as List<TipoTarea>;
            //ViewData["listaTipoTareas"] = new SelectList(tipos, "TipTareaId", "Nombre");
            ViewBag.listaTipoTareas = new SelectList(tipos, "TipTareaId", "Nombre");
            return View();
        }

        // GET: Tarea/Details/5
        public ActionResult Detalle(int id)
        {

            ViewBag.IsAuthenticated =  EstadoSesion.UsuarioAutenticado();  
            return View();
        }

        [Authorize]
        // GET: Tarea/Create
        public ActionResult Crear()
        { 
            List<TipoTarea> tipos = Session["SessionTipoTarea"] as List<TipoTarea>;
            ViewData["listaTipoTareas"] = new SelectList(tipos, "TipTareaId", "Nombre");
            return View();
        }

        [Authorize]
        // POST: Tarea/Create
        [HttpPost]
        public ActionResult Crear(TareaViewModel modelo)
        {
            try
            {
                //Validacion campos
                if (!ModelState.IsValid)
                {
                    return Json(new { success = false, message = "Datos inválidos" });
                } 
                //Obtener dato del usuario 
                var user = EstadoSesion.ObtUsuario();

                //Registrar tarea
                var nuevaTarea = new Tarea
                {
                    TareaId        = (int)Secuencias.CreateId(),
                    Titulo         = modelo.Titulo,
                    Descripcion    = modelo.Descripcion,
                    Lenguaje       = modelo.Lenguaje,
                    RepositorioURL = modelo.RepositorioURL,
                    TipoTareaId    = modelo.TipoTareaId,
                    AutorId        = user.userId,
                    AutorNombre    = user.userName,
                    FechaCreacion  = DateTime.Now,
                    TareaReviews   = new List<TareaReview>()
                }; 
                _tareadb.Agregar(nuevaTarea);

                return Json(new { success = true, message = "Tarea registrada exitosamente", taskId = nuevaTarea.TareaId });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al registrar la tarea: " + ex.Message });
            }
        }
        [Authorize]
        // GET: Tarea/Edit/5
        public ActionResult Editar(int id)
        { 
            List<TipoTarea> tipos = Session["SessionTipoTarea"] as List<TipoTarea>;
            ViewData["listaTipoTareas"] = new SelectList(tipos, "TipTareaId", "Nombre");
            return View();
        }
        [Authorize]
        // POST: Tarea/Edit/5
        [HttpPost]
        public JsonResult Editar(int id, TareaViewModel model)
        {
            try
            {
                //Validar Autenticacion del cliente
                var usr_autenticado = EstadoSesion.UsuarioAutenticado(); 
                if (!EstadoSesion.UsuarioAutenticado())
                {
                    Response.StatusCode = 403;
                    return Json(new { success = false, message = "Usuario no autenticado" });
                }
                var user = EstadoSesion.ObtUsuario();

                //Validacion de la tarea a Editar
                var tarea = _tareadb.ObtTareaId(id);

                if (tarea == null)
                {
                    Response.StatusCode = 404;
                    return Json(new { success = false, message = "Tarea no encontrada" });
                }

                // Verificar que el usuario sea el propietario
                if (tarea.AutorId != EstadoSesion.ObtUsuario().userId)
                {
                    Response.StatusCode = 403;
                    return Json(new { success = false, message = "No tienes permisos para editar esta tarea" });
                }
                //Regitrar la tarea
                tarea.Titulo = model.Titulo;
                tarea.Descripcion = model.Descripcion;
                tarea.Lenguaje = model.Lenguaje;
                tarea.RepositorioURL = model.RepositorioURL;
                tarea.TipoTareaId = model.TipoTareaId;
                tarea.FechaActualizacion = DateTime.Now;
                _tareadb.Actualizar(tarea); 
                return Json(new { success = true, message = "Tarea actualizada exitosamente" });
            }
            catch (Exception ex)
            {
                Response.StatusCode = 500;
                return Json(new { success = false, message = "Error al actualizar la tarea: " + ex.Message });
            }
        }
        [Authorize]
        // DELETE: Eliminar tarea
        [HttpPost]
        public JsonResult Eliminar(int id)
        {
            try
            { 
                //Obtener tarea
                var tarea = _tareadb.ObtTareaId(id);  
                if (tarea == null)
                {
                    Response.StatusCode = 404;
                    return Json(new { success = false, message = "Tarea no encontrada" });
                } 
                // Verificar que el usuario sea el propietario
                if (tarea.AutorId != EstadoSesion.ObtUsuario().userId)
                {
                    Response.StatusCode = 403;
                    return Json(new { success = false, message = "No tienes permisos para eliminar esta tarea" });
                }
                _tareadb.Eliminar(id); 
                return Json(new { success = true, message = "Tarea eliminada exitosamente" });
            }
            catch (Exception ex)
            {
                Response.StatusCode = 500;
                return Json(new { success = false, message = "Error al eliminar la tarea: " + ex.Message });
            }
        }

        // POST: Calificar tarea
        [HttpPost]
        public JsonResult ReviewTarea(int ptareaId, int pcalificacion, string pcomentario)
        {
            try
            {
                //Verificar que el puntaje este entre 1 y 5
                if (pcalificacion < 1 || pcalificacion > 5)
                {
                    return Json(new { success = false, message = "La calificación debe estar entre 1 y 5" });
                }
                //Obtener tarea
                var tarea = _tareadb.ObtTareaId(ptareaId); 
                if (tarea == null)
                {
                    Response.StatusCode = 404;
                    return Json(new { success = false, message = "Tarea no encontrada" });
                }
                //Obtener id del usuario(Por medio de gestion de estado)
                var user = EstadoSesion.ObtUsuario();

                // Verificar que el usuario no esté calificando su propia tarea
                if (tarea.AutorId == user.userId)
                {
                    return Json(new { success = false, message = "No puedes calificar tu propia tarea" });
                } 
                // Verificar si el usuario ya calificó esta tarea
                var existeReview = tarea.TareaReviews.FirstOrDefault(r => r.UserId == user.userId);
                if (existeReview != null)
                {
                    // Actualizar calificación existente
                    existeReview.Puntaje = pcalificacion;
                    existeReview.Comentario = pcomentario;
                    existeReview.FechaCreacion = DateTime.Now;
                }
                else
                {
                    // Crear nueva calificación
                    tarea.TareaReviews.Add(new TareaReview
                    {
                        UserId        = user.userId,
                        UserNombre    = user.userName,
                        Puntaje       = pcalificacion,
                        Comentario    = pcomentario,
                        FechaCreacion = DateTime.Now
                    });
                }
                _tareadb.Actualizar(tarea);
                var averageRating = tarea.TareaReviews.Average(r => r.Puntaje);
                return Json(new { success = true, message = "Calificación registrada exitosamente", averageRating });
            }
            catch (Exception ex)
            {
                Response.StatusCode = 500;
                return Json(new { success = false, message = "Error al calificar la tarea: " + ex.Message });
            }
        }

        // GET: Obtener todas las tareas
        [HttpGet]
        [AllowAnonymous]
        public JsonResult ObtTareas()
        {
            try
            {
                var tareas = _tareadb.ObtlistTareas();// cargarTarea();
                var currentUserId = EstadoSesion.UsuarioAutenticado() ? EstadoSesion.ObtUsuario().userId : null; //User.Identity.IsAuthenticated ? User.Identity.Name : null; 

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
                //var tareas = cargarTarea();
                var tarea = _tareadb.ObtTareaId(id);//tareas.FirstOrDefault(t => t.TareaId == pid);
                var tipTarea = DataTipoTarea.ObtenerNombrePorId(tarea.TipoTareaId);

                if (tarea == null)
                {
                    Response.StatusCode = 404;
                    return Json(new { success = false, message = "Tarea no encontrada" }, JsonRequestBehavior.AllowGet);
                }

                var currentUserId = EstadoSesion.ObtUsuario().userId; //User.Identity.Name;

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
                // Registrar vista solo si el usuario está autenticado
                if (tarea != null && EstadoSesion.UsuarioAutenticado())
                {
                    try
                    {
                        var estado = EstadoSesion;
                        estado.RegistrarTareaReciente(id.ToString(), tarea.Titulo);
                    }
                    catch
                    {
                        // No fallar si falla el registro de vista
                    }
                }
                return Json(taskDetail, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Response.StatusCode = 500;
                return Json(new { success = false, message = "Error: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        // GET: Obtener tareas vistas recientemente
        [HttpGet]
        public JsonResult ObtTareaReciente()
        {
            try
            {
                var estado = EstadoSesion;
                var vista = estado.ObtTareaRecientes();
                return Json(vista, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Response.StatusCode = 500;
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // POST: Limpiar tareas vistas
        [HttpPost]
        public JsonResult LimpiarTareaRecientes()
        {
            try
            {
                var estado = EstadoSesion;
                estado.LimpiarTareaRecientes();
                return Json(new { success = true, message = "Historial de tareas vistas limpiado" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        // GET: Obtener sugerencias de autocompletado
        [HttpGet]
        public JsonResult ObtSugerencia(string term)
        {
            try
            {
                var estado = EstadoSesion;
                var sugerencia = estado.ObtSugerenciaBusqueda(term);
                return Json(sugerencia, JsonRequestBehavior.AllowGet);
            }
            catch
            {
                return Json(new List<string>(), JsonRequestBehavior.AllowGet);
            }
        }
    }
}
