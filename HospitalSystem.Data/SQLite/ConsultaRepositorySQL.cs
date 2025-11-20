using HospitalSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Data.SQLite;

namespace HospitalSystem.Data.SQLite
{
    public class ConsultaRepositorySQL
    {
        private readonly SQLiteContext _context;

        public ConsultaRepositorySQL(SQLiteContext context)
        {
            _context = context;
        }

        public void Insert(Consulta c)
        {
            using var conn = _context.GetConnection();
            conn.Open();

            string sql = @"
                INSERT OR REPLACE INTO Consultas
                (IdConsulta, IdPaciente, IdMedico, Fecha, Diagnostico, Tratamiento, Notas)
                VALUES (@id, @pac, @med, @fec, @diag, @trat, @not);";

            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", c.IdConsulta);
            cmd.Parameters.AddWithValue("@pac", c.IdPaciente);
            cmd.Parameters.AddWithValue("@med", c.IdMedico);
            cmd.Parameters.AddWithValue("@fec", c.Fecha);
            cmd.Parameters.AddWithValue("@diag", c.Diagnostico);
            cmd.Parameters.AddWithValue("@trat", c.Tratamiento);
            cmd.Parameters.AddWithValue("@not", c.Notas);

            cmd.ExecuteNonQuery();
        }

        public List<Consulta> GetAll()
        {
            List<Consulta> lista = new();

            using var conn = _context.GetConnection();
            conn.Open();

            string sql = "SELECT * FROM Consultas";

            using var cmd = new SQLiteCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new Consulta
                {
                    IdConsulta = reader["IdConsulta"].ToString(),
                    IdPaciente = reader["IdPaciente"].ToString(),
                    IdMedico = reader["IdMedico"].ToString(),
                    Fecha = DateTime.Parse(reader["Fecha"].ToString()),
                    Diagnostico = reader["Diagnostico"].ToString(),
                    Tratamiento = reader["Tratamiento"].ToString(),
                    Notas = reader["Notas"].ToString()
                });
            }

            return lista;
        }
    }
}
