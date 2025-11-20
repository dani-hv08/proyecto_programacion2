using LiteDB;
using System.Linq;

namespace HospitalSystem.Data.LiteDB
{
    public static class DatabaseRunnerNoSQL
    {
        public static void EjecutarLiteDB()
        {
            var lite = new LiteDbContext("relaciones.db");

            // Si ya hay datos, no volver a cargar
            if (lite.PacienteRelaciones.Count() > 0)
                return;

            // Insertar relaciones
            var relaciones = DatabaseSeederNoSQL.GenerarRelaciones(50);
            lite.PacienteRelaciones.InsertBulk(relaciones);

            // Insertar logs
            var logs = DatabaseSeederNoSQL.GenerarLogs();
            lite.Logs.InsertBulk(logs);

            // Valor de configuración
            lite.Configuracion.Upsert(new BsonDocument
            {
                ["_id"] = "config",
                ["Tema"] = "oscuro",
                ["UltimoUsuario"] = "admin"
            });
        }
    }
}
