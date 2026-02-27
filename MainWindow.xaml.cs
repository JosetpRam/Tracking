using System;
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
using Tracking.Model;
using Tracking.ViewModel;

namespace Tracking
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            SeedData();
        }

        private void SeedData()
        {
            throw new NotImplementedException();
        }
        //Aqui se pueden agregar datos de prueba para la aplicación, como productos o cualquier otra información relevante para el funcionamiento de la aplicacion 
    }
}