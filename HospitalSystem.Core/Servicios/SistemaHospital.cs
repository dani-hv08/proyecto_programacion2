using HospitalSystem.Core.Interfaces;

namespace HospitalSystem.Core.Servicios
{
    public class SistemaHospital
    {
        public IPacienteService Pacientes { get; }
        public IMedicoService Medicos { get; }
        public ICitaService Citas { get; }
        public IRecomendacionService Recomendaciones { get; }

        public SistemaHospital(
            IPacienteService pacienteService,
            IMedicoService medicoService,
            ICitaService citaService,
            IRecomendacionService recomendacionService)
        {
            Pacientes = pacienteService;
            Medicos = medicoService;
            Citas = citaService;
            Recomendaciones = recomendacionService;
        }
    }
}
