using System.Web;
using System.Web.Mvc;

namespace Tarea_2_DanielGutierrezA
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
