using HospitalSystem.Core.Servicios;
using HospitalSystem.Core.Interfaces;
using HospitalSystem.Data.SQLite;
using HospitalSystem.Data.LiteDB;
using HospitalSystem.Core.Estructuras;

namespace HospitalSystem.WPF.Startup
{
    public static class ServiceLocator
    {
        private static bool _initialized = false;
        private static SistemaHospital _sistema;

        public static SistemaHospital GetSistema()
        {
            if (_initialized)
                return _sistema;

            // ------------------ SQL ---------------------
            var sqliteContext = new SQLiteContext("hospital.db");
            SQLiteInitializer.Initialize(sqliteContext);

            var pacienteRepoSQL = new PacienteRepositorySQL(sqliteContext);

            // ------------------ NoSQL --------------------
            var liteDbContext = new LiteDbContext("relaciones.db");
            var relacionesRepo = new PacienteRelacionRepositoryNoSQL(liteDbContext);

            // ------------------ Servicios ----------------
            IPacienteService pacienteService = new PacienteService();
            IMedicoService medicoService = new MedicoService();
            ICitaService citaService = new CitaService();
            IRecomendacionService recomendacionService =
                new RecomendacionService(new Grafo());

            // -------------- Fachada Central --------------
            _sistema = new SistemaHospital(
                pacienteService,
                medicoService,
                citaService,
                recomendacionService
            );

            _initialized = true;
            return _sistema;
        }
    }
}
