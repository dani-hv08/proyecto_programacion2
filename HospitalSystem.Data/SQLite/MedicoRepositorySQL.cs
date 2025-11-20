using HospitalSystem.Core.Models;
using System.Collections.Generic;
using System.Data.SQLite;

namespace HospitalSystem.Data.SQLite
{
    public class MedicoRepositorySQL
    {
        private readonly SQLiteContext _context;

        public MedicoRepositorySQL(SQLiteContext context)
        {
            _context = context;
        }

        // ===========================
        //      INSERT (CREATE)
        // ===========================
        public void Insert(Medico m)
        {
            using var conn = _context.GetConnection();
            conn.Open();

            string sql = @"
                INSERT OR REPLACE INTO Medicos
                (IdMedico, Nombre, Especialidad, Telefono)
                VALUES (@id, @nom, @esp, @tel);";

            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", m.IdMedico);
            cmd.Parameters.AddWithValue("@nom", m.Nombre);
            cmd.Parameters.AddWithValue("@esp", m.Especialidad);
            cmd.Parameters.AddWithValue("@tel", m.Telefono);

            cmd.ExecuteNonQuery();
        }

        // Alias para mantener compatibilidad con el resto del sistema
        public void Add(Medico m) => Insert(m);


        // ===========================
        //        SELECT ALL
        // ===========================
        public List<Medico> GetAll()
        {
            var lista = new List<Medico>();

            using var conn = _context.GetConnection();
            conn.Open();

            string sql = "SELECT * FROM Medicos";

            using var cmd = new SQLiteCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new Medico
                {
                    IdMedico = reader["IdMedico"].ToString(),
                    Nombre = reader["Nombre"].ToString(),
                    Especialidad = reader["Especialidad"].ToString(),
                    Telefono = reader["Telefono"].ToString()
                });
            }

            return lista;
        }

        // ===========================
        //     SELECT BY ID
        // ===========================
        public Medico GetById(string id)
        {
            using var conn = _context.GetConnection();
            conn.Open();

            string sql = @"SELECT * FROM Medicos WHERE IdMedico = @id";

            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);

            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new Medico
                {
                    IdMedico = reader["IdMedico"].ToString(),
                    Nombre = reader["Nombre"].ToString(),
                    Especialidad = reader["Especialidad"].ToString(),
                    Telefono = reader["Telefono"].ToString()
                };
            }

            return null;
        }
    }
}
