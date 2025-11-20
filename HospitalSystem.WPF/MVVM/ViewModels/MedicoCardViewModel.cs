using HospitalSystem.Core.Models;

namespace HospitalSystem.WPF.MVVM.ViewModels
{
    public class MedicoCardViewModel : BaseViewModel
    {
        public string IdMedico { get; }
        public string Nombre { get; }
        public string Especialidad { get; }
        public string Telefono { get; }

        public MedicoCardViewModel(Medico m)
        {
            IdMedico = m.IdMedico;
            Nombre = m.Nombre;
            Especialidad = m.Especialidad;
            Telefono = m.Telefono;
        }
    }
}
