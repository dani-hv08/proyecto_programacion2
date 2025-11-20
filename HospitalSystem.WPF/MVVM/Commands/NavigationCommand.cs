using HospitalSystem.WPF.MVVM.Stores;
using HospitalSystem.WPF.MVVM.ViewModels;
using System;
using System.Windows.Input;

namespace HospitalSystem.WPF.MVVM.Commands
{
    public class NavigationCommand<TViewModel> : ICommand where TViewModel : BaseViewModel
    {
        private readonly NavigationStore _navigationStore;
        private readonly Func<TViewModel> _createViewModel;

        public NavigationCommand(NavigationStore navigationStore, Func<TViewModel> createViewModel)
        {
            _navigationStore = navigationStore;
            _createViewModel = createViewModel;
        }

        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter) => true;

        public void Execute(object? parameter)
        {
            _navigationStore.CurrentViewModel = _createViewModel();
        }
    }
}
