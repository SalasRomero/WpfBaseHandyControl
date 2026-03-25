using Microsoft.Extensions.DependencyInjection;
using System.Configuration;
using System.Data;
using System.Windows;

namespace WpfBaseHandyControl
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static IServiceProvider Services { get; private set; }
        protected override void OnStartup(StartupEventArgs e)
        {

            var serviceCollection = new ServiceCollection();
            ConfigureServices(serviceCollection);
            Services = serviceCollection.BuildServiceProvider();


            var mainWin = Services.GetRequiredService<MainWindow>();
            mainWin.Show();
        }


        private void ConfigureServices(IServiceCollection service) 
        {
            service.AddSingleton<MainWindow>();
        }
    }

}
