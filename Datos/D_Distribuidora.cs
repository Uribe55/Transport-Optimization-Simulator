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
    internal class D_Distribuidora
    {
        // LISTAR
        public DataTable Listar()
        {
            DataTable tabla = new DataTable();
            using (var con = Conexion.getInstancia().CrearConexion())
            {
                con.Open();
                string query = @"
                        SELECT codigo_dist, nom_dist, ubicacion, codigo_origen, activo
                        FROM tb_distribuidora
                        WHERE activo = true
                        AND nom_dist NOT IN ('Cochabamba Base', 'La Paz Base', 'Tarija Base')
                        ORDER BY codigo_dist;
                    ";

                using (var cmd = new NpgsqlCommand(query, con))
                using (var dr = cmd.ExecuteReader())
                {
                    tabla.Load(dr);
                }
            }
            return tabla;
        }


        // GUARDAR
        public string Guardar(E_Distribuidora d)
        {
            try
            {
                using (var con = Conexion.getInstancia().CrearConexion())
                {
                    con.Open();
                    string query = @"
                            INSERT INTO tb_distribuidora (nom_dist, ubicacion, codigo_origen, activo)
                            VALUES (@nom, @ubi, @cod, @act);";

                    using (var cmd = new NpgsqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@nom", d.nom_dist ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@ubi", d.ubicacion ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@cod", d.codigo_origen);
                        cmd.Parameters.AddWithValue("@act", d.activo);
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

        // ACTUALIZAR
        public string Actualizar(E_Distribuidora d)
        {
            try
            {
                using (var con = Conexion.getInstancia().CrearConexion())
                {
                    con.Open();
                    string query = @"
                            UPDATE tb_distribuidora
                            SET nom_dist = @nom,
                                ubicacion = @ubi,
                                codigo_origen = @cod,
                                activo = @act
                            WHERE codigo_dist = @id;";

                    using (var cmd = new NpgsqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@id", d.codigo_dist);
                        cmd.Parameters.AddWithValue("@nom", d.nom_dist ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@ubi", d.ubicacion ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@cod", d.codigo_origen);
                        cmd.Parameters.AddWithValue("@act", d.activo);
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

        // ELIMINAR
        public string Eliminar(int id)
        {
            try
            {
                using (var con = Conexion.getInstancia().CrearConexion())
                {
                    con.Open();
                    string query = "UPDATE tb_distribuidora SET activo = false WHERE codigo_dist = @id;";

                    using (var cmd = new NpgsqlCommand(query, con))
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

        // BUSCAR
        public DataTable Buscar(string texto)
        {
            DataTable tabla = new DataTable();

            using (var con = Conexion.getInstancia().CrearConexion())
            {
                con.Open();
                string query = @"SELECT * FROM tb_distribuidora 
                                     WHERE nom_dist ILIKE @t AND activo = true;";

                using (var cmd = new NpgsqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@t", "%" + texto + "%");
                    using (var dr = cmd.ExecuteReader())
                    {
                        tabla.Load(dr);
                    }
                }
            }
            return tabla;
        }

        // LIMPIAR
        public string LimpiarTabla()
        {
            try
            {
                using (var con = Conexion.getInstancia().CrearConexion())
                {
                    con.Open();

                    // Limpieza lógica: no se usa TRUNCATE ... CASCADE porque
                    // borraría también las asignaciones que referencian a las
                    // distribuidoras. Se ocultan las filas de usuario y se
                    // restauran las tres bases.
                    string desactivar = @"
                            UPDATE tb_distribuidora
                            SET activo = false
                            WHERE codigo_dist NOT IN (1, 2, 3);";
                    new NpgsqlCommand(desactivar, con).ExecuteNonQuery();

                    string insert = @"
                            INSERT INTO tb_distribuidora (codigo_dist, nom_dist, ubicacion, codigo_origen, activo) VALUES
                            (1, 'Cochabamba Base', 'Cochabamba', 1, true),
                            (2, 'La Paz Base', 'La Paz', 2, true),
                            (3, 'Tarija Base', 'Tarija', 3, true)
                            ON CONFLICT (codigo_dist) DO UPDATE SET
                                nom_dist = EXCLUDED.nom_dist,
                                ubicacion = EXCLUDED.ubicacion,
                                codigo_origen = EXCLUDED.codigo_origen,
                                activo = true;";

                    new NpgsqlCommand(insert, con).ExecuteNonQuery();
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
