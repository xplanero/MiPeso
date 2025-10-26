using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Globalization;
using System.Linq;
using MiPeso.Models;

namespace MiPeso.Data
{
    public class PesoRepository
    {
        public IEnumerable<Peso> GetAll(long? personaId = null)
        {
            var lista = new List<Peso>();
            using var conn = new SQLiteConnection(Database.ConnectionString);
            conn.Open();

            string sql = @"SELECT id, fecha, persona_id, peso, imc, grasa_corporal, perdida_grasa,
                                  grasa_subcutanea, grasa_visceral, agua_corporal, musculo_esqueletico,
                                  masa_muscular, masa_esqueletica, proteina, bmr, edad_corporal
                           FROM pesos";

            if (personaId.HasValue)
                sql += " WHERE persona_id = @pid";

            sql += " ORDER BY fecha DESC;";

            using var cmd = new SQLiteCommand(sql, conn);
            if (personaId.HasValue)
                cmd.Parameters.AddWithValue("@pid", personaId.Value);

            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                lista.Add(ReadPeso(rdr));
            }

            return lista;
        }

        public Peso? GetById(long id)
        {
            using var conn = new SQLiteConnection(Database.ConnectionString);
            conn.Open();
            using var cmd = new SQLiteCommand("SELECT * FROM pesos WHERE id = @id;", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var rdr = cmd.ExecuteReader();
            if (rdr.Read()) return ReadPeso(rdr);
            return null;
        }

        public long Create(Peso p)
        {
            using var conn = new SQLiteConnection(Database.ConnectionString);
            conn.Open();
            using var tran = conn.BeginTransaction();
            using var cmd = new SQLiteCommand(conn)
            {
                CommandText = @"
INSERT INTO pesos (fecha, persona_id, peso, imc, grasa_corporal, perdida_grasa,
                   grasa_subcutanea, grasa_visceral, agua_corporal, musculo_esqueletico,
                   masa_muscular, masa_esqueletica, proteina, bmr, edad_corporal)
VALUES (@fecha, @persona_id, @peso, @imc, @grasa_corporal, @perdida_grasa,
        @grasa_subcutanea, @grasa_visceral, @agua_corporal, @musculo_esqueletico,
        @masa_muscular, @masa_esqueletica, @proteina, @bmr, @edad_corporal);
SELECT last_insert_rowid();"
            };

            AddParameters(cmd, p);
            cmd.Transaction = tran;
            var result = cmd.ExecuteScalar();
            tran.Commit();
            return Convert.ToInt64(result);
        }

        public void Update(Peso p)
        {
            using var conn = new SQLiteConnection(Database.ConnectionString);
            conn.Open();
            using var tran = conn.BeginTransaction();
            using var cmd = new SQLiteCommand(conn)
            {
                CommandText = @"
UPDATE pesos SET
    fecha = @fecha,
    persona_id = @persona_id,
    peso = @peso,
    imc = @imc,
    grasa_corporal = @grasa_corporal,
    perdida_grasa = @perdida_grasa,
    grasa_subcutanea = @grasa_subcutanea,
    grasa_visceral = @grasa_visceral,
    agua_corporal = @agua_corporal,
    musculo_esqueletico = @musculo_esqueletico,
    masa_muscular = @masa_muscular,
    masa_esqueletica = @masa_esqueletica,
    proteina = @proteina,
    bmr = @bmr,
    edad_corporal = @edad_corporal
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
            using var cmd = new SQLiteCommand("DELETE FROM pesos WHERE id = @id;", conn, tran);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            tran.Commit();
        }

        private static Peso ReadPeso(IDataRecord r)
        {
            // Parse fecha robustly (DB may store as TEXT in different formats or as a DateTime)
            DateTime fecha;
            var fechaObj = r["fecha"];
            if (fechaObj is DateTime dt)
            {
                fecha = dt;
            }
            else
            {
                var s = Convert.ToString(fechaObj) ?? string.Empty;
                if (string.IsNullOrWhiteSpace(s))
                {
                    fecha = DateTime.MinValue;
                }
                else
                {
                    // Try ISO exact, then common patterns with invariant and current culture
                    if (!DateTime.TryParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out fecha)
                        && !DateTime.TryParseExact(s, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out fecha)
                        && !DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.AssumeLocal, out fecha)
                        && !DateTime.TryParse(s, CultureInfo.CurrentCulture, DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.AssumeLocal, out fecha))
                    {
                        // Last resort: Try a generic parse (may still fail, then set MinValue)
                        if (!DateTime.TryParse(s, out fecha))
                            fecha = DateTime.MinValue;
                    }
                }
            }

            return new Peso
            {
                Id = Convert.ToInt64(r["id"]),
                Fecha = fecha,
                PersonaId = Convert.ToInt64(r["persona_id"]),
                PesoKg = r["peso"] == DBNull.Value ? 0 : Convert.ToDouble(r["peso"]),
                Imc = r["imc"] == DBNull.Value ? 0 : Convert.ToDouble(r["imc"]),
                GrasaCorporal = r["grasa_corporal"] == DBNull.Value ? 0 : Convert.ToDouble(r["grasa_corporal"]),
                PerdidaGrasa = r["perdida_grasa"] == DBNull.Value ? 0 : Convert.ToDouble(r["perdida_grasa"]),
                GrasaSubcutanea = r["grasa_subcutanea"] == DBNull.Value ? 0 : Convert.ToDouble(r["grasa_subcutanea"]),
                GrasaVisceral = r["grasa_visceral"] == DBNull.Value ? 0 : Convert.ToDouble(r["grasa_visceral"]),
                AguaCorporal = r["agua_corporal"] == DBNull.Value ? 0 : Convert.ToDouble(r["agua_corporal"]),
                MusculoEsqueletico = r["musculo_esqueletico"] == DBNull.Value ? 0 : Convert.ToDouble(r["musculo_esqueletico"]),
                MasaMuscular = r["masa_muscular"] == DBNull.Value ? 0 : Convert.ToDouble(r["masa_muscular"]),
                MasaEsqueletica = r["masa_esqueletica"] == DBNull.Value ? 0 : Convert.ToDouble(r["masa_esqueletica"]),
                Proteina = r["proteina"] == DBNull.Value ? 0 : Convert.ToDouble(r["proteina"]),
                Bmr = r["bmr"] == DBNull.Value ? 0 : Convert.ToDouble(r["bmr"]),
                EdadCorporal = r["edad_corporal"] == DBNull.Value ? 0 : Convert.ToDouble(r["edad_corporal"])
            };
        }

        private static void AddParameters(SQLiteCommand cmd, Peso p)
        {
            cmd.Parameters.AddWithValue("@fecha", p.Fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            cmd.Parameters.AddWithValue("@persona_id", p.PersonaId);
            cmd.Parameters.AddWithValue("@peso", p.PesoKg);
            cmd.Parameters.AddWithValue("@imc", p.Imc);
            cmd.Parameters.AddWithValue("@grasa_corporal", p.GrasaCorporal);
            cmd.Parameters.AddWithValue("@perdida_grasa", p.PerdidaGrasa);
            cmd.Parameters.AddWithValue("@grasa_subcutanea", p.GrasaSubcutanea);
            cmd.Parameters.AddWithValue("@grasa_visceral", p.GrasaVisceral);
            cmd.Parameters.AddWithValue("@agua_corporal", p.AguaCorporal);
            cmd.Parameters.AddWithValue("@musculo_esqueletico", p.MusculoEsqueletico);
            cmd.Parameters.AddWithValue("@masa_muscular", p.MasaMuscular);
            cmd.Parameters.AddWithValue("@masa_esqueletica", p.MasaEsqueletica);
            cmd.Parameters.AddWithValue("@proteina", p.Proteina);
            cmd.Parameters.AddWithValue("@bmr", p.Bmr);
            cmd.Parameters.AddWithValue("@edad_corporal", p.EdadCorporal);
        }
    }
}