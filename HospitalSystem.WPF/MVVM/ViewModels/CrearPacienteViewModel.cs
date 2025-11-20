using HospitalSystem.Core.Models;
using HospitalSystem.Data.SQLite;
using HospitalSystem.WPF.MVVM.Commands;
using System;
using System.Windows;

namespace HospitalSystem.WPF.MVVM.ViewModels
{
    public class CrearPacienteViewModel : BaseViewModel
    {
        private readonly PacienteRepositorySQL _repo;

        public CrearPacienteViewModel()
        {
            _repo = new PacienteRepositorySQL(new SQLiteContext());

            GuardarCommand = new RelayCommand(GuardarPaciente);
            VolverCommand = new RelayCommand(Volver);
        }

        // ================================
        //  PROPIEDADES ENLAZADAS AL FORM
        // ================================
        private string _documento;
        public string Documento
        {
            get => _documento;
            set { SetProperty(ref _documento, value); }
        }

        private string _nombre;
        public string Nombre
        {
            get => _nombre;
            set { SetProperty(ref _nombre, value); }
        }

        private string _apellido;
        public string Apellido
        {
            get => _apellido;
            set { SetProperty(ref _apellido, value); }
        }

        private string _telefono;
        public string Telefono
        {
            get => _telefono;
            set { SetProperty(ref _telefono, value); }
        }

        private DateTime? _fechaNacimiento;
        public DateTime? FechaNacimiento
        {
            get => _fechaNacimiento;
            set { SetProperty(ref _fechaNacimiento, value); }
        }

        private string _direccion;
        public string Direccion
        {
            get => _direccion;
            set { SetProperty(ref _direccion, value); }
        }

        // ================================
        //         COMMANDS
        // ================================
        public RelayCommand GuardarCommand { get; }
        public RelayCommand VolverCommand { get; }

        // ================================
        //   GUARDAR PACIENTE
        // ================================
        private void GuardarPaciente(object obj)
        {
            if (string.IsNullOrWhiteSpace(Documento) ||
                string.IsNullOrWhiteSpace(Nombre) ||
                string.IsNullOrWhiteSpace(Apellido))
            {
                MessageBox.Show("Debe completar al menos: Documento, Nombre y Apellido.",
                                "Campos incompletos",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return;
            }

            var nuevo = new Paciente
            {
                IdPaciente = Documento,
                Nombre = Nombre,
                Apellido = Apellido,
                Telefono = Telefono,
                Direccion = Direccion,
                FechaNacimiento = FechaNacimiento ?? DateTime.Now
            };

            try
            {
                _repo.Add(nuevo);

                MessageBox.Show("Paciente creado correctamente.",
                                "Éxito",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information);

                // Volver a la lista de pacientes
                Volver(null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        // ================================
        //       VOLVER AL GESTOR
        // ================================
        private void Volver(object obj)
        {
            var main = (MainWindow)Application.Current.MainWindow;

            main.MenuPanel.Visibility = System.Windows.Visibility.Collapsed;
            main.MainContent.Visibility = System.Windows.Visibility.Visible;

            main.MainContent.Content = new Views.PacientesGestorView()
            {
                DataContext = new PacientesGestorViewModel()
            };
        }
    }
}
