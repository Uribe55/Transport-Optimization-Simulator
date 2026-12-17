using System;
using System.Data;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Npgsql;
using NpgsqlTypes;

namespace PruebasUnitarias
{
    /// <summary>
    /// Pruebas de integración contra la base PostgreSQL de revisión.
    ///
    /// Se ejecutan solo cuando la variable de entorno PG_REVIEW_TESTS vale "1";
    /// en caso contrario quedan como no concluyentes para no romper una
    /// compilación o ejecución sin base de datos.
    ///
    /// La conexión se toma de PGHOST, PGPORT, PGDATABASE, PGUSER y PGPASSWORD,
    /// igual que Datos/Conexion.cs.
    /// </summary>
    [TestClass]
    public class BaseDatosPruebas
    {
        private const string MensajeOmitida =
            "Pruebas de base de datos omitidas: defina PG_REVIEW_TESTS=1 y las variables " +
            "PGHOST, PGPORT, PGDATABASE, PGUSER y PGPASSWORD de la instancia de revisión.";

        private static bool Habilitadas
        {
            get { return Environment.GetEnvironmentVariable("PG_REVIEW_TESTS") == "1"; }
        }

        private static string Variable(string nombre, string porDefecto)
        {
            string valor = Environment.GetEnvironmentVariable(nombre);
            return string.IsNullOrWhiteSpace(valor) ? porDefecto : valor;
        }

        private static NpgsqlConnection Abrir()
        {
            string cadena =
                "Host=" + Variable("PGHOST", "localhost") + ";" +
                "Port=" + Variable("PGPORT", "5432") + ";" +
                "Username=" + Environment.GetEnvironmentVariable("PGUSER") + ";" +
                "Password=" + Environment.GetEnvironmentVariable("PGPASSWORD") + ";" +
                "Database=" + Variable("PGDATABASE", "bd_encomiendas") + ";";

            var conexion = new NpgsqlConnection(cadena);
            conexion.Open();
            return conexion;
        }

        private static T Escalar<T>(NpgsqlConnection conexion, NpgsqlTransaction transaccion, string sql)
        {
            using (var cmd = new NpgsqlCommand(sql, conexion, transaccion))
            {
                object valor = cmd.ExecuteScalar();
                return (T)Convert.ChangeType(valor, typeof(T));
            }
        }

        private static void Ejecutar(NpgsqlConnection conexion, NpgsqlTransaction transaccion, string sql)
        {
            using (var cmd = new NpgsqlCommand(sql, conexion, transaccion))
            {
                cmd.ExecuteNonQuery();
            }
        }

        [TestMethod]
        public void Esquema_ConservaTablasColumnasYRestriccionesDelOriginal()
        {
            if (!Habilitadas)
            {
                Assert.Inconclusive(MensajeOmitida);
            }

            using (var con = Abrir())
            {
                Assert.AreEqual(5, Escalar<int>(con, null,
                    "SELECT count(*) FROM information_schema.tables WHERE table_schema = 'public' " +
                    "AND table_name IN ('tb_cliente','tb_distribuidora','tb_destino','tb_resultados','tb_asignaciones');"),
                    "Deben existir las cinco tablas del esquema original.");

                Assert.AreEqual("boolean", Escalar<string>(con, null,
                    "SELECT data_type FROM information_schema.columns WHERE table_schema = 'public' " +
                    "AND table_name = 'tb_resultados' AND column_name = 'activo';"),
                    "tb_resultados.activo debe ser boolean.");

                Assert.AreEqual("true", Escalar<string>(con, null,
                    "SELECT column_default FROM information_schema.columns WHERE table_schema = 'public' " +
                    "AND table_name = 'tb_resultados' AND column_name = 'activo';"),
                    "tb_resultados.activo debe tener DEFAULT true.");

                Assert.AreEqual(10, Escalar<int>(con, null,
                    "SELECT numeric_precision FROM information_schema.columns WHERE table_schema = 'public' " +
                    "AND table_name = 'tb_asignaciones' AND column_name = 'costo_unitario';"),
                    "costo_unitario debe ser numeric(10,2).");

                Assert.AreEqual(2, Escalar<int>(con, null,
                    "SELECT numeric_scale FROM information_schema.columns WHERE table_schema = 'public' " +
                    "AND table_name = 'tb_asignaciones' AND column_name = 'costo_unitario';"),
                    "costo_unitario debe ser numeric(10,2).");

                Assert.AreEqual(200, Escalar<int>(con, null,
                    "SELECT character_maximum_length FROM information_schema.columns WHERE table_schema = 'public' " +
                    "AND table_name = 'tb_resultados' AND column_name = 'metodo_vogel';"),
                    "metodo_vogel debe ser varchar(200).");

                Assert.AreEqual(5, Escalar<int>(con, null,
                    "SELECT count(*) FROM information_schema.table_constraints WHERE constraint_schema = 'public' " +
                    "AND constraint_type = 'PRIMARY KEY';"),
                    "Deben existir cinco claves primarias.");

                Assert.AreEqual(3, Escalar<int>(con, null,
                    "SELECT count(*) FROM information_schema.table_constraints WHERE constraint_schema = 'public' " +
                    "AND constraint_type = 'FOREIGN KEY' AND table_name = 'tb_asignaciones';"),
                    "tb_asignaciones debe tener tres claves foráneas.");

                Assert.AreEqual(5, Escalar<int>(con, null,
                    "SELECT count(*) FROM information_schema.sequences WHERE sequence_schema = 'public' " +
                    "AND sequence_name IN ('tb_cliente_codigo_clie_seq','tb_distribuidora_codigo_dist_seq'," +
                    "'tb_destino_codigo_dest_seq','tb_resultados_codigo_ejec_seq','tb_asignaciones_codigo_asig_seq');"),
                    "Deben existir las cinco secuencias originales.");
            }
        }

        [TestMethod]
        public void Reporte_PriorizaDistribuidoraNoBaseYDestinoDeUsuario()
        {
            if (!Habilitadas)
            {
                Assert.Inconclusive(MensajeOmitida);
            }

            using (var con = Abrir())
            using (var tx = con.BeginTransaction())
            {
                try
                {
                    // Filas base mínimas (idempotentes dentro de la transacción).
                    Ejecutar(con, tx,
                        "INSERT INTO tb_distribuidora (codigo_dist, nom_dist, ubicacion, codigo_origen, activo) " +
                        "VALUES (1, 'Cochabamba Base', 'Cochabamba', 1, TRUE) ON CONFLICT (codigo_dist) DO NOTHING;");
                    Ejecutar(con, tx,
                        "INSERT INTO tb_destino (codigo_dest, nom_dest, ubicacion, codigo_destino_final, activo) " +
                        "VALUES (4, 'Santa Cruz', 'Santa Cruz', 4, TRUE) ON CONFLICT (codigo_dest) DO NOTHING;");

                    // Distribuidora y destino creados por el usuario.
                    Ejecutar(con, tx,
                        "INSERT INTO tb_distribuidora (codigo_dist, nom_dist, ubicacion, codigo_origen, activo) " +
                        "VALUES (9102, 'Distribuidora Prueba Esquema', 'Cochabamba', 1, TRUE);");
                    Ejecutar(con, tx,
                        "INSERT INTO tb_destino (codigo_dest, nom_dest, ubicacion, codigo_destino_final, activo) " +
                        "VALUES (9102, 'Destino Prueba Esquema', 'Warnes', 4, TRUE);");

                    // Un cliente activo y otro inactivo con el mismo texto.
                    Ejecutar(con, tx,
                        "INSERT INTO tb_cliente (codigo_clie, nombre_clie, apat_clie, amat_clie, fecha_clie, peso, " +
                        "cantidad, codigo_origen, codigo_destino, activo) VALUES " +
                        "(9101, 'Cliente Prueba Esquema', 'Datos', 'Prueba', DATE '2026-01-01', 1.00, 1, 1, 4, TRUE), " +
                        "(9103, 'Cliente Prueba Esquema Inactivo', 'Datos', 'Prueba', DATE '2026-01-01', 1.00, 1, 1, 4, FALSE);");

                    string nomOrigen;
                    string nomDestino;
                    using (var cmd = new NpgsqlCommand(
                        "SELECT nom_origen, nom_dest FROM func_reporte_cliente_filtrado($1,$2,$3,$4,$5) " +
                        "WHERE codigo_clie = 9101;", con, tx))
                    {
                        for (int i = 0; i < 5; i++)
                        {
                            cmd.Parameters.Add(new NpgsqlParameter
                            {
                                NpgsqlDbType = NpgsqlDbType.Varchar,
                                Value = DBNull.Value
                            });
                        }

                        using (var dr = cmd.ExecuteReader())
                        {
                            Assert.IsTrue(dr.Read(), "La función no devolvió el cliente de prueba.");
                            nomOrigen = dr.GetString(0);
                            nomDestino = dr.GetString(1);
                        }
                    }

                    Assert.IsFalse(nomOrigen.IndexOf("Base", StringComparison.OrdinalIgnoreCase) >= 0,
                        "La función debe preferir una distribuidora que no sea Base; devolvió: " + nomOrigen);
                    Assert.AreNotEqual("Santa Cruz", nomDestino,
                        "La función debe preferir un destino con codigo_dest > 6; devolvió: " + nomDestino);

                    // El cliente inactivo no debe aparecer en el reporte.
                    using (var cmd = new NpgsqlCommand(
                        "SELECT count(*) FROM func_reporte_cliente_filtrado($1,$2,$3,$4,$5);", con, tx))
                    {
                        cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = "Prueba Esquema" });
                        for (int i = 0; i < 4; i++)
                        {
                            cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Varchar, Value = DBNull.Value });
                        }

                        Assert.AreEqual(1L, Convert.ToInt64(cmd.ExecuteScalar()),
                            "El reporte debe excluir los clientes inactivos y respetar el filtro de texto.");
                    }
                }
                finally
                {
                    tx.Rollback();
                }
            }
        }
    }
}
