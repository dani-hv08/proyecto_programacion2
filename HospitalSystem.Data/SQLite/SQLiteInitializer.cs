using System.Data.SQLite;

namespace HospitalSystem.Data.SQLite
{
    public static class SQLiteInitializer
    {
        public static void Initialize(SQLiteContext context)
        {
            using var conn = context.GetConnection();
            conn.Open();

            // ==========================
            // TABLA PACIENTES
            // ==========================
            string sqlPacientes = @"
CREATE TABLE IF NOT EXISTS Pacientes (
    IdPaciente TEXT PRIMARY KEY,
    Nombre TEXT,
    Apellidos TEXT,
    FechaNacimiento TEXT,
    Telefono TEXT,
    Direccion TEXT,
    Diagnostico TEXT
);";

            // ==========================
            // TABLA MEDICOS
            // ==========================
            string sqlMedicos = @"
CREATE TABLE IF NOT EXISTS Medicos (
    IdMedico TEXT PRIMARY KEY,
    Nombre TEXT,
    Especialidad TEXT,
    Telefono TEXT
);";

            // ==========================
            // TABLA CITAS  (CORREGIDA)
            // ==========================
            string sqlCitas = @"
CREATE TABLE IF NOT EXISTS Citas (
    IdCita TEXT PRIMARY KEY,
    Fecha TEXT,
    Tipo TEXT,
    Prioridad INTEGER,
    IdPaciente TEXT,
    IdMedico TEXT,
    FOREIGN KEY(IdPaciente) REFERENCES Pacientes(IdPaciente),
    FOREIGN KEY(IdMedico) REFERENCES Medicos(IdMedico)
);";

            // ==========================
            // TABLA CONSULTAS (CORREGIDA)
            // ==========================
            string sqlConsultas = @"
CREATE TABLE IF NOT EXISTS Consultas (
    IdConsulta TEXT PRIMARY KEY,
    Fecha TEXT,
    Motivo TEXT,
    Diagnostico TEXT,
    Notas TEXT,
    Tratamiento TEXT,
    IdPaciente TEXT,
    IdMedico TEXT,
    FOREIGN KEY(IdPaciente) REFERENCES Pacientes(IdPaciente),
    FOREIGN KEY(IdMedico) REFERENCES Medicos(IdMedico)
);";
            /*INSERT OR REPLACE INTO Consultas
                (IdConsulta, IdPaciente, IdMedico, Fecha, Diagnostico, Tratamiento, Notas)
                VALUES (@id, @pac, @med, @fec, @diag, @trat, @not);";*/

            Ejecutar(sqlPacientes, conn);
            Ejecutar(sqlMedicos, conn);
            Ejecutar(sqlCitas, conn);
            Ejecutar(sqlConsultas, conn);
        }

        private static void Ejecutar(string sql, SQLiteConnection conn)
        {
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.ExecuteNonQuery();
        }
    }
}
