using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(DejaVu.Startup))]
namespace DejaVu
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            //ConfigureAuth(app);
        }
    }
}
