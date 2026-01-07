using Microsoft.Extensions.DependencyInjection;

namespace ImageCrypter.WinformsClient
{
    public static class ServicesConfiguration
    {
        public static void ConfigureServices(ServiceCollection services)
        {
            Core.ServicesConfiguration.ConfigureServices(services);

            services.AddSingleton<MainForm>();
        }
    }
}
