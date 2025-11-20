using HospitalSystem.Core.ModelsNoSQL;
using System.Collections.Generic;

namespace HospitalSystem.Data.LiteDB
{
    public class PacienteRelacionRepositoryNoSQL
    {
        private readonly LiteDbContext _context;

        public PacienteRelacionRepositoryNoSQL(LiteDbContext context)
        {
            _context = context;
        }

        public void Insert(PacienteRelacion r)
        {
            _context.PacienteRelaciones.Upsert(r);
        }

        public PacienteRelacion Get(string idPaciente)
        {
            return _context.PacienteRelaciones.FindOne(x => x.IdPaciente == idPaciente);
        }

        public List<PacienteRelacion> GetAll()
        {
            return _context.PacienteRelaciones.Query().ToList();
        }
    }
}
