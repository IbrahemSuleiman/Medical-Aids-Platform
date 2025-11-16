using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(Medical_Services.Startup))]
namespace Medical_Services
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
