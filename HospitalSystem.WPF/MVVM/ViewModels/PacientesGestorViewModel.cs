using HospitalSystem.Core.Models;
using HospitalSystem.Data.SQLite;
using HospitalSystem.WPF.MVVM.Commands;
using HospitalSystem.WPF.MVVM.Views;
using HospitalSystem.WPF.MVVM.Stores;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace HospitalSystem.WPF.MVVM.ViewModels
{
    public class PacientesGestorViewModel : BaseViewModel
    {
        private readonly PacienteRepositorySQL _repo;

        public ObservableCollection<Paciente> Pacientes { get; set; }
        public ObservableCollection<PacienteCardViewModel> Tarjetas { get; set; }
        public ObservableCollection<PacienteCardViewModel> TarjetasFiltradas { get; set; }

        private string _filtroId = "";
        public string FiltroId
        {
            get => _filtroId;
            set
            {
                if (SetProperty(ref _filtroId, value))
                    AplicarFiltro();
            }
        }

        private readonly NavigationStore _navigationStore;

        // ============================
        //   CONSTRUCTOR PRINCIPAL
        // ============================
        public PacientesGestorViewModel(NavigationStore navigationStore)
        {
            _navigationStore = navigationStore;
            _repo = new PacienteRepositorySQL(new SQLiteContext());

            Pacientes = new ObservableCollection<Paciente>();
            Tarjetas = new ObservableCollection<PacienteCardViewModel>();
            TarjetasFiltradas = new ObservableCollection<PacienteCardViewModel>();

            VerPacienteCommand = new RelayCommand(p => VerPaciente(p as PacienteCardViewModel));
            CrearPacienteCommand = new RelayCommand(_ => CrearPaciente());

            CargarPacientes();
            AplicarFiltro();
        }

        // OPCIONAL — si tu vista usa el constructor vacío
        public PacientesGestorViewModel()
        {
            _repo = new PacienteRepositorySQL(new SQLiteContext());

            Pacientes = new ObservableCollection<Paciente>();
            Tarjetas = new ObservableCollection<PacienteCardViewModel>();
            TarjetasFiltradas = new ObservableCollection<PacienteCardViewModel>();

            VerPacienteCommand = new RelayCommand(p => VerPaciente(p as PacienteCardViewModel));
            CrearPacienteCommand = new RelayCommand(_ => CrearPaciente());

            CargarPacientes();
            AplicarFiltro();
        }

        public RelayCommand VerPacienteCommand { get; }
        public RelayCommand CrearPacienteCommand { get; }

        // ============================
        //   CARGAR DESDE BASE DE DATOS
        // ============================
        private void CargarPacientes()
        {
            Pacientes.Clear();
            Tarjetas.Clear();

            var lista = _repo.GetAll(); // ESTO TRAE DE LA BD

            foreach (var p in lista)
            {
                Pacientes.Add(p);
                Tarjetas.Add(new PacienteCardViewModel(p));
            }
        }

        // ============================
        //       FILTRO DE TARJETAS
        // ============================
        private void AplicarFiltro()
        {
            TarjetasFiltradas.Clear();

            var lista = string.IsNullOrWhiteSpace(FiltroId)
                ? Tarjetas
                : Tarjetas.Where(t =>
                        t.IdPaciente.Contains(FiltroId, System.StringComparison.OrdinalIgnoreCase)
                        || t.Nombre.Contains(FiltroId, System.StringComparison.OrdinalIgnoreCase)
                        || t.Apellido.Contains(FiltroId, System.StringComparison.OrdinalIgnoreCase));

            foreach (var t in lista)
                TarjetasFiltradas.Add(t);
        }

        // ============================
        //        BOTÓN "VER"
        // ============================
        private void VerPaciente(PacienteCardViewModel card)
        {
            if (card == null) return;

            // Obtener paciente REAL desde BD
            var pacienteReal = _repo.GetById(card.IdPaciente);

            var main = (MainWindow)Application.Current.MainWindow;
            main.MenuPanel.Visibility = Visibility.Collapsed;
            main.MainContent.Visibility = Visibility.Visible;

            var vista = new VerPacienteView();
            vista.DataContext = new VerPacienteViewModel(pacienteReal);

            main.MainContent.Content = vista;
        }




        private void CrearPaciente()
        {
            MessageBox.Show("Formulario de creación en progreso.");
        }
    }
}
