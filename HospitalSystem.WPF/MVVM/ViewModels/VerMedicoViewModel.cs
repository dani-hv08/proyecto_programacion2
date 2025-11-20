using HospitalSystem.Core.Models;
using HospitalSystem.Data.SQLite;
using HospitalSystem.WPF.MVVM.Commands;
using System.Windows;

namespace HospitalSystem.WPF.MVVM.ViewModels
{
    public class VerMedicoViewModel : BaseViewModel
    {
        private readonly MedicoRepositorySQL _repo;

        public Medico Medico { get; set; }

        public VerMedicoViewModel(Medico medico)
        {
            _repo = new MedicoRepositorySQL(new SQLiteContext());
            Medico = medico;

            VolverCommand = new RelayCommand(Volver);
        }

        public RelayCommand VolverCommand { get; }

        private void Volver(object? obj)
        {
            var main = (MainWindow)Application.Current.MainWindow;

            main.MenuPanel.Visibility = Visibility.Collapsed;
            main.MainContent.Visibility = Visibility.Visible;

            main.MainContent.Content = new Views.MedicosGestorView()
            {
                DataContext = new MedicosGestorViewModel()
            };
        }

        // PROPIEDADES ENLAZADAS
        public string IdMedico
        {
            get => Medico.IdMedico;
            set { Medico.IdMedico = value; OnPropertyChanged(); }
        }

        public string Nombre
        {
            get => Medico.Nombre;
            set { Medico.Nombre = value; OnPropertyChanged(); }
        }

        public string Especialidad
        {
            get => Medico.Especialidad;
            set { Medico.Especialidad = value; OnPropertyChanged(); }
        }

        public string Telefono
        {
            get => Medico.Telefono;
            set { Medico.Telefono = value; OnPropertyChanged(); }
        }
    }
}
