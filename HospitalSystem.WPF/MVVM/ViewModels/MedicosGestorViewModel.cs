using HospitalSystem.Core.Models;
using HospitalSystem.Data.SQLite;
using HospitalSystem.WPF.MVVM.Commands;
using HospitalSystem.WPF.MVVM.Views;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace HospitalSystem.WPF.MVVM.ViewModels
{
    public class MedicosGestorViewModel : BaseViewModel
    {
        private readonly MedicoRepositorySQL _repo;

        public ObservableCollection<Medico> Medicos { get; set; }
        public ObservableCollection<MedicoCardViewModel> Tarjetas { get; set; }
        public ObservableCollection<MedicoCardViewModel> TarjetasFiltradas { get; set; }

        private string _filtro = "";
        public string Filtro
        {
            get => _filtro;
            set
            {
                if (SetProperty(ref _filtro, value))
                    AplicarFiltro();
            }
        }

        public RelayCommand VerMedicoCommand { get; }
        public RelayCommand CrearMedicoCommand { get; }

        public MedicosGestorViewModel()
        {
            _repo = new MedicoRepositorySQL(new SQLiteContext());

            Medicos = new ObservableCollection<Medico>();
            Tarjetas = new ObservableCollection<MedicoCardViewModel>();
            TarjetasFiltradas = new ObservableCollection<MedicoCardViewModel>();

            VerMedicoCommand = new RelayCommand(p => VerMedico(p as MedicoCardViewModel));
            CrearMedicoCommand = new RelayCommand(_ => CrearMedico());

            CargarMedicos();
            AplicarFiltro();
        }

        private void CargarMedicos()
        {
            Medicos.Clear();
            Tarjetas.Clear();

            var lista = _repo.GetAll();

            foreach (var m in lista)
            {
                Medicos.Add(m);
                Tarjetas.Add(new MedicoCardViewModel(m));
            }
        }

        private void AplicarFiltro()
        {
            TarjetasFiltradas.Clear();

            var lista = string.IsNullOrWhiteSpace(Filtro)
                ? Tarjetas
                : Tarjetas.Where(t =>
                        t.IdMedico.Contains(Filtro, System.StringComparison.OrdinalIgnoreCase)
                        || t.Nombre.Contains(Filtro, System.StringComparison.OrdinalIgnoreCase)
                        || t.Especialidad.Contains(Filtro, System.StringComparison.OrdinalIgnoreCase));

            foreach (var t in lista)
                TarjetasFiltradas.Add(t);
        }

        private void VerMedico(MedicoCardViewModel card)
        {
            if (card == null) return;

            var medicoReal = _repo.GetById(card.IdMedico);

            var main = (MainWindow)Application.Current.MainWindow;
            main.MenuPanel.Visibility = Visibility.Collapsed;
            main.MainContent.Visibility = Visibility.Visible;

            var vista = new VerMedicoView();
            vista.DataContext = new VerMedicoViewModel(medicoReal);

            main.MainContent.Content = vista;
        }

        private void CrearMedico()
        {
            var main = (MainWindow)Application.Current.MainWindow;

            main.MenuPanel.Visibility = Visibility.Collapsed;
            main.MainContent.Visibility = Visibility.Visible;

            main.MainContent.Content = new CrearMedicoView()
            {
                DataContext = new CrearMedicoViewModel()
            };
        }
    }
}
