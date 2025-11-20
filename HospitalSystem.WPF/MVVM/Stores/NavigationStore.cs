using HospitalSystem.WPF.MVVM.ViewModels;
using System;

namespace HospitalSystem.WPF.MVVM.Stores
{
    public class NavigationStore
    {
        private BaseViewModel? _currentViewModel;

        // El ViewModel actual puede ser null al inicio (esto es correcto)
        public BaseViewModel? CurrentViewModel
        {
            get => _currentViewModel;
            set
            {
                _currentViewModel = value;
                OnCurrentViewModelChanged();
            }
        }

        // Evento REAL de navegación (NO PropertyChanged)
        public event Action? CurrentViewModelChanged;

        private void OnCurrentViewModelChanged()
        {
            CurrentViewModelChanged?.Invoke();
        }
    }
}
