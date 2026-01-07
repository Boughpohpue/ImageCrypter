using Microsoft.Extensions.DependencyInjection;

namespace ImageCrypter.WinformsClient
{
    internal static class Program
    {
        private static IServiceProvider _serviceProvider;

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            ServiceCollection services = new ServiceCollection();

            ServicesConfiguration.ConfigureServices(services);

            _serviceProvider = services.BuildServiceProvider();

            Application.Run(_serviceProvider.GetService(typeof(MainForm)) as MainForm);
        }
    }
}