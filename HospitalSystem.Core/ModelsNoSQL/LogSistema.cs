using System;

namespace HospitalSystem.Core.ModelsNoSQL
{
    public class LogSistema
    {
        public int Id { get; set; }
        public string Accion { get; set; }
        public string Usuario { get; set; }
        public DateTime Fecha { get; set; }
    }
}
