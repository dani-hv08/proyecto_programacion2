using HospitalSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Data.SQLite;

namespace HospitalSystem.Data.SQLite
{
    public class CitaRepositorySQL
    {
        private readonly SQLiteContext _context;

        public CitaRepositorySQL(SQLiteContext context)
        {
            _context = context;
        }

        public void Insert(Cita c)
        {
            using var conn = _context.GetConnection();
            conn.Open();

            string sql = @"
                INSERT OR REPLACE INTO Citas
                (IdCita, IdPaciente, IdMedico, Fecha, Tipo, Prioridad)
                VALUES (@id, @pac, @med, @fec, @tipo, @pri);";

            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", c.IdCita);
            cmd.Parameters.AddWithValue("@pac", c.IdPaciente);
            cmd.Parameters.AddWithValue("@med", c.IdMedico);
            cmd.Parameters.AddWithValue("@fec", c.Fecha);
            cmd.Parameters.AddWithValue("@tipo", c.Tipo);
            cmd.Parameters.AddWithValue("@pri", c.Prioridad);

            cmd.ExecuteNonQuery();
        }

        public List<Cita> GetAll()
        {
            List<Cita> lista = new();

            using var conn = _context.GetConnection();
            conn.Open();

            string sql = "SELECT * FROM Citas";

            using var cmd = new SQLiteCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new Cita
                {
                    IdCita = reader["IdCita"].ToString(),
                    IdPaciente = reader["IdPaciente"].ToString(),
                    IdMedico = reader["IdMedico"].ToString(),
                    Fecha = DateTime.Parse(reader["Fecha"].ToString()),
                    Tipo = reader["Tipo"].ToString(),
                    Prioridad = int.Parse(reader["Prioridad"].ToString())
                });
            }

            return lista;
        }
    }
}
