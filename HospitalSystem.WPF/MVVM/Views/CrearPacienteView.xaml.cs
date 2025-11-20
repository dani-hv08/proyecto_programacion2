using HospitalSystem.WPF.MVVM.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace HospitalSystem.WPF.MVVM.Views
{
    /// <summary>
    /// Lógica de interacción para CrearPacienteView.xaml
    /// </summary>
    public partial class CrearPacienteView : UserControl
    {
        public CrearPacienteView()
        {
            InitializeComponent();
            this.DataContext = new CrearPacienteViewModel();
        }
        private void BtnVolver_Click(object sender, RoutedEventArgs e)
        {
            var main = (MainWindow)Application.Current.MainWindow;

            main.MostrarMenu(); // ← oculta contenido y muestra menú

            // Ahora carga el módulo Pacientes
            main.MostrarVista(new PacientesGestorView());
        }


    }
}
