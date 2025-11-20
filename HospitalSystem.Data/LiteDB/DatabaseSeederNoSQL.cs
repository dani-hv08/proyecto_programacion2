using HospitalSystem.Core.ModelsNoSQL;
using LiteDB;
using System;
using System.Collections.Generic;

namespace HospitalSystem.Data.LiteDB
{
    public static class DatabaseSeederNoSQL
    {
        private static readonly Random rnd = new Random();

        public static List<PacienteRelacion> GenerarRelaciones(int cantidad)
        {
            var lista = new List<PacienteRelacion>();

            for (int i = 1; i <= cantidad; i++)
            {
                lista.Add(new PacienteRelacion
                {
                    IdPaciente = $"P{i:D3}",
                    Citas = new List<string> { $"CITA{rnd.Next(1, 40):D3}" },
                    Consultas = new List<string> { $"CONS{rnd.Next(1, 20):D3}" },
                    NotasEspeciales = rnd.Next(0, 3) == 0 ? "Sin anotaciones" : "Alergia leve reportada"
                });
            }

            return lista;
        }

        public static List<LogSistema> GenerarLogs()
        {
            return new List<LogSistema>
            {
                new LogSistema { Id = 1, Accion = "Inicio de sistema", Usuario = "admin", Fecha = DateTime.Now }
            };
        }
    }
}
