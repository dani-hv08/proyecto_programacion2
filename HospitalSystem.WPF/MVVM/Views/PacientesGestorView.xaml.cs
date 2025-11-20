using HospitalSystem.WPF.MVVM.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace HospitalSystem.WPF.MVVM.Views
{
    public partial class PacientesGestorView : UserControl
    {
        public PacientesGestorView()
        {
            InitializeComponent();
            this.DataContext = new PacientesGestorViewModel();
        }

        private void BtnCrearPaciente_Click(object sender, RoutedEventArgs e)
        {
            var main = (MainWindow)Application.Current.MainWindow;

            main.MenuPanel.Visibility = Visibility.Collapsed;
            main.MainContent.Visibility = Visibility.Visible;

            main.MainContent.Content = new CrearPacienteView()
            {
                DataContext = new CrearPacienteViewModel()
            };
        }

        private void BtnVolver_Click(object sender, RoutedEventArgs e)
        {
            var main = (MainWindow)Application.Current.MainWindow;
            main.MostrarMenu();
        }
    }
}
