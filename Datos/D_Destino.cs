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
    internal class D_Destino
    {
        // ============================
        // LISTAR DESTINOS
        // ============================
        public DataTable Listar()
        {
            DataTable tabla = new DataTable();
            using (var con = Conexion.getInstancia().CrearConexion())
            {
                con.Open();
                string query = @"
                    SELECT codigo_dest, nom_dest, ubicacion, codigo_destino_final, activo
                    FROM tb_destino
                    WHERE activo = true
                    AND codigo_dest > 6
                    ORDER BY codigo_dest;
                ";

                using (var cmd = new NpgsqlCommand(query, con))
                using (var dr = cmd.ExecuteReader())
                    tabla.Load(dr);
            }
            return tabla;
        }

        // ============================
        // GUARDAR
        // ============================
        public string Guardar(E_Destino d)
        {
            try
            {
                using (var con = Conexion.getInstancia().CrearConexion())
                {
                    con.Open();

                    string sql = @"
                        INSERT INTO tb_destino
                        (nom_dest, ubicacion, codigo_destino_final, activo)
                        VALUES (@n, @u, @f, @a);";

                    using (var cmd = new NpgsqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@n", d.nom_dest);
                        cmd.Parameters.AddWithValue("@u", d.ubicacion);
                        cmd.Parameters.AddWithValue("@f", d.codigo_destino_final);
                        cmd.Parameters.AddWithValue("@a", d.activo);
                        cmd.ExecuteNonQuery();
                    }
                }
                return "OK";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        // ============================
        // ACTUALIZAR
        // ============================
        public string Actualizar(E_Destino d)
        {
            try
            {
                using (var con = Conexion.getInstancia().CrearConexion())
                {
                    con.Open();

                    string sql = @"
                        UPDATE tb_destino SET
                            nom_dest=@n,
                            ubicacion=@u,
                            codigo_destino_final=@f,
                            activo=@a
                        WHERE codigo_dest=@id;";

                    using (var cmd = new NpgsqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@id", d.codigo_dest);
                        cmd.Parameters.AddWithValue("@n", d.nom_dest);
                        cmd.Parameters.AddWithValue("@u", d.ubicacion);
                        cmd.Parameters.AddWithValue("@f", d.codigo_destino_final);
                        cmd.Parameters.AddWithValue("@a", d.activo);
                        cmd.ExecuteNonQuery();
                    }
                }

                return "OK";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        // ============================
        // ELIMINAR (LÓGICO)
        // ============================
        public string Eliminar(int id)
        {
            try
            {
                using (var con = Conexion.getInstancia().CrearConexion())
                {
                    con.Open();
                    string sql = "UPDATE tb_destino SET activo=false WHERE codigo_dest=@id;";
                    using (var cmd = new NpgsqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                return "OK";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        // ============================
        // BUSCAR
        // ============================
        public DataTable Buscar(string texto)
        {
            DataTable tabla = new DataTable();

            using (var con = Conexion.getInstancia().CrearConexion())
            {
                con.Open();
                string query = @"
                    SELECT codigo_dest, nom_dest, ubicacion, codigo_destino_final, activo
                    FROM tb_destino
                    WHERE activo = true
                    AND codigo_dest > 6
                    AND nom_dest ILIKE @t;
                ";

                using (var cmd = new NpgsqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@t", "%" + texto + "%");
                    using (var dr = cmd.ExecuteReader())
                        tabla.Load(dr);
                }
            }
            return tabla;
        }

        // ============================
        // LIMPIAR TABLA
        // ============================
        public string LimpiarTabla()
        {
            try
            {
                using (var con = Conexion.getInstancia().CrearConexion())
                {
                    con.Open();

                    // Limpieza lógica: los destinos de usuario pueden estar
                    // referenciados por tb_asignaciones, por lo que no se
                    // eliminan físicamente. Se ocultan y se restauran las bases.
                    string desactivar = @"
                            UPDATE tb_destino
                            SET activo = false
                            WHERE codigo_dest > 6;";
                    new NpgsqlCommand(desactivar, con).ExecuteNonQuery();

                    string insertBases = @"
                        INSERT INTO tb_destino (codigo_dest, nom_dest, ubicacion, codigo_destino_final, activo)
                        VALUES
                        (4, 'Santa Cruz', 'Santa Cruz', 4, true),
                        (5, 'Sucre', 'Sucre', 5, true),
                        (6, 'Oruro', 'Oruro', 6, true)
                        ON CONFLICT (codigo_dest) DO UPDATE SET
                            nom_dest = EXCLUDED.nom_dest,
                            ubicacion = EXCLUDED.ubicacion,
                            codigo_destino_final = EXCLUDED.codigo_destino_final,
                            activo = true;
            ";
                    new NpgsqlCommand(insertBases, con).ExecuteNonQuery();
                }

                return "OK";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
