using HospitalSystem.WPF.MVVM.Commands;
using HospitalSystem.WPF.MVVM.Stores;
using System.Windows.Input;

namespace HospitalSystem.WPF.MVVM.ViewModels
{
    public class MenuPrincipalViewModel : BaseViewModel
    {
        public ICommand IrPacientesCommand { get; }

        public MenuPrincipalViewModel(NavigationStore store)
        {
            IrPacientesCommand = new NavigationCommand<PacientesGestorViewModel>(
                store,
                () => new PacientesGestorViewModel(store)
            );
        }
    }
}
