using Microsoft.Extensions.DependencyInjection;
using ProyectoHPF_SPH_Escritorio.Vista.Dialogos;
using System.Configuration;
using System.Data;
using System.Windows;


namespace ProyectoHPF_SPH_Escritorio
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    /// 


    public partial class App : Application
    {
        private readonly IServiceProvider _serviceProvider;

        public App()
        {
            ServiceCollection services = new ServiceCollection();
            ConfigureServices(services);
            _serviceProvider = services.BuildServiceProvider();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            // 1. Registrar las ventanas en el contenedor
            services.AddTransient<Login>();
            services.AddTransient<MainWindow>();
            services.AddTransient<Stock>();

            // 2. Registrar las factorías para romper la dependencia circular
            services.AddTransient<Func<Login>>(serviceProvider =>
                () => serviceProvider.GetRequiredService<Login>());
            services.AddTransient<Func<MainWindow>>(serviceProvider =>
                () => serviceProvider.GetRequiredService<MainWindow>());
            services.AddTransient<Func<Stock>>(serviceProvider =>
                () => serviceProvider.GetRequiredService<Stock>());
        }


        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            Login login = _serviceProvider.GetRequiredService<Login>();
            MainWindow = login;
            ShutdownMode = ShutdownMode.OnMainWindowClose;
            login.Show();
        }
        protected override void OnExit(ExitEventArgs e)
        {
            base.OnExit(e);
            if (_serviceProvider is IDisposable disposable)
                disposable.Dispose();
        }

    }

}
