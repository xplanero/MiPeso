using System;
using System.IO;
using System.Data.SQLite;
using System.Windows.Forms;

namespace MiPeso
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            string basePath = Application.StartupPath;
            string datosFolder = Path.Combine(basePath, "Datos");

            if (!Directory.Exists(datosFolder))
                Directory.CreateDirectory(datosFolder);

            string rutaBaseDatos = Path.Combine(datosFolder, "peso_personas.sqlite");
            if (!File.Exists(rutaBaseDatos))
                SQLiteConnection.CreateFile(rutaBaseDatos);

            using (SQLiteConnection conexion = new SQLiteConnection($"Data Source={rutaBaseDatos};Version=3;"))
            {
                conexion.Open();

                using (var pragma = new SQLiteCommand("PRAGMA foreign_keys = ON;", conexion))
                    pragma.ExecuteNonQuery();

                string sqlPersonas = @"
CREATE TABLE IF NOT EXISTS personas (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    nombre TEXT NOT NULL,
    primer_apellido TEXT NOT NULL,
    segundo_apellido TEXT,
    tipo_documento TEXT NOT NULL,
    documento TEXT NOT NULL,
    fecha_nacimiento DATE NOT NULL,
    altura REAL NOT NULL,
    direccion TEXT,
    codigo_postal TEXT,
    ciudad TEXT,
    provincia TEXT,
    pais TEXT,
    telefono TEXT
);";
                using (SQLiteCommand comando = new SQLiteCommand(sqlPersonas, conexion))
                    comando.ExecuteNonQuery();

                string sqlPesos = @"
CREATE TABLE IF NOT EXISTS pesos (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    fecha DATE NOT NULL,
    persona_id INTEGER NOT NULL,
    peso REAL NOT NULL,
    imc REAL NOT NULL,
    grasa_corporal REAL NOT NULL,
    perdida_grasa REAL NOT NULL,
    grasa_subcutanea REAL NOT NULL,
    grasa_visceral REAL NOT NULL,
    agua_corporal REAL NOT NULL,
    musculo_esqueletico REAL NOT NULL,
    masa_muscular REAL NOT NULL,
    masa_esqueletica REAL NOT NULL,
    proteina REAL NOT NULL,
    bmr REAL NOT NULL,
    edad_corporal REAL NOT NULL,
    FOREIGN KEY(persona_id) REFERENCES personas(id) ON DELETE CASCADE
);";
                using (SQLiteCommand comando2 = new SQLiteCommand(sqlPesos, conexion))
                    comando2.ExecuteNonQuery();
            }

            // Arrancar directamente Personas para verificar interfaz
            Application.Run(new Formularios.Personas());
        }
    }
}