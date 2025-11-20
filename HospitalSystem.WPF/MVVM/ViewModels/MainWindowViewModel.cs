using HospitalSystem.WPF.MVVM.ViewModels;
using HospitalSystem.WPF.MVVM.Stores;

namespace HospitalSystem.WPF.MVVM.ViewModels
{
    public class MainWindowViewModel : BaseViewModel
    {
        public NavigationStore NavigationStore { get; }

        public BaseViewModel? CurrentViewModel => NavigationStore.CurrentViewModel;

        public MainWindowViewModel(NavigationStore navigationStore)
        {
            NavigationStore = navigationStore;

            NavigationStore.CurrentViewModelChanged += () =>
            {
                OnPropertyChanged(nameof(CurrentViewModel));
            };
        }
    }
}
