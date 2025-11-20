using HospitalSystem.Core.Models;
using HospitalSystem.Data.SQLite;
using HospitalSystem.WPF.MVVM.ViewModels;
using HospitalSystem.WPF.MVVM.Commands;

using System;
using System.Windows;
using System.Windows.Input;

public class VerPacienteViewModel : BaseViewModel
{
    private readonly PacienteRepositorySQL _repo;
    private readonly Paciente _pacienteOriginal;

    public string IdPaciente { get; } // solo lectura

    private string _nombre;
    public string Nombre
    {
        get => _nombre;
        set => SetProperty(ref _nombre, value);
    }

    private string _apellido;
    public string Apellido
    {
        get => _apellido;
        set => SetProperty(ref _apellido, value);
    }

    private string _telefono;
    public string Telefono
    {
        get => _telefono;
        set => SetProperty(ref _telefono, value);
    }

    private string _direccion;
    public string Direccion
    {
        get => _direccion;
        set => SetProperty(ref _direccion, value);
    }

    private DateTime _fechaNacimiento;
    public DateTime FechaNacimiento
    {
        get => _fechaNacimiento;
        set => SetProperty(ref _fechaNacimiento, value);
    }

    // =============================
    //      COMANDO ACTUALIZAR
    // =============================
    public ICommand ActualizarCommand { get; }

    public VerPacienteViewModel(Paciente paciente)
    {
        _repo = new PacienteRepositorySQL(new SQLiteContext());
        _pacienteOriginal = paciente;

        // Copiar al VM
        IdPaciente = paciente.IdPaciente;
        Nombre = paciente.Nombre;
        Apellido = paciente.Apellido;
        Telefono = paciente.Telefono;
        Direccion = paciente.Direccion;
        FechaNacimiento = paciente.FechaNacimiento;

        ActualizarCommand = new RelayCommand(_ => ActualizarPaciente());
    }

    private void ActualizarPaciente()
    {
        try
        {
            var p = new Paciente
            {
                IdPaciente = IdPaciente,
                Nombre = Nombre,
                Apellido = Apellido,
                Telefono = Telefono,
                Direccion = Direccion,
                FechaNacimiento = FechaNacimiento
            };

            _repo.Update(p);

            MessageBox.Show("Paciente actualizado correctamente");

        }
        catch (Exception ex)
        {
            MessageBox.Show("Error al actualizar: " + ex.Message);
        }
    }
}
