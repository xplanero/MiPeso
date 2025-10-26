using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Globalization;
using System.Linq;
using System.Text;
using MiPeso.Models;

namespace MiPeso.Data
{
    public class PersonaRepository
    {
        public IEnumerable<Persona> GetAll(string? filtro = null)
        {
            var lista = new List<Persona>();
            using var conn = new SQLiteConnection(Database.ConnectionString);
            conn.Open();

            string sql = @"SELECT id, nombre, primer_apellido, segundo_apellido, tipo_documento, documento,
                                  fecha_nacimiento, altura, direccion, codigo_postal, ciudad, provincia, pais, telefono
                           FROM personas";

            using var cmd = new SQLiteCommand(sql, conn);
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                lista.Add(ReadPersona(rdr));
            }

            if (string.IsNullOrWhiteSpace(filtro))
                return lista;

            // Normalizar filtro (sin acentos, minúsculas)
            var nf = NormalizeForSearch(filtro);

            // Filtrar en memoria comparando campos relevantes
            var resultado = lista.Where(p =>
                NormalizeForSearch(p.Nombre).Contains(nf)
                || NormalizeForSearch(p.PrimerApellido).Contains(nf)
                || NormalizeForSearch(p.SegundoApellido ?? string.Empty).Contains(nf)
                || NormalizeForSearch(p.Documento).Contains(nf)
                || NormalizeForSearch(p.Ciudad ?? string.Empty).Contains(nf)
                || NormalizeForSearch(p.Provincia ?? string.Empty).Contains(nf)
                || NormalizeForSearch(p.Telefono ?? string.Empty).Contains(nf)
            ).ToList();

            return resultado;
        }

        public Persona? GetById(long id)
        {
            using var conn = new SQLiteConnection(Database.ConnectionString);
            conn.Open();
            using var cmd = new SQLiteCommand("SELECT * FROM personas WHERE id = @id;", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var rdr = cmd.ExecuteReader();
            if (rdr.Read()) return ReadPersona(rdr);
            return null;
        }

        public long Create(Persona p)
        {
            using var conn = new SQLiteConnection(Database.ConnectionString);
            conn.Open();
            using var tran = conn.BeginTransaction();
            using var cmd = new SQLiteCommand(conn)
            {
                CommandText = @"
INSERT INTO personas (nombre, primer_apellido, segundo_apellido, tipo_documento, documento, fecha_nacimiento, altura, direccion, codigo_postal, ciudad, provincia, pais, telefono)
VALUES (@nombre, @primer_apellido, @segundo_apellido, @tipo_documento, @documento, @fecha_nacimiento, @altura, @direccion, @codigo_postal, @ciudad, @provincia, @pais, @telefono);
SELECT last_insert_rowid();"
            };

            AddParameters(cmd, p);
            cmd.Transaction = tran;
            var result = cmd.ExecuteScalar();
            tran.Commit();
            return Convert.ToInt64(result);
        }

        public void Update(Persona p)
        {
            using var conn = new SQLiteConnection(Database.ConnectionString);
            conn.Open();
            using var tran = conn.BeginTransaction();
            using var cmd = new SQLiteCommand(conn)
            {
                CommandText = @"
UPDATE personas SET
    nombre = @nombre,
    primer_apellido = @primer_apellido,
    segundo_apellido = @segundo_apellido,
    tipo_documento = @tipo_documento,
    documento = @documento,
    fecha_nacimiento = @fecha_nacimiento,
    altura = @altura,
    direccion = @direccion,
    codigo_postal = @codigo_postal,
    ciudad = @ciudad,
    provincia = @provincia,
    pais = @pais,
    telefono = @telefono
WHERE id = @id;"
            };
            AddParameters(cmd, p);
            cmd.Parameters.AddWithValue("@id", p.Id);
            cmd.Transaction = tran;
            cmd.ExecuteNonQuery();
            tran.Commit();
        }

        public void Delete(long id)
        {
            using var conn = new SQLiteConnection(Database.ConnectionString);
            conn.Open();
            using var tran = conn.BeginTransaction();
            using var cmd = new SQLiteCommand("DELETE FROM personas WHERE id = @id;", conn, tran);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            tran.Commit();
        }

        public int CountAll()
        {
            using var conn = new SQLiteConnection(Database.ConnectionString);
            conn.Open();
            using var cmd = new SQLiteCommand("SELECT COUNT(*) FROM personas;", conn);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public int CountFiltered(string? filtro)
        {
            using var conn = new SQLiteConnection(Database.ConnectionString);
            conn.Open();

            if (string.IsNullOrWhiteSpace(filtro))
                return CountAll();

            string sql = @"SELECT COUNT(*) FROM personas
                   WHERE nombre LIKE @f COLLATE NOCASE
                      OR primer_apellido LIKE @f COLLATE NOCASE
                      OR segundo_apellido LIKE @f COLLATE NOCASE
                      OR documento LIKE @f COLLATE NOCASE
                      OR ciudad LIKE @f COLLATE NOCASE
                      OR provincia LIKE @f COLLATE NOCASE
                      OR telefono LIKE @f COLLATE NOCASE;";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@f", $"%{filtro}%");
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        // Helpers
        private static Persona ReadPersona(IDataRecord r)
        {
            return new Persona
            {
                Id = Convert.ToInt64(r["id"]),
                Nombre = Convert.ToString(r["nombre"]) ?? string.Empty,
                PrimerApellido = Convert.ToString(r["primer_apellido"]) ?? string.Empty,
                SegundoApellido = r["segundo_apellido"] == DBNull.Value ? null : Convert.ToString(r["segundo_apellido"]),
                TipoDocumento = Convert.ToString(r["tipo_documento"]) ?? string.Empty,
                Documento = Convert.ToString(r["documento"]) ?? string.Empty,
                FechaNacimiento = DateTime.Parse(Convert.ToString(r["fecha_nacimiento"]) ?? DateTime.MinValue.ToString()),
                Altura = r["altura"] == DBNull.Value ? 0 : Convert.ToDouble(r["altura"]),
                Direccion = r["direccion"] == DBNull.Value ? null : Convert.ToString(r["direccion"]),
                CodigoPostal = r["codigo_postal"] == DBNull.Value ? null : Convert.ToString(r["codigo_postal"]),
                Ciudad = r["ciudad"] == DBNull.Value ? null : Convert.ToString(r["ciudad"]),
                Provincia = r["provincia"] == DBNull.Value ? null : Convert.ToString(r["provincia"]),
                Pais = r["pais"] == DBNull.Value ? null : Convert.ToString(r["pais"]),
                Telefono = r["telefono"] == DBNull.Value ? null : Convert.ToString(r["telefono"])
            };
        }

        private static void AddParameters(SQLiteCommand cmd, Persona p)
        {
            cmd.Parameters.AddWithValue("@nombre", p.Nombre);
            cmd.Parameters.AddWithValue("@primer_apellido", p.PrimerApellido);
            cmd.Parameters.AddWithValue("@segundo_apellido", (object?)p.SegundoApellido ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@tipo_documento", p.TipoDocumento);
            cmd.Parameters.AddWithValue("@documento", p.Documento);
            cmd.Parameters.AddWithValue("@fecha_nacimiento", p.FechaNacimiento.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@altura", p.Altura);
            cmd.Parameters.AddWithValue("@direccion", (object?)p.Direccion ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@codigo_postal", (object?)p.CodigoPostal ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ciudad", (object?)p.Ciudad ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@provincia", (object?)p.Provincia ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@pais", (object?)p.Pais ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@telefono", (object?)p.Telefono ?? DBNull.Value);
        }

        // Utility para comparación insensible a acentos y case
        private static string NormalizeForSearch(string? s)
        {
            if (string.IsNullOrEmpty(s)) return string.Empty;
            var normalized = s.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (var ch in normalized)
            {
                var uc = CharUnicodeInfo.GetUnicodeCategory(ch);
                if (uc != UnicodeCategory.NonSpacingMark)
                    sb.Append(ch);
            }
            // vuelve a FormC y a minúsculas invariante
            return sb.ToString().Normalize(NormalizationForm.FormC).ToLowerInvariant();
        }
    }
}