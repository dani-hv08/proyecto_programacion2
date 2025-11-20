using HospitalSystem.Core.Models;
using HospitalSystem.Data.SQLite;
using HospitalSystem.WPF.MVVM.Commands;
using System;
using System.Windows;

namespace HospitalSystem.WPF.MVVM.ViewModels
{
    public class CrearMedicoViewModel : BaseViewModel
    {
        private readonly MedicoRepositorySQL _repo;

        public CrearMedicoViewModel()
        {
            _repo = new MedicoRepositorySQL(new SQLiteContext());

            GuardarCommand = new RelayCommand(GuardarMedico);
            VolverCommand = new RelayCommand(Volver);
        }

        // =================================
        //   PROPIEDADES PARA EL FORMULARIO
        // =================================

        private string _idMedico;
        public string IdMedico
        {
            get => _idMedico;
            set => SetProperty(ref _idMedico, value);
        }

        private string _nombre;
        public string Nombre
        {
            get => _nombre;
            set => SetProperty(ref _nombre, value);
        }

        private string _especialidad;
        public string Especialidad
        {
            get => _especialidad;
            set => SetProperty(ref _especialidad, value);
        }

        private string _telefono;
        public string Telefono
        {
            get => _telefono;
            set => SetProperty(ref _telefono, value);
        }

        // =================================
        //              COMMANDS
        // =================================

        public RelayCommand GuardarCommand { get; }
        public RelayCommand VolverCommand { get; }

        // =================================
        //        GUARDAR MÉDICO
        // =================================

        private void GuardarMedico(object obj)
        {
            if (string.IsNullOrWhiteSpace(IdMedico) ||
                string.IsNullOrWhiteSpace(Nombre) ||
                string.IsNullOrWhiteSpace(Especialidad))
            {
                MessageBox.Show("Debe completar: ID, Nombre y Especialidad.",
                                "Campos incompletos",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return;
            }

            var nuevo = new Medico
            {
                IdMedico = IdMedico,
                Nombre = Nombre,
                Especialidad = Especialidad,
                Telefono = Telefono
            };

            try
            {
                _repo.Insert(nuevo);

                MessageBox.Show("Médico creado correctamente.",
                                "Éxito",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information);

                Volver(null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        // =================================
        //              VOLVER
        // =================================
        private void Volver(object obj)
        {
            var main = (MainWindow)Application.Current.MainWindow;

            main.MenuPanel.Visibility = System.Windows.Visibility.Collapsed;
            main.MainContent.Visibility = System.Windows.Visibility.Visible;

            main.MainContent.Content = new Views.MedicosGestorView
            {
                DataContext = new MedicosGestorViewModel()
            };
        }
    }
}
