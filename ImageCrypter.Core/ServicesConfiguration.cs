using ImageCrypter.Core.Interfaces;
using ImageCrypter.Core.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ImageCrypter.Core
{
    public static class ServicesConfiguration
    {
        public static void ConfigureServices(ServiceCollection services)
        {
            services.AddSingleton<IRandomService, RandomService>();
            services.AddSingleton<IColorHelperService, ColorHelperService>();
            services.AddSingleton<IBinaryHelperService, BinaryHelperService>();
            services.AddSingleton<ICryptographyService, CryptographyService>();
            services.AddSingleton<IImageEncodingService, ImageEncodingService>();
        }
    }
}