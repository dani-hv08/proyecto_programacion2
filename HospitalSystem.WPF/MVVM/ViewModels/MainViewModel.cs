using HospitalSystem.WPF.MVVM.Commands;
using HospitalSystem.WPF.MVVM.Stores;
using System.Windows.Input;

namespace HospitalSystem.WPF.MVVM.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly NavigationStore _navigationStore;

        public BaseViewModel? CurrentViewModel => _navigationStore.CurrentViewModel;

        public ICommand MostrarMenuPrincipalCommand { get; }
        public ICommand MostrarPacientesCommand { get; }
        public ICommand MostrarMedicosCommand { get; }
        public ICommand MostrarCitasCommand { get; }
        public ICommand MostrarConsultasCommand { get; }

        public MainViewModel(NavigationStore navigationStore)
        {
            _navigationStore = navigationStore;

            _navigationStore.CurrentViewModelChanged += () =>
            {
                OnPropertyChanged(nameof(CurrentViewModel));
            };

            // Comandos
            MostrarMenuPrincipalCommand =
            new NavigationCommand<MenuPrincipalViewModel>(
                _navigationStore,
                () => new MenuPrincipalViewModel(_navigationStore));

                    MostrarPacientesCommand =
                        new NavigationCommand<PacientesGestorViewModel>(
                            _navigationStore,
                            () => new PacientesGestorViewModel(_navigationStore));

           /* MostrarMedicosCommand =
                new NavigationCommand<MedicosGestorViewModel>(
                    _navigationStore,
                    () => new MedicosGestorViewModel(_navigationStore));

            MostrarCitasCommand =
                new NavigationCommand<CitasGestorViewModel>(
                    _navigationStore,
                    () => new CitasGestorViewModel(_navigationStore));

            MostrarConsultasCommand =
                new NavigationCommand<ConsultasGestorViewModel>(
                    _navigationStore,
                    () => new ConsultasGestorViewModel(_navigationStore));*/
        }
    }
}
