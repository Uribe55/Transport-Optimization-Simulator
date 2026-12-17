using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsApp1.Entidades;

namespace WindowsFormsApp1.Datos
{
    internal class D_Asignaciones
    {
        // ================================================
        // VALIDADOR GENÉRICO PARA LLAVES FORÁNEAS
        // ================================================
        private bool Existe(string tabla, string columna, int valor)
        {
            using (var con = Conexion.getInstancia().CrearConexion())
            {
                con.Open();
                string sql = $"SELECT 1 FROM {tabla} WHERE {columna} = @v LIMIT 1;";
                using (var cmd = new NpgsqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@v", valor);
                    return cmd.ExecuteScalar() != null;
                }
            }
        }

        // ==========================================================
        // LISTAR ASIGNACIONES (CON JOINs → MÁXIMA UTILIDAD)
        // ==========================================================
        public DataTable Listar()
        {
            DataTable tabla = new DataTable();

            using (var con = Conexion.getInstancia().CrearConexion())
            {
                con.Open();
                string query = @"
                    SELECT 
                        a.codigo_asig,
                        a.cantidad,
                        a.costo_unitario,
                        r.codigo_ejec,
                        d.nom_dist AS distribuidora,
                        t.nom_dest AS destino
                    FROM tb_asignaciones a
                    INNER JOIN tb_resultados   r ON a.codigo_ejec = r.codigo_ejec
                    INNER JOIN tb_distribuidora d ON a.codigo_dist = d.codigo_dist
                    -- ⬇️ AQUÍ EL CAMBIO IMPORTANTE
                    INNER JOIN tb_destino      t ON a.codigo_dest = t.codigo_dest
                    ORDER BY a.codigo_asig;
                ";
                using (var cmd = new NpgsqlCommand(query, con))
                using (var dr = cmd.ExecuteReader())
                {
                    tabla.Load(dr);
                }
            }
            return tabla;
        }

        // ==========================================================
        // INSERTAR ASIGNACIÓN
        // ==========================================================
        public string Guardar(E_Asignaciones a)
        {
            // VALIDAR IDs
            if (!Existe("tb_resultados", "codigo_ejec", a.codigo_ejec))
                return "Error: El código de ejecución no existe.";

            if (!Existe("tb_distribuidora", "codigo_dist", a.codigo_dist))
                return "Error: La distribuidora no existe.";

            // ⬇️ AQUÍ EL CAMBIO IMPORTANTE
            if (!Existe("tb_destino", "codigo_dest", a.codigo_dest))
                return "Error: El destino no existe.";

            try
            {
                using (var con = Conexion.getInstancia().CrearConexion())
                {
                    con.Open();

                    string query = @"
                    INSERT INTO tb_asignaciones 
                        (codigo_ejec, codigo_dist, codigo_dest, cantidad, costo_unitario)
                    VALUES 
                        (@ejec, @dist, @dest, @cant, @costo);";

                    using (var cmd = new NpgsqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ejec", a.codigo_ejec);
                        cmd.Parameters.AddWithValue("@dist", a.codigo_dist);
                        cmd.Parameters.AddWithValue("@dest", a.codigo_dest);
                        cmd.Parameters.AddWithValue("@cant", a.cantidad);
                        cmd.Parameters.AddWithValue("@costo", a.costo_unitario);

                        cmd.ExecuteNonQuery();
                    }
                }

                return "OK";
            }
            catch (Exception ex)
            {
                return "Error al guardar asignación: " + ex.Message;
            }
        }

        // ==========================================================
        // ACTUALIZAR ASIGNACIÓN
        // ==========================================================
        public string Actualizar(E_Asignaciones a)
        {
            if (!Existe("tb_resultados", "codigo_ejec", a.codigo_ejec))
                return "Error: El código de ejecución no existe.";

            if (!Existe("tb_distribuidora", "codigo_dist", a.codigo_dist))
                return "Error: La distribuidora no existe.";

            if (!Existe("tb_destino", "codigo_dest", a.codigo_dest))
                return "Error: El destino no existe.";

            try
            {
                using (var con = Conexion.getInstancia().CrearConexion())
                {
                    con.Open();

                    string query = @"
                    UPDATE tb_asignaciones
                    SET codigo_ejec = @ejec,
                        codigo_dist = @dist,
                        codigo_dest = @dest,
                        cantidad = @cant,
                        costo_unitario = @costo
                    WHERE codigo_asig = @id;";

                    using (var cmd = new NpgsqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@id", a.codigo_asig);
                        cmd.Parameters.AddWithValue("@ejec", a.codigo_ejec);
                        cmd.Parameters.AddWithValue("@dist", a.codigo_dist);
                        cmd.Parameters.AddWithValue("@dest", a.codigo_dest);
                        cmd.Parameters.AddWithValue("@cant", a.cantidad);
                        cmd.Parameters.AddWithValue("@costo", a.costo_unitario);

                        cmd.ExecuteNonQuery();
                    }
                }

                return "OK";
            }
            catch (Exception ex)
            {
                return "Error al actualizar asignación: " + ex.Message;
            }
        }

        // ==========================================================
        // ELIMINAR ASIGNACIÓN
        // ==========================================================
        public string Eliminar(int codigo_asig)
        {
            try
            {
                using (var con = Conexion.getInstancia().CrearConexion())
                {
                    con.Open();

                    string query = "DELETE FROM tb_asignaciones WHERE codigo_asig = @id;";

                    using (var cmd = new NpgsqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@id", codigo_asig);
                        cmd.ExecuteNonQuery();
                    }
                }

                return "OK";
            }
            catch (Exception ex)
            {
                return "Error al eliminar asignación: " + ex.Message;
            }
        }
    }
}
