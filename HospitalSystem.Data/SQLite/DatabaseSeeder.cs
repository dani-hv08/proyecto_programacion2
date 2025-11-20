using HospitalSystem.Core.Models;
using System;
using System.Collections.Generic;

namespace HospitalSystem.Data.SQLite
{
    public static class DatabaseSeeder
    {
        private static readonly Random rnd = new Random();

        public static List<Paciente> GenerarPacientes(int cantidad)
        {
            var nombres = new[] { "Juan", "Ana", "Pedro", "Luisa", "Carlos", "Maria", "David", "Sofia", "Esteban", "Carolina" };
            var apellidos = new[] { "Gomez", "Rojas", "Torres", "Pérez", "Ramírez", "Martínez", "Ochoa", "Suarez", "Mora", "Vargas" };

            List<Paciente> lista = new List<Paciente>();

            for (int i = 1; i <= cantidad; i++)
            {
                lista.Add(new Paciente
                {
                    IdPaciente = $"P{i:D3}",
                    Nombre = nombres[rnd.Next(nombres.Length)],
                    Apellido = apellidos[rnd.Next(apellidos.Length)],
                    FechaNacimiento = RandomFecha(1970, 2018),
                    Telefono = "3" + rnd.Next(100000000, 999999999).ToString(),
                    Direccion = "Calle " + rnd.Next(1, 80),
                });
            }

            return lista;
        }


        public static List<Medico> GenerarMedicos(int cantidad)
        {
            var nombres = new[] { "Dr. Juan Lopez", "Dra. Ana Ruiz", "Dr. Pedro Mora", "Dra. Luisa Diaz",
                                  "Dr. Carlos Suarez", "Dra. Maria Vargas" };

            var especialidades = new[] { "General", "Pediatría", "Cardiología", "Dermatología", "Neurología", "Ginecología" };

            List<Medico> lista = new List<Medico>();

            for (int i = 1; i <= cantidad; i++)
            {
                lista.Add(new Medico
                {
                    IdMedico = $"M{i:D3}",
                    Nombre = nombres[rnd.Next(nombres.Length)],
                    Especialidad = especialidades[rnd.Next(especialidades.Length)],
                    Telefono = "3" + rnd.Next(100000000, 999999999).ToString()
                });
            }

            return lista;
        }


        public static List<Cita> GenerarCitas(int cantidad, int totalPacientes, int totalMedicos)
        {
            var tipos = new[] { "Normal", "Emergencia" };

            List<Cita> lista = new List<Cita>();

            for (int i = 1; i <= cantidad; i++)
            {
                lista.Add(new Cita
                {
                    IdCita = $"CITA{i:D3}",
                    IdPaciente = $"P{rnd.Next(1, totalPacientes):D3}",
                    IdMedico = $"M{rnd.Next(1, totalMedicos):D3}",
                    Fecha = DateTime.Now.AddDays(-rnd.Next(0, 200)),
                    Tipo = tipos[rnd.Next(tipos.Length)],
                    Prioridad = rnd.Next(1, 5)
                });
            }

            return lista;
        }


        public static List<Consulta> GenerarConsultas(int cantidad, int totalPacientes, int totalMedicos)
        {
            var diagnosticos = new[] { "Dolor muscular", "Resfriado", "Alergia", "Control", "Infección bacteriana" };
            var tratamientos = new[] { "Acetaminofen", "Ibuprofeno", "Reposo", "Antibiótico", "Hidratación" };

            List<Consulta> lista = new List<Consulta>();

            for (int i = 1; i <= cantidad; i++)
            {
                lista.Add(new Consulta
                {
                    IdConsulta = $"CONS{i:D3}",
                    IdPaciente = $"P{rnd.Next(1, totalPacientes):D3}",
                    IdMedico = $"M{rnd.Next(1, totalMedicos):D3}",
                    Fecha = DateTime.Now.AddDays(-rnd.Next(0, 200)),
                    Diagnostico = diagnosticos[rnd.Next(diagnosticos.Length)],
                    Tratamiento = tratamientos[rnd.Next(tratamientos.Length)],
                    Notas = "Sin observaciones."
                });
            }

            return lista;
        }


        private static DateTime RandomFecha(int desde, int hasta)
        {
            int year = rnd.Next(desde, hasta);
            int month = rnd.Next(1, 13);
            int day = rnd.Next(1, 28);
            return new DateTime(year, month, day);
        }
    }
}
