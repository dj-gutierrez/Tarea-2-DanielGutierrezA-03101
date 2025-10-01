using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(Tarea_2_DanielGutierrezA.Startup))]
namespace Tarea_2_DanielGutierrezA
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
