using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Xml;
using Microsoft.Reporting.WinForms;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Npgsql;

namespace PruebasUnitarias
{
    /// <summary>
    /// Pruebas de regresión de la revisión manual:
    /// fechas históricas en clientes, formato de fecha del reporte,
    /// retiro de la depuración de matriz y operaciones de
    /// distribuidoras/destinos.
    /// </summary>
    [TestClass]
    public class RevisionPruebas
    {
        private const string MensajeOmitida =
            "Pruebas de base de datos omitidas: defina PG_REVIEW_TESTS=1 y las variables " +
            "PGHOST, PGPORT, PGDATABASE, PGUSER y PGPASSWORD de la instancia de revisión.";

        private static Assembly AppAssembly
        {
            get { return Assembly.Load("WindowsFormsApp1"); }
        }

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

        private static void EjecutarSta(Action accion)
        {
            Exception error = null;
            var hilo = new Thread(delegate ()
            {
                try
                {
                    accion();
                }
                catch (Exception ex)
                {
                    error = ex;
                }
            });
            hilo.SetApartmentState(ApartmentState.STA);
            hilo.Start();
            hilo.Join();

            if (error != null)
            {
                throw new AssertFailedException(error.Message, error);
            }
        }

        private static object CrearTipo(string espacio, string nombre)
        {
            Type tipo = AppAssembly.GetType("WindowsFormsApp1." + espacio + "." + nombre, true);
            ConstructorInfo ctor = tipo.GetConstructor(
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
                null,
                Type.EmptyTypes,
                null);
            Assert.IsNotNull(ctor, "No se encontró el constructor de " + tipo.FullName);
            return ctor.Invoke(null);
        }

        private static void AsignarPropiedad(object objeto, string propiedad, object valor)
        {
            PropertyInfo info = objeto.GetType().GetProperty(propiedad,
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            Assert.IsNotNull(info, "No se encontró la propiedad " + propiedad);
            info.SetValue(objeto, valor);
        }

        private static object Invocar(object objeto, string metodo, params object[] argumentos)
        {
            MethodInfo info = objeto.GetType().GetMethod(metodo,
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            Assert.IsNotNull(info, "No se encontró el método " + metodo);
            return info.Invoke(objeto, argumentos);
        }

        private static int? ConsultarId(string sql, string nombre)
        {
            using (var con = Abrir())
            using (var cmd = new NpgsqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@n", nombre);
                object valor = cmd.ExecuteScalar();
                if (valor == null || valor == DBNull.Value)
                {
                    return null;
                }
                return Convert.ToInt32(valor);
            }
        }

        private static void EjecutarSql(string sql, int id)
        {
            using (var con = Abrir())
            using (var cmd = new NpgsqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        [TestMethod]
        public void Clientes_DateTimePickerAceptaFechasHistoricas()
        {
            EjecutarSta(delegate ()
            {
                string[] tipos = { "UC_TablaUsuario", "Fmr_Principal" };
                foreach (string nombreTipo in tipos)
                {
                    Type tipo = AppAssembly.GetType("WindowsFormsApp1." + nombreTipo, true);
                    object instancia = Activator.CreateInstance(tipo);
                    try
                    {
                        FieldInfo campo = tipo.GetField("Dtp_Fecha",
                            BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
                        Assert.IsNotNull(campo, "No se encontró Dtp_Fecha en " + nombreTipo);

                        object dtp = campo.GetValue(instancia);
                        Type tipoDtp = dtp.GetType();

                        DateTime min = (DateTime)tipoDtp.GetProperty("MinDate").GetValue(dtp, null);
                        DateTime max = (DateTime)tipoDtp.GetProperty("MaxDate").GetValue(dtp, null);
                        Assert.IsTrue(min <= new DateTime(2025, 11, 1),
                            nombreTipo + " debe permitir fechas históricas; MinDate=" + min);
                        Assert.IsTrue(max >= new DateTime(2026, 12, 31),
                            nombreTipo + " debe permitir fechas actuales; MaxDate=" + max);

                        DateTime historica = new DateTime(2025, 11, 1);
                        tipoDtp.GetProperty("Value").SetValue(dtp, historica, null);
                        Assert.AreEqual(historica,
                            (DateTime)tipoDtp.GetProperty("Value").GetValue(dtp, null),
                            nombreTipo + " debe conservar la fecha histórica asignada.");
                    }
                    finally
                    {
                        var disposable = instancia as IDisposable;
                        if (disposable != null)
                        {
                            disposable.Dispose();
                        }
                    }
                }
            });
        }

        [TestMethod]
        public void Reporte_FechaClienteUsaFormatoDdMmYyyyYRenderizaSinHora()
        {
            const string recurso =
                "WindowsFormsApp1.Representacion.Reportes.Rpt_Cliente.rdlc";
            byte[] rdlc = null;
            using (Stream recursoStream = AppAssembly.GetManifestResourceStream(recurso))
            {
                Assert.IsNotNull(recursoStream,
                    "El RDLC debe estar embebido en el ensamblado de la aplicación.");
                using (var ms = new MemoryStream())
                {
                    recursoStream.CopyTo(ms);
                    rdlc = ms.ToArray();
                }
            }

            var doc = new XmlDocument();
            using (var ms = new MemoryStream(rdlc))
            {
                doc.Load(ms);
            }

            XmlNode campoFecha = doc.SelectSingleNode(
                "//*[local-name()='DataSet' and @Name='DataSet1']" +
                "/*[local-name()='Fields']/*[local-name()='Field' and @Name='fecha_clie']");
            Assert.IsNotNull(campoFecha, "DataSet1 debe declarar el campo fecha_clie.");
            XmlNode tipoFecha = campoFecha.SelectSingleNode("*[local-name()='TypeName']");
            Assert.IsNotNull(tipoFecha, "fecha_clie debe declarar su tipo en el RDLC.");
            Assert.AreEqual("System.DateTime", tipoFecha.InnerText.Trim(),
                "fecha_clie debe ser de tipo fecha/hora (System.DateTime).");

            XmlNode textbox = doc.SelectSingleNode(
                "//*[local-name()='Textbox' and @Name='fecha_clie']");
            Assert.IsNotNull(textbox, "El reporte debe tener el cuadro de fecha_clie.");
            XmlNode valor = textbox.SelectSingleNode(".//*[local-name()='Value']");
            Assert.IsNotNull(valor);
            Assert.AreEqual(
                "=Format(Fields!fecha_clie.Value, \"dd/MM/yyyy\")",
                valor.InnerText.Trim(),
                "La expresión debe formatear la fecha como dd/MM/yyyy para quitar la hora.");

            XmlNodeList columnas = doc.SelectNodes(
                "//*[local-name()='TablixColumns']/*[local-name()='TablixColumn']");
            Assert.IsNotNull(columnas);
            Assert.IsTrue(columnas.Count >= 5, "La tabla debe conservar sus columnas.");
            XmlNode anchoFecha = columnas[4].SelectSingleNode("*[local-name()='Width']");
            Assert.IsNotNull(anchoFecha);
            string anchoTexto = anchoFecha.InnerText.Trim().Replace("cm", "");
            double ancho = double.Parse(anchoTexto, CultureInfo.InvariantCulture);
            Assert.IsTrue(ancho >= 2.2,
                "La columna de fecha debe ser lo bastante ancha para no dividir dd/MM/yyyy; ancho=" + ancho);

            var tabla = new DataTable("Listado_clie");
            tabla.Columns.Add("codigo_clie", typeof(int));
            tabla.Columns.Add("nombre_clie", typeof(string));
            tabla.Columns.Add("apat_clie", typeof(string));
            tabla.Columns.Add("amat_clie", typeof(string));
            tabla.Columns.Add("fecha_clie", typeof(DateTime));
            tabla.Columns.Add("peso", typeof(int));
            tabla.Columns.Add("cantidad", typeof(int));
            tabla.Columns.Add("codigo_origen", typeof(int));
            tabla.Columns.Add("nom_origen", typeof(string));
            tabla.Columns.Add("ubicacion_origen", typeof(string));
            tabla.Columns.Add("codigo_destino", typeof(int));
            tabla.Columns.Add("nom_dest", typeof(string));
            tabla.Columns.Add("ubicacion_dest", typeof(string));
            tabla.Rows.Add(
                1, "Carlos", "Demo", "Prueba",
                new DateTime(2025, 11, 1, 14, 35, 22),
                5, 2, 4, "Distribuidora Andina", "Cochabamba",
                7, "Santa Cruz Norte", "Santa Cruz");

            var reporte = new LocalReport();
            using (var ms = new MemoryStream(rdlc))
            using (var lector = new StreamReader(ms, Encoding.UTF8))
            {
                reporte.LoadReportDefinition(lector);
            }
            reporte.DataSources.Add(new ReportDataSource("DataSet1", tabla));

            string mime, encoding, extension;
            string[] streams;
            Warning[] warnings;
            byte[] pdf = reporte.Render(
                "PDF", null, out mime, out encoding, out extension, out streams, out warnings);
            Assert.IsTrue(pdf.Length > 0, "El reporte debe renderizar un PDF no vacío.");
            Assert.AreEqual(0, warnings.Length,
                "El renderizado del reporte no debe producir advertencias.");

            byte[] excel = reporte.Render(
                "EXCELOPENXML", null, out mime, out encoding, out extension, out streams, out warnings);
            Assert.IsTrue(excel.Length > 0, "El reporte debe renderizar a Excel no vacío.");

            using (var ms = new MemoryStream(excel))
            using (var zip = new ZipArchive(ms, ZipArchiveMode.Read))
            {
                ZipArchiveEntry hoja = zip.GetEntry("xl/worksheets/sheet1.xml");
                Assert.IsNotNull(hoja, "El libro renderizado debe contener la hoja de datos.");
                using (var lector = new StreamReader(hoja.Open(), Encoding.UTF8))
                {
                    string contenido = lector.ReadToEnd();
                    StringAssert.Contains(contenido, "01/11/2025",
                        "El valor renderizado debe mostrar la fecha como dd/MM/yyyy.");
                    Assert.IsFalse(contenido.Contains("14:35:22"),
                        "El valor renderizado no debe incluir la hora.");
                }
            }
        }

        [TestMethod]
        public void Resultados_NoExponeBotonDeDepuracionDeMatriz()
        {
            Type tipo = AppAssembly.GetType("WindowsFormsApp1.UC_Resultados", true);
            Assert.IsNull(tipo.GetField("btnMostrarM",
                BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public),
                "El botón de depuración de matriz debe estar retirado.");
            Assert.IsNull(tipo.GetMethod("btnMostrarM_Click",
                BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public),
                "El manejador del mensaje de depuración de matriz debe estar retirado.");
        }

        [TestMethod]
        public void Distribuidoras_OperacionesBasicasFuncionanConEsquemaOriginal()
        {
            if (!Habilitadas)
            {
                Assert.Inconclusive(MensajeOmitida);
            }

            string sufijo = Guid.NewGuid().ToString("N").Substring(0, 8);
            string nombre = "Distribuidora Revision " + sufijo;
            string nombreEditado = "Distribuidora Revision Editada " + sufijo;
            int? id = null;

            try
            {
                object capa = CrearTipo("Datos", "D_Distribuidora");
                object entidad = CrearTipo("Entidades", "E_Distribuidora");
                AsignarPropiedad(entidad, "nom_dist", nombre);
                AsignarPropiedad(entidad, "ubicacion", "Cochabamba");
                AsignarPropiedad(entidad, "codigo_origen", 1);
                AsignarPropiedad(entidad, "activo", true);

                Assert.AreEqual("OK", (string)Invocar(capa, "Guardar", entidad));

                id = ConsultarId(
                    "SELECT codigo_dist FROM tb_distribuidora WHERE nom_dist = @n;", nombre);
                Assert.IsTrue(id.HasValue, "La distribuidora guardada debe existir.");

                var listado = (DataTable)Invocar(capa, "Listar");
                Assert.IsTrue(listado.Select("codigo_dist = " + id.Value).Length == 1,
                    "Listar debe incluir la distribuidora activa creada.");

                var busqueda = (DataTable)Invocar(capa, "Buscar", nombre);
                Assert.AreEqual(1, busqueda.Rows.Count,
                    "Buscar debe encontrar la distribuidora por nombre.");

                AsignarPropiedad(entidad, "codigo_dist", id.Value);
                AsignarPropiedad(entidad, "nom_dist", nombreEditado);
                AsignarPropiedad(entidad, "ubicacion", "Quillacollo");
                AsignarPropiedad(entidad, "codigo_origen", 2);
                Assert.AreEqual("OK", (string)Invocar(capa, "Actualizar", entidad));

                using (var con = Abrir())
                using (var cmd = new NpgsqlCommand(
                    "SELECT nom_dist, ubicacion, codigo_origen FROM tb_distribuidora WHERE codigo_dist = @id;", con))
                {
                    cmd.Parameters.AddWithValue("@id", id.Value);
                    using (var dr = cmd.ExecuteReader())
                    {
                        Assert.IsTrue(dr.Read(), "La distribuidora actualizada debe existir.");
                        Assert.AreEqual(nombreEditado, dr.GetString(0));
                        Assert.AreEqual("Quillacollo", dr.GetString(1));
                        Assert.AreEqual(2, dr.GetInt32(2));
                    }
                }

                Assert.AreEqual("OK", (string)Invocar(capa, "Eliminar", id.Value));
                using (var con = Abrir())
                using (var cmd = new NpgsqlCommand(
                    "SELECT activo FROM tb_distribuidora WHERE codigo_dist = @id;", con))
                {
                    cmd.Parameters.AddWithValue("@id", id.Value);
                    Assert.AreEqual(false, Convert.ToBoolean(cmd.ExecuteScalar()),
                        "Eliminar debe ser una baja lógica.");
                }

                var listadoFinal = (DataTable)Invocar(capa, "Listar");
                Assert.AreEqual(0, listadoFinal.Select("codigo_dist = " + id.Value).Length,
                    "La distribuidora eliminada no debe aparecer en Listar.");
            }
            finally
            {
                if (id.HasValue)
                {
                    EjecutarSql("DELETE FROM tb_distribuidora WHERE codigo_dist = @id;", id.Value);
                }
            }
        }

        [TestMethod]
        public void Destinos_OperacionesBasicasFuncionanConEsquemaOriginal()
        {
            if (!Habilitadas)
            {
                Assert.Inconclusive(MensajeOmitida);
            }

            string sufijo = Guid.NewGuid().ToString("N").Substring(0, 8);
            string nombre = "Destino Revision " + sufijo;
            string nombreEditado = "Destino Revision Editado " + sufijo;
            int? id = null;

            try
            {
                object capa = CrearTipo("Datos", "D_Destino");
                object entidad = CrearTipo("Entidades", "E_Destino");
                AsignarPropiedad(entidad, "nom_dest", nombre);
                AsignarPropiedad(entidad, "ubicacion", "Warnes");
                AsignarPropiedad(entidad, "codigo_destino_final", 4);
                AsignarPropiedad(entidad, "activo", true);

                Assert.AreEqual("OK", (string)Invocar(capa, "Guardar", entidad));

                id = ConsultarId(
                    "SELECT codigo_dest FROM tb_destino WHERE nom_dest = @n;", nombre);
                Assert.IsTrue(id.HasValue, "El destino guardado debe existir.");
                Assert.IsTrue(id.Value > 6,
                    "El destino de usuario debe recibir un código mayor que 6.");

                var listado = (DataTable)Invocar(capa, "Listar");
                Assert.IsTrue(listado.Select("codigo_dest = " + id.Value).Length == 1,
                    "Listar debe incluir el destino activo creado.");

                var busqueda = (DataTable)Invocar(capa, "Buscar", nombre);
                Assert.AreEqual(1, busqueda.Rows.Count,
                    "Buscar debe encontrar el destino por nombre.");

                AsignarPropiedad(entidad, "codigo_dest", id.Value);
                AsignarPropiedad(entidad, "nom_dest", nombreEditado);
                AsignarPropiedad(entidad, "ubicacion", "Montero");
                AsignarPropiedad(entidad, "codigo_destino_final", 5);
                Assert.AreEqual("OK", (string)Invocar(capa, "Actualizar", entidad));

                using (var con = Abrir())
                using (var cmd = new NpgsqlCommand(
                    "SELECT nom_dest, ubicacion, codigo_destino_final FROM tb_destino WHERE codigo_dest = @id;", con))
                {
                    cmd.Parameters.AddWithValue("@id", id.Value);
                    using (var dr = cmd.ExecuteReader())
                    {
                        Assert.IsTrue(dr.Read(), "El destino actualizado debe existir.");
                        Assert.AreEqual(nombreEditado, dr.GetString(0));
                        Assert.AreEqual("Montero", dr.GetString(1));
                        Assert.AreEqual(5, dr.GetInt32(2));
                    }
                }

                Assert.AreEqual("OK", (string)Invocar(capa, "Eliminar", id.Value));
                using (var con = Abrir())
                using (var cmd = new NpgsqlCommand(
                    "SELECT activo FROM tb_destino WHERE codigo_dest = @id;", con))
                {
                    cmd.Parameters.AddWithValue("@id", id.Value);
                    Assert.AreEqual(false, Convert.ToBoolean(cmd.ExecuteScalar()),
                        "Eliminar debe ser una baja lógica.");
                }

                var listadoFinal = (DataTable)Invocar(capa, "Listar");
                Assert.AreEqual(0, listadoFinal.Select("codigo_dest = " + id.Value).Length,
                    "El destino eliminado no debe aparecer en Listar.");
            }
            finally
            {
                if (id.HasValue)
                {
                    EjecutarSql("DELETE FROM tb_destino WHERE codigo_dest = @id;", id.Value);
                }
            }
        }

        [TestMethod]
        public void LimpiarTablas_PreservaAsignacionesYRestauraBases()
        {
            if (!Habilitadas)
            {
                Assert.Inconclusive(MensajeOmitida);
            }

            DataTable distAntes;
            DataTable destAntes;
            DataTable asigAntes;

            using (var con = Abrir())
            {
                distAntes = new DataTable();
                using (var cmd = new NpgsqlCommand(
                    "SELECT codigo_dist, nom_dist, ubicacion, codigo_origen, activo " +
                    "FROM tb_distribuidora ORDER BY codigo_dist;", con))
                using (var dr = cmd.ExecuteReader())
                {
                    distAntes.Load(dr);
                }

                destAntes = new DataTable();
                using (var cmd = new NpgsqlCommand(
                    "SELECT codigo_dest, nom_dest, ubicacion, codigo_destino_final, activo " +
                    "FROM tb_destino ORDER BY codigo_dest;", con))
                using (var dr = cmd.ExecuteReader())
                {
                    destAntes.Load(dr);
                }

                asigAntes = new DataTable();
                using (var cmd = new NpgsqlCommand(
                    "SELECT codigo_asig, codigo_ejec, codigo_dist, codigo_dest, cantidad, costo_unitario " +
                    "FROM tb_asignaciones ORDER BY codigo_asig;", con))
                using (var dr = cmd.ExecuteReader())
                {
                    asigAntes.Load(dr);
                }
            }

            try
            {
                Assert.AreEqual("OK",
                    (string)Invocar(CrearTipo("Datos", "D_Distribuidora"), "LimpiarTabla"));
                Assert.AreEqual("OK",
                    (string)Invocar(CrearTipo("Datos", "D_Destino"), "LimpiarTabla"));

                using (var con = Abrir())
                {
                    // Las asignaciones existentes no deben perderse.
                    Assert.AreEqual(asigAntes.Rows.Count, Convert.ToInt32(
                        new NpgsqlCommand("SELECT count(*) FROM tb_asignaciones;", con).ExecuteScalar()),
                        "La limpieza no debe borrar asignaciones.");
                    Assert.AreEqual(asigAntes.Rows.Count, Convert.ToInt32(
                        new NpgsqlCommand(
                            "SELECT count(*) FROM tb_asignaciones WHERE codigo_dest > 6;", con).ExecuteScalar()),
                        "Las asignaciones a destinos de usuario deben conservarse.");

                    // Las bases quedan activas y las filas de usuario ocultas.
                    Assert.AreEqual(0, Convert.ToInt32(new NpgsqlCommand(
                        "SELECT count(*) FROM tb_distribuidora WHERE activo = true AND codigo_dist NOT IN (1,2,3);",
                        con).ExecuteScalar()),
                        "Las distribuidoras de usuario deben quedar inactivas.");
                    Assert.AreEqual(3, Convert.ToInt32(new NpgsqlCommand(
                        "SELECT count(*) FROM tb_distribuidora WHERE codigo_dist IN (1,2,3) AND activo = true;",
                        con).ExecuteScalar()),
                        "Las tres distribuidoras base deben quedar activas.");

                    Assert.AreEqual(0, Convert.ToInt32(new NpgsqlCommand(
                        "SELECT count(*) FROM tb_destino WHERE activo = true AND codigo_dest > 6;",
                        con).ExecuteScalar()),
                        "Los destinos de usuario deben quedar inactivos.");
                    Assert.AreEqual(3, Convert.ToInt32(new NpgsqlCommand(
                        "SELECT count(*) FROM tb_destino WHERE codigo_dest IN (4,5,6) AND activo = true;",
                        con).ExecuteScalar()),
                        "Los tres destinos base deben quedar activos.");
                }
            }
            finally
            {
                RestaurarFilas("tb_distribuidora", "codigo_dist",
                    new[] { "codigo_dist", "nom_dist", "ubicacion", "codigo_origen", "activo" }, distAntes);
                RestaurarFilas("tb_destino", "codigo_dest",
                    new[] { "codigo_dest", "nom_dest", "ubicacion", "codigo_destino_final", "activo" }, destAntes);
            }
        }

        private static void RestaurarFilas(string tabla, string idColumna, string[] columnas, DataTable filas)
        {
            using (var con = Abrir())
            using (var tx = con.BeginTransaction())
            {
                foreach (DataRow fila in filas.Rows)
                {
                    string update = "UPDATE " + tabla + " SET ";
                    for (int i = 1; i < columnas.Length; i++)
                    {
                        if (i > 1)
                        {
                            update += ", ";
                        }
                        update += columnas[i] + " = @" + columnas[i];
                    }
                    update += " WHERE " + idColumna + " = @id;";

                    using (var cmd = new NpgsqlCommand(update, con, tx))
                    {
                        for (int i = 1; i < columnas.Length; i++)
                        {
                            cmd.Parameters.AddWithValue("@" + columnas[i],
                                fila[columnas[i]] == DBNull.Value ? (object)DBNull.Value : fila[columnas[i]]);
                        }
                        cmd.Parameters.AddWithValue("@id", fila[idColumna]);
                        int afectadas = cmd.ExecuteNonQuery();
                        if (afectadas == 0)
                        {
                            string insert = "INSERT INTO " + tabla + " (" + string.Join(", ", columnas) + ") VALUES (";
                            for (int i = 0; i < columnas.Length; i++)
                            {
                                if (i > 0)
                                {
                                    insert += ", ";
                                }
                                insert += "@" + columnas[i];
                            }
                            insert += ");";

                            using (var cmdInsert = new NpgsqlCommand(insert, con, tx))
                            {
                                for (int i = 0; i < columnas.Length; i++)
                                {
                                    cmdInsert.Parameters.AddWithValue("@" + columnas[i],
                                        fila[columnas[i]] == DBNull.Value ? (object)DBNull.Value : fila[columnas[i]]);
                                }
                                cmdInsert.ExecuteNonQuery();
                            }
                        }
                    }
                }
                tx.Commit();
            }
        }
    }
}
