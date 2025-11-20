using LiteDB;

namespace HospitalSystem.Data.LiteDB
{
    public class LiteDbContext
    {
        private readonly LiteDatabase _db;

        public LiteDbContext(string dbPath)
        {
            _db = new LiteDatabase(dbPath);
        }

        public ILiteCollection<HospitalSystem.Core.ModelsNoSQL.PacienteRelacion> PacienteRelaciones
            => _db.GetCollection<HospitalSystem.Core.ModelsNoSQL.PacienteRelacion>("PacienteRelaciones");

        public ILiteCollection<HospitalSystem.Core.ModelsNoSQL.LogSistema> Logs
            => _db.GetCollection<HospitalSystem.Core.ModelsNoSQL.LogSistema>("Logs");

        public ILiteCollection<BsonDocument> Configuracion
            => _db.GetCollection<BsonDocument>("Configuracion");
    }
}
