using System;
using System.IO;
using System.Windows.Forms;

namespace MiPeso.Data
{
    public static class Database
    {
        public static string DatosFolder => Path.Combine(Application.StartupPath, "Datos");
        public static string DbFile => Path.Combine(DatosFolder, "peso_personas.sqlite");

        public static string ConnectionString
        {
            get
            {
                if (!Directory.Exists(DatosFolder))
                    Directory.CreateDirectory(DatosFolder);

                if (!File.Exists(DbFile))
                    System.Data.SQLite.SQLiteConnection.CreateFile(DbFile);

                return $"Data Source={DbFile};Version=3;";
            }
        }
    }
}