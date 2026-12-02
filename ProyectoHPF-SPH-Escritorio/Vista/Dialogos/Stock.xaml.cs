using System;
using System.Windows;
using MahApps.Metro.Controls;

namespace ProyectoHPF_SPH_Escritorio.Vista.Dialogos
{
    public partial class Stock : MetroWindow
    {
        private readonly Func<MainWindow> _pedidosFactory;
        private readonly Func<Login> _loginFactory;

        public Stock(Func<MainWindow> pedidosFactory, Func<Login> loginFactory)
        {
            InitializeComponent();
            _pedidosFactory = pedidosFactory;
            _loginFactory = loginFactory;
        }

        private void Button_Nav_Inventario(object sender, RoutedEventArgs e)
        {
        }

        private void Button_Nav_Productos(object sender, RoutedEventArgs e)
        {
        }

        private void Button_Nav_Pedidos(object sender, RoutedEventArgs e)
        {
            MainWindow mainwindow = _pedidosFactory();
            Application.Current.MainWindow = mainwindow;
            mainwindow.Show();
            this.Close();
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