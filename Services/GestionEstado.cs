using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Tarea_2_DanielGutierrezA.Models;

namespace Tarea_2_DanielGutierrezA.Services
{
    /// <summary>
    /// Servicio de gestión de estado independiente del sistema de autenticación
    /// </summary>
    public class GestionEstado
    {
        private readonly HttpContextBase _httpContext; 
        private readonly Usuario _user;

        private const string HISTORIAL_BUSQUEDA = "HstrlBsqd_";
        private const string ULTIMAS_TAREAS     = "UltmTrs_"; 
        /// <summary>
        /// Constructor que recibe el user explícitamente
        /// </summary> 
        public GestionEstado(HttpContextBase httpContext, Usuario usuario)
        {
            _httpContext = httpContext ?? throw new ArgumentNullException(nameof(httpContext));
            _user = usuario ?? throw new ArgumentNullException(nameof(usuario));
        } 
        public GestionEstado(Usuario usuario)
           : this(new HttpContextWrapper(HttpContext.Current), usuario)
        {
        } 
        public bool UsuarioAutenticado()
        {
            return _user.userId != null ? true : false;
        } 
        public Usuario ObtUsuario()
        {
            return _user;
        } 
        #region Historial de Búsquedas

        /// <summary>
        /// Obtiene el historial de búsquedas del usuario
        /// </summary>
        public List<HistorialBusqueda> ObtHistorialBusqueda()
        {
            var sessionKey = HISTORIAL_BUSQUEDA + _user.userId ;
            var historial = _httpContext.Session[sessionKey] as List<HistorialBusqueda>;

            if (historial == null)
            {
                historial = CargarHistorialPorCookies() ?? new List<HistorialBusqueda>();
                _httpContext.Session[sessionKey] = historial;
            }

            return historial.OrderByDescending(h => h.Fecha_busqueda).ToList();
        }

        /// <summary>
        /// Agrega una búsqueda al historial
        /// </summary>
        public void AgregarHistorialBusquedad(string searchTerm, string category = null)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return;

            var sessionKey = HISTORIAL_BUSQUEDA + _user.userId ;
            var historial = ObtHistorialBusqueda();

            // Eliminar duplicados exactos
            historial.RemoveAll(h => 
                h.Busqueda.Equals(searchTerm, StringComparison.OrdinalIgnoreCase) 
            );

            // Agregar al inicio
            historial.Insert(0, new HistorialBusqueda
            {
                Busqueda = searchTerm,
                Fecha_busqueda = DateTime.Now
            });

            // Mantener solo las últimas 20 búsquedas
            if (historial.Count > 20)
            {
                historial = historial.Take(20).ToList();
            }

            _httpContext.Session[sessionKey] = historial;
            GuardarHistorialCookies(historial);
        }
        /// <summary>
        /// Obtiene sugerencias de autocompletado
        /// </summary>
        public List<string> ObtSugerenciaBusqueda(string partialTerm, int maxResults = 5)
        {
            if (string.IsNullOrWhiteSpace(partialTerm))
                return new List<string>();

            var historial = ObtHistorialBusqueda();

            return historial
                .Where(h => h.Busqueda.IndexOf(partialTerm, StringComparison.OrdinalIgnoreCase) >= 0)
                .Select(h => h.Busqueda)
                .Distinct()
                .Take(maxResults)
                .ToList();
        }
        #endregion

        #region Tareas Vistas Recientemente

        /// <summary>
        /// Obtiene las tareas vistas recientemente
        /// </summary>
        public List<TareaReciente> ObtTareaRecientes()
        {
            var sessionKey = ULTIMAS_TAREAS + _user.userId ;
            var vistas = _httpContext.Session[sessionKey] as List<TareaReciente>;

            if (vistas == null)
            {
                vistas = CargarTareaRecienteCookies() ?? new List<TareaReciente>();
                _httpContext.Session[sessionKey] = vistas;
            }

            return vistas.OrderByDescending(v => v.Fecha_Vista).ToList();
        }

        /// <summary>
        /// Registra una tarea como vista
        /// </summary>
        public void RegistrarTareaReciente(string taskId, string taskTitle)
        {
            if (string.IsNullOrEmpty(taskId))
                throw new ArgumentNullException(nameof(taskId));

            var sessionKey = ULTIMAS_TAREAS + _user.userId ;
            var vistas = ObtTareaRecientes();

            // Eliminar vista anterior de la misma tarea
            vistas.RemoveAll(v => v.TareaId == taskId);

            // Agregar al inicio
            vistas.Insert(0, new TareaReciente
            {
                TareaId = taskId,
                Titulo = taskTitle ?? "Sin título",
                Fecha_Vista = DateTime.Now
            });

            // Mantener solo las últimas 10 tareas vistas
            if (vistas.Count > 10)
            {
                vistas = vistas.Take(10).ToList();
            }

            _httpContext.Session[sessionKey] = vistas;
            GuardarTareaRecienteCookies(vistas);
        }

        /// <summary>
        /// Limpia el historial de tareas vistas
        /// </summary>
        public void LimpiarTareaRecientes()
        {
            var sessionKey = ULTIMAS_TAREAS + _user.userId ;
            _httpContext.Session[sessionKey] = new List<TareaReciente>();
            EliminarCookie(ObtNombreCookie("UltmTrs"));
        }

        /// <summary>
        /// Verifica si una tarea fue vista recientemente
        /// </summary>
        public bool VerificarTareaVista(string taskId)
        {
            return ObtTareaRecientes().Any(v => v.TareaId == taskId);
        }

        #endregion
        #region Gestión General

        /// <summary>
        /// Limpia todo el estado del usuario
        /// </summary>
        public void LimpiarEstados()
        {
            // Limpiar Session
            _httpContext.Session[HISTORIAL_BUSQUEDA + _user.userId ] = null;
            _httpContext.Session[ULTIMAS_TAREAS + _user.userId ] = null;

            // Limpiar Cookies
            EliminarCookie(ObtNombreCookie("HstrlBsqd"));
            EliminarCookie(ObtNombreCookie("UltmTrs"));
        }
        #endregion
        #region Métodos Privados - Cookies

        private string ObtNombreCookie(string baseName)
        {
            return $"{baseName}_{_user.userId }";
        }

        private List<HistorialBusqueda> CargarHistorialPorCookies()
        {
            var cookieName = ObtNombreCookie("HstrlBsqd");
            var cookie = _httpContext.Request.Cookies[cookieName];

            if (cookie != null && !string.IsNullOrEmpty(cookie.Value))
            {
                try
                {
                    return JsonConvert.DeserializeObject<List<HistorialBusqueda>>(
                        HttpUtility.UrlDecode(cookie.Value));
                }
                catch { }
            }
            return null;
        }

        private void GuardarHistorialCookies(List<HistorialBusqueda> history)
        {
            var cookieName = ObtNombreCookie("HstrlBsqd");
            var json = JsonConvert.SerializeObject(history.Take(10));
            var cookie = new HttpCookie(cookieName, HttpUtility.UrlEncode(json))
            {
                Expires = DateTime.Now.AddDays(90),
                HttpOnly = true,
                Path = "/"
            };
            _httpContext.Response.Cookies.Set(cookie);
        }

        private List<TareaReciente> CargarTareaRecienteCookies()
        {
            var cookieName = ObtNombreCookie("UltmTrs");
            var cookie = _httpContext.Request.Cookies[cookieName];

            if (cookie != null && !string.IsNullOrEmpty(cookie.Value))
            {
                try
                {
                    return JsonConvert.DeserializeObject<List<TareaReciente>>(
                        HttpUtility.UrlDecode(cookie.Value));
                }
                catch { }
            }
            return null;
        }

        private void GuardarTareaRecienteCookies(List<TareaReciente> viewed)
        {
            var cookieName = ObtNombreCookie("UltmTrs");
            var json = JsonConvert.SerializeObject(viewed);
            var cookie = new HttpCookie(cookieName, HttpUtility.UrlEncode(json))
            {
                Expires = DateTime.Now.AddDays(30),
                HttpOnly = true,
                Path = "/"
            };
            _httpContext.Response.Cookies.Set(cookie);
        }
        private void EliminarCookie(string cookieName)
        {
            var cookie = new HttpCookie(cookieName)
            {
                Expires = DateTime.Now.AddDays(-1),
                Path = "/"
            };
            _httpContext.Response.Cookies.Set(cookie);
        }

        #endregion
    }
}