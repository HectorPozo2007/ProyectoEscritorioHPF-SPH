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
        public MainWindow(Func<Login> loginFactory)
        {
            InitializeComponent();
            _loginFactory = loginFactory;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Login login = _loginFactory();
            Application.Current.MainWindow = login;
            login.Show();
            this.Close();
        }
    }
}