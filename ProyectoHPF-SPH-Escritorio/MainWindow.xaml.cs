using MahApps.Metro.Controls;
using ProyectoHPF_SPH_Escritorio.Vista.Dialogos;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;


namespace ProyectoHPF_SPH_Escritorio
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : MetroWindow
    {
        private readonly Func<Login> _loginFactory;
        private readonly Func<Stock> _stockFactory;
        public MainWindow(Func<Login> loginFactory,Func<Stock> stockFactory)
        {
            InitializeComponent();
            _loginFactory = loginFactory;
            _stockFactory = stockFactory;
        }

        private void Button_Cerrar_Sesion(object sender, RoutedEventArgs e)
        {
            Login login = _loginFactory();
            Application.Current.MainWindow = login;
            login.Show();
            this.Close();
        }


        private void Button_Nav_Inventario(object sender, RoutedEventArgs e)
        {
            Stock stock = _stockFactory();
            Application.Current.MainWindow = stock;
            stock.Show();
            this.Close();
        }
        private void Button_Nav_Pedidos(object sender, RoutedEventArgs e)
        {
            // Ya estás en Pedidos
        }
        private void Button_Nav_Productos(object sender, RoutedEventArgs e)
        {

        }
    }
}