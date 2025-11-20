using HospitalSystem.WPF.MVVM.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace HospitalSystem.WPF.MVVM.Views
{
    public partial class MedicosGestorView : UserControl
    {
        public MedicosGestorView()
        {
            InitializeComponent();

            // Cargar el ViewModel principal de Médicos
            this.DataContext = new MedicosGestorViewModel();
        }

        // ====================================================
        //   BOTÓN: CREAR MÉDICO
        // ====================================================
        private void BtnCrearMedico_Click(object sender, RoutedEventArgs e)
        {
            var main = (MainWindow)Application.Current.MainWindow;

            // Ocultar menú
            main.MenuPanel.Visibility = Visibility.Collapsed;

            // Mostrar panel de contenido
            main.MainContent.Visibility = Visibility.Visible;

            // Mostrar vista de creación
            main.MainContent.Content = new CrearMedicoView()
            {
                DataContext = new CrearMedicoViewModel()
            };
        }

        // ====================================================
        //   BOTÓN: VOLVER AL MENÚ PRINCIPAL
        // ====================================================
        private void BtnVolver_Click(object sender, RoutedEventArgs e)
        {
            var main = (MainWindow)Application.Current.MainWindow;

            // Mostrar menú principal
            main.MostrarMenu();

            // Limpiar contenido actual
            main.MainContent.Content = null;
        }
    }
}
