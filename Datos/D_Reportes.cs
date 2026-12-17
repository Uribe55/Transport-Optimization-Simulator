using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1.Datos
{
    internal class D_Reportes
    {
        public DataTable ListarReporte(
            string filtroCliente,
            string nomOrigen,
            string ubiOrigen,
            string nomDest,
            string ubiDest)
        {
            DataTable tabla = new DataTable();

            using (var con = Conexion.getInstancia().CrearConexion())
            {
                con.Open();

                string sql = @"
                    SELECT *
                    FROM func_reporte_cliente_filtrado(
                        @texto,
                        @nomOri,
                        @ubiOri,
                        @nomDest,
                        @ubiDest
                    );";

                using (var cmd = new NpgsqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@texto",
                        string.IsNullOrWhiteSpace(filtroCliente)
                            ? (object)DBNull.Value
                            : filtroCliente);

                    cmd.Parameters.AddWithValue("@nomOri",
                        string.IsNullOrWhiteSpace(nomOrigen)
                            ? (object)DBNull.Value
                            : nomOrigen);

                    cmd.Parameters.AddWithValue("@ubiOri",
                        string.IsNullOrWhiteSpace(ubiOrigen)
                            ? (object)DBNull.Value
                            : ubiOrigen);

                    cmd.Parameters.AddWithValue("@nomDest",
                        string.IsNullOrWhiteSpace(nomDest)
                            ? (object)DBNull.Value
                            : nomDest);

                    cmd.Parameters.AddWithValue("@ubiDest",
                        string.IsNullOrWhiteSpace(ubiDest)
                            ? (object)DBNull.Value
                            : ubiDest);

                    using (var dr = cmd.ExecuteReader())
                    {
                        tabla.Load(dr);
                    }
                }
            }

            return tabla;
        }
    }
}
