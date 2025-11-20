using HospitalSystem.Data.SQLite;
using HospitalSystem.Core.Models;
using System.Collections.Generic;

namespace HospitalSystem.Data
{
    public static class DatabaseRunner
    {
        public static void EjecutarCargaInicial()
        {
            var context = new SQLiteContext("hospital.db");
            SQLiteInitializer.Initialize(context);

            var repoPaciente = new PacienteRepositorySQL(context);
            var repoMedico = new MedicoRepositorySQL(context);
            var repoCita = new CitaRepositorySQL(context);
            var repoConsulta = new ConsultaRepositorySQL(context);


            // ===== 1. Pacientes =====
            var pacientes = DatabaseSeeder.GenerarPacientes(50);
            foreach (var p in pacientes)
                repoPaciente.Add(p);


            // ===== 2. Médicos =====
            var medicos = DatabaseSeeder.GenerarMedicos(30);
            foreach (var m in medicos)
                repoMedico.Insert(m);


            // ===== 3. Citas =====
            var citas = DatabaseSeeder.GenerarCitas(40, 50, 30);
            foreach (var c in citas)
                repoCita.Insert(c);


            // ===== 4. Consultas =====
            var consultas = DatabaseSeeder.GenerarConsultas(20, 50, 30);
            foreach (var c in consultas)
                repoConsulta.Insert(c);
        }
    }
}
