using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1.Datos
{
    internal class Conexion
    {
        private string BasedeDatos;
        private string Servidor;
        private string Puerto;
        private string Usuario;
        private string Clave;
        private static Conexion Con = null;
        public Conexion()
        {
            // Los datos de conexión se leen de variables de entorno para no
            // almacenar credenciales en el código fuente.
            this.BasedeDatos = LeerVariable("PGDATABASE", "bd_encomiendas");
            this.Servidor = LeerVariable("PGHOST", "localhost");
            this.Puerto = LeerVariable("PGPORT", "5432");
            this.Usuario = Environment.GetEnvironmentVariable("PGUSER");
            this.Clave = Environment.GetEnvironmentVariable("PGPASSWORD");

            if (string.IsNullOrWhiteSpace(this.Usuario) || string.IsNullOrWhiteSpace(this.Clave))
            {
                throw new InvalidOperationException(
                    "Configure las variables de entorno PGUSER y PGPASSWORD antes de usar la base de datos. " +
                    "Consulte el README y config/env.example.ps1.");
            }
        }

        private static string LeerVariable(string nombre, string valorPorDefecto)
        {
            string valor = Environment.GetEnvironmentVariable(nombre);
            return string.IsNullOrWhiteSpace(valor) ? valorPorDefecto : valor;
        }

        public NpgsqlConnection CrearConexion()
        {
            try
            {
                string cadena =
                    $"Host={Servidor};Port={Puerto};Username={Usuario};Password={Clave};Database={BasedeDatos};";

                return new NpgsqlConnection(cadena);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al crear la conexión: " + ex.Message);
            }
        }
        public static Conexion getInstancia()
        {
            if (Con == null)
            {
                Con = new Conexion();
            }
            return Con;
        }
    }
}
