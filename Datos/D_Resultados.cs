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
    internal class D_Resultados
    {
        // ===========================
        // VALIDAR EXISTENCIA POR ID
        // ===========================
        public bool Existe(int codigo)
        {
            using (var con = Conexion.getInstancia().CrearConexion())
            {
                con.Open();
                string sql = "SELECT 1 FROM tb_resultados WHERE codigo_ejec=@id LIMIT 1;";
                using (var cmd = new NpgsqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", codigo);
                    return cmd.ExecuteScalar() != null;
                }
            }
        }

        // ===========================
        // LISTAR RESULTADOS
        // ===========================
        public DataTable Listar()
        {
            DataTable tabla = new DataTable();

            using (var con = Conexion.getInstancia().CrearConexion())
            {
                con.Open();
                string query = @"
                SELECT codigo_ejec, metodo_vogel, metodo_eno
                FROM tb_resultados
                ORDER BY codigo_ejec;";

                using (var cmd = new NpgsqlCommand(query, con))
                using (var dr = cmd.ExecuteReader())
                {
                    tabla.Load(dr);
                }
            }

            return tabla;
        }

        // ===========================
        // GUARDAR
        // ===========================
        public string Guardar(E_Resultado r)
        {
            try
            {
                using (var con = Conexion.getInstancia().CrearConexion())
                {
                    con.Open();

                    string sql = @"
                    INSERT INTO tb_resultados (metodo_vogel, metodo_eno)
                    VALUES (@v, @e);";

                    using (var cmd = new NpgsqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@v",
                            r.metodo_vogel == null ? (object)DBNull.Value : r.metodo_vogel);

                        cmd.Parameters.AddWithValue("@e",
                            r.metodo_eno == null ? (object)DBNull.Value : r.metodo_eno);

                        cmd.ExecuteNonQuery();
                    }
                }
                return "OK";
            }
            catch (Exception ex)
            {
                return "Error al guardar resultado: " + ex.Message;
            }
        }

        // ===========================
        // ACTUALIZAR
        // ===========================
        public string Actualizar(E_Resultado r)
        {
            try
            {
                using (var con = Conexion.getInstancia().CrearConexion())
                {
                    con.Open();

                    string sql = @"
                    UPDATE tb_resultados SET
                        metodo_vogel=@v,
                        metodo_eno=@e
                    WHERE codigo_ejec=@id;";

                    using (var cmd = new NpgsqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@id", r.codigo_ejec);

                        cmd.Parameters.AddWithValue("@v",
                            r.metodo_vogel == null ? (object)DBNull.Value : r.metodo_vogel);

                        cmd.Parameters.AddWithValue("@e",
                            r.metodo_eno == null ? (object)DBNull.Value : r.metodo_eno);

                        cmd.ExecuteNonQuery();
                    }
                }
                return "OK";
            }
            catch (Exception ex)
            {
                return "Error al actualizar resultado: " + ex.Message;
            }
        }

        // ===========================
        // ELIMINAR
        // ===========================
        public string Eliminar(int codigo_ejec)
        {
            try
            {
                using (var con = Conexion.getInstancia().CrearConexion())
                {
                    con.Open();

                    string sql = "DELETE FROM tb_resultados WHERE codigo_ejec=@id;";

                    using (var cmd = new NpgsqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@id", codigo_ejec);
                        cmd.ExecuteNonQuery();
                    }
                }
                return "OK";
            }
            catch (Exception ex)
            {
                return "Error al eliminar resultado: " + ex.Message;
            }
        }

        // ===========================
        // BUSCAR
        // ===========================
        public DataTable Buscar(string texto)
        {
            DataTable tabla = new DataTable();

            using (var con = Conexion.getInstancia().CrearConexion())
            {
                con.Open();

                string query = @"
                SELECT *
                FROM tb_resultados
                WHERE metodo_vogel ILIKE @t
                   OR metodo_eno ILIKE @t
                ORDER BY codigo_ejec;";

                using (var cmd = new NpgsqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@t", "%" + texto + "%");

                    using (var dr = cmd.ExecuteReader())
                        tabla.Load(dr);
                }
            }

            return tabla;
        }

        // ===========================
        // OBTENER POR ID
        // ===========================
        public E_Resultado ObtenerPorID(int id)
        {
            using (var con = Conexion.getInstancia().CrearConexion())
            {
                con.Open();
                string sql = @"
                SELECT codigo_ejec, metodo_vogel, metodo_eno
                FROM tb_resultados
                WHERE codigo_ejec=@id;";

                using (var cmd = new NpgsqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    using (var dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            E_Resultado result = new E_Resultado();
                            result.codigo_ejec = dr.GetInt32(0);

                            result.metodo_vogel = dr.IsDBNull(1) ? "" : dr.GetString(1);
                            result.metodo_eno = dr.IsDBNull(2) ? "" : dr.GetString(2);

                            return result;
                        }
                    }
                }
            }
            return null;
        }
    }
}
