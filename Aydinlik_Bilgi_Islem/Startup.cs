using Microsoft.Owin;
using Owin;

[assembly: OwinStartup(typeof(Aydinlik_Bilgi_Islem.Startup))]

namespace Aydinlik_Bilgi_Islem
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            // Any connection or hub wire up and configuration should go here
            app.MapSignalR();
        }
    }
}
