using HospitalSystem.Core.Models;
using HospitalSystem.WPF.MVVM.ViewModels;
using HospitalSystem.WPF.MVVM.Views;
using System;
using System.Windows;
using System.Windows.Input;

namespace HospitalSystem.WPF.Commands
{
    public class VerPacienteCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        private readonly Paciente _paciente;

        public VerPacienteCommand(Paciente paciente)
        {
            _paciente = paciente;
        }

        public bool CanExecute(object? parameter) => true;

        public void Execute(object? parameter)
        {
            var main = (MainWindow)Application.Current.MainWindow;

            main.MenuPanel.Visibility = Visibility.Collapsed;
            main.MainContent.Visibility = Visibility.Visible;

            // Crear vista
            var vista = new VerPacienteView();

            // Inyectar ViewModel
            vista.DataContext = new VerPacienteViewModel(_paciente);

            // Cargar vista
            main.MainContent.Content = vista;
        }
    }
}
