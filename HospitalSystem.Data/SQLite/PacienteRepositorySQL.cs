using System;
using System.Collections.Generic;
using System.Data.SQLite;
using HospitalSystem.Core.Models;

namespace HospitalSystem.Data.SQLite
{
    public class PacienteRepositorySQL
    {
        private readonly SQLiteContext _context;

        public PacienteRepositorySQL(SQLiteContext context)
        {
            _context = context;
        }

        // =====================================================
        // INSERTAR PACIENTE
        // =====================================================
        public void Add(Paciente paciente)
        {
            using var conn = _context.GetConnection();
            conn.Open();

            string sql = @"
INSERT INTO Pacientes
(IdPaciente, Nombre, Apellidos, FechaNacimiento, Telefono, Direccion)
VALUES (@id, @nom, @ape, @fec, @tel, @dir);";

            using var cmd = new SQLiteCommand(sql, conn);

            cmd.Parameters.AddWithValue("@id", paciente.IdPaciente);
            cmd.Parameters.AddWithValue("@nom", paciente.Nombre);
            cmd.Parameters.AddWithValue("@ape", paciente.Apellido);
            cmd.Parameters.AddWithValue("@fec", paciente.FechaNacimiento.ToString("yyyy-MM-dd"));  // <= IMPORTANTE
            cmd.Parameters.AddWithValue("@tel", paciente.Telefono);
            cmd.Parameters.AddWithValue("@dir", paciente.Direccion);
            

            cmd.ExecuteNonQuery();
        }

        // =====================================================
        // ACTUALIZAR PACIENTE
        // =====================================================
        public void Update(Paciente paciente)
        {
            using var conn = _context.GetConnection();
            conn.Open();

            string sql = @"UPDATE Pacientes
                   SET Nombre=@nom,
                       Apellidos=@ape,
                       FechaNacimiento=@fec,
                       Telefono=@tel,
                       Direccion=@dir
                   WHERE IdPaciente=@id;";

            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@nom", paciente.Nombre);
            cmd.Parameters.AddWithValue("@ape", paciente.Apellido);
            cmd.Parameters.AddWithValue("@fec", paciente.FechaNacimiento.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@tel", paciente.Telefono);
            cmd.Parameters.AddWithValue("@dir", paciente.Direccion);
            cmd.Parameters.AddWithValue("@id", paciente.IdPaciente);

            cmd.ExecuteNonQuery();
        }



        // =====================================================
        // ELIMINAR PACIENTE
        // =====================================================
        public void Delete(string idPaciente)
        {
            using var conn = _context.GetConnection();
            conn.Open();

            string sql = "DELETE FROM Pacientes WHERE IdPaciente = @id";

            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", idPaciente);

            cmd.ExecuteNonQuery();
        }

        // =====================================================
        // OBTENER PACIENTE POR ID
        // =====================================================
        public Paciente GetById(string id)
        {
            using var conn = _context.GetConnection();
            conn.Open();

            string sql = "SELECT * FROM Pacientes WHERE IdPaciente = @id";

            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);

            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return Map(reader);
            }

            return null;
        }

        // =====================================================
        // LISTAR TODOS LOS PACIENTES
        // =====================================================
        public List<Paciente> GetAll()
        {
            List<Paciente> lista = new();

            using var conn = _context.GetConnection();
            conn.Open();

            string sql = "SELECT * FROM Pacientes ORDER BY Nombre ASC;";

            using var cmd = new SQLiteCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(Map(reader));
            }

            return lista;
        }

        // =====================================================
        // MAPEO (Reader → Paciente)
        // =====================================================
        private Paciente Map(SQLiteDataReader reader)
        {
            return new Paciente
            {
                IdPaciente = reader["IdPaciente"].ToString(),
                Nombre = reader["Nombre"].ToString(),
                Apellido = reader["Apellidos"].ToString(),
                FechaNacimiento = DateTime.Parse(reader["FechaNacimiento"].ToString()),
                Telefono = reader["Telefono"].ToString(),
                Direccion = reader["Direccion"].ToString()
            };
        }
    }
}
