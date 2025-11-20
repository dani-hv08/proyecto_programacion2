using HospitalSystem.Data;
using HospitalSystem.Data.LiteDB;
using HospitalSystem.WPF.MVVM.Views;
using System.Windows;

namespace HospitalSystem.WPF
{
    public partial class MainWindow : Window
    {
        
            public MainWindow()
            {
                InitializeComponent();
            }


        // ========================================
        // MÉTODOS DE NAVEGACIÓN ENTRE VISTAS
        // ========================================

        public void MostrarVista(object vista)
        {
            MenuPanel.Visibility = Visibility.Collapsed;
            MainContent.Visibility = Visibility.Visible;
            MainContent.Content = vista;
        }

        public void MostrarMenu()
        {
            MainContent.Visibility = Visibility.Collapsed;
            MenuPanel.Visibility = Visibility.Visible;
        }


        // ========================================
        // CLICK BOTONES DEL MENÚ
        // ========================================

        private void BtnCitas_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "El módulo de Citas Médicas está en construcción.",
                "Información",
                MessageBoxButton.OK,
                MessageBoxImage.Information
            );
        }

        private void BtnConsultas_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "El módulo de Consultas está en construcción.",
                "Información",
                MessageBoxButton.OK,
                MessageBoxImage.Information
            );
        }

        private void BtnPacientes_Click(object sender, RoutedEventArgs e)
        {
            // Cargar tu vista Pacientes
            MostrarVista(new PacientesGestorView());
        }

        private void BtnMedicos_Click(object sender, RoutedEventArgs e)
        {
            MostrarVista(new MedicosGestorView()
            {
                DataContext = new HospitalSystem.WPF.MVVM.ViewModels.MedicosGestorViewModel()
            });
        }


        // ========================================
        // BOTÓN CANCELAR (VOLVER AL LOGIN)
        // ========================================

        private void BtnSalir_Click(object sender, RoutedEventArgs e)
        {
            // Volver al Login
            var login = new LoginWindow();
            login.Show();

            // Cerrar panel principal
            this.Close();
        }
    }
}
