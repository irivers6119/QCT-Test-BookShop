using Microsoft.AspNetCore.Owin;
using Owin;




namespace Bookstore.Web
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigurationSetup.ConfigureConfiguration();




        }
    }

    public static class ConfigurationSetup
    {
        public static void ConfigureConfiguration()
        {
            // Implementation placeholder (if needed, add configuration logic here)
        }
    }
}
