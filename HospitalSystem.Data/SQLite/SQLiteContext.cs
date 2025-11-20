using System.Data.SQLite;
using System.IO;

namespace HospitalSystem.Data.SQLite
{
    public class SQLiteContext
    {
        private readonly string _connectionString;

        public SQLiteContext(string databasePath = "hospital.db")
        {
            // crea el archivo si no existe
            if (!File.Exists(databasePath))
                SQLiteConnection.CreateFile(databasePath);

            _connectionString = $"Data Source={databasePath};Version=3;";
        }

        public SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(_connectionString);
        }
    }
}
