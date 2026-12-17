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
    internal class D_Cliente
    {
        // Los formularios manejan origenes fijos 1-3 (Cochabamba, La Paz, Tarija)
        // y destinos fijos 4-6 (Santa Cruz, Sucre, Oruro).
        internal static bool ValidarOrigen(int id)
        {
            return id >= 1 && id <= 3;
        }

        internal static bool ValidarDestino(int id)
        {
            return id >= 4 && id <= 6;
        }

        public DataTable Listar()
        {
            DataTable tabla = new DataTable();
            using (var con = Conexion.getInstancia().CrearConexion())
            {
                con.Open();
                string query = @"
                SELECT codigo_clie, nombre_clie, apat_clie, amat_clie,
                       fecha_clie, peso, cantidad,
                       codigo_origen, codigo_destino, activo
                FROM tb_cliente
                WHERE activo = true
                ORDER BY codigo_clie;";
                using (var cmd = new NpgsqlCommand(query, con))
                using (var dr = cmd.ExecuteReader())
                {
                    tabla.Load(dr);
                }
            }
            return tabla;
        }

        public string Guardar(E_Cliente c)
        {
            try
            {
                if (!ValidarOrigen(c.codigo_origen)) return "Origen inválido.";
                if (!ValidarDestino(c.codigo_destino)) return "Destino inválido.";

                using (var con = Conexion.getInstancia().CrearConexion())
                {
                    con.Open();
                    string query = @"
                    INSERT INTO tb_cliente
                        (nombre_clie, apat_clie, amat_clie, fecha_clie,
                         peso, cantidad, codigo_origen, codigo_destino, activo)
                    VALUES
                        (@n, @ap, @am, @f, @p, @c, @o, @d, true);";

                    using (var cmd = new NpgsqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@n", c.nombre_clie);
                        cmd.Parameters.AddWithValue("@ap", c.apat_clie);
                        cmd.Parameters.AddWithValue("@am", c.amat_clie);
                        cmd.Parameters.AddWithValue("@f", c.fecha_clie);
                        cmd.Parameters.AddWithValue("@p", c.peso);
                        cmd.Parameters.AddWithValue("@c", c.cantidad);
                        cmd.Parameters.AddWithValue("@o", c.codigo_origen);
                        cmd.Parameters.AddWithValue("@d", c.codigo_destino);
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
        public DataTable Buscar(string val)
        {
            DataTable tabla = new DataTable();

            using (var con = Conexion.getInstancia().CrearConexion())
            {
                con.Open();

                string q = @"
            SELECT *
            FROM tb_cliente
            WHERE activo=true
              AND (
                    nombre_clie ILIKE @v OR
                    apat_clie ILIKE @v OR
                    CAST(codigo_clie AS TEXT) LIKE @v
                  );";

                using (var cmd = new NpgsqlCommand(q, con))
                {
                    cmd.Parameters.AddWithValue("@v", "%" + val + "%");

                    using (var dr = cmd.ExecuteReader())
                    {
                        tabla.Load(dr);
                    }
                }
            }

            return tabla;
        }
        public string Actualizar(E_Cliente c)
        {
            try
            {
                if (!ValidarOrigen(c.codigo_origen)) return "Origen inválido.";
                if (!ValidarDestino(c.codigo_destino)) return "Destino inválido.";

                using (var con = Conexion.getInstancia().CrearConexion())
                {
                    con.Open();
                    string query = @"
                    UPDATE tb_cliente SET
                        nombre_clie=@n, apat_clie=@ap, amat_clie=@am,
                        fecha_clie=@f, peso=@p, cantidad=@c,
                        codigo_origen=@o, codigo_destino=@d
                    WHERE codigo_clie=@id;";

                    using (var cmd = new NpgsqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@id", c.codigo_clie);
                        cmd.Parameters.AddWithValue("@n", c.nombre_clie);
                        cmd.Parameters.AddWithValue("@ap", c.apat_clie);
                        cmd.Parameters.AddWithValue("@am", c.amat_clie);
                        cmd.Parameters.AddWithValue("@f", c.fecha_clie);
                        cmd.Parameters.AddWithValue("@p", c.peso);
                        cmd.Parameters.AddWithValue("@c", c.cantidad);
                        cmd.Parameters.AddWithValue("@o", c.codigo_origen);
                        cmd.Parameters.AddWithValue("@d", c.codigo_destino);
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

        public string Eliminar(int id)
        {
            try
            {
                using (var con = Conexion.getInstancia().CrearConexion())
                {
                    con.Open();
                    string query = "UPDATE tb_cliente SET activo=false WHERE codigo_clie=@id;";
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

        public string LimpiarTabla()
        {
            try
            {
                using (var con = Conexion.getInstancia().CrearConexion())
                {
                    con.Open();
                    new NpgsqlCommand("DELETE FROM tb_cliente;", con).ExecuteNonQuery();
                    new NpgsqlCommand("ALTER SEQUENCE tb_cliente_codigo_clie_seq RESTART WITH 1;", con).ExecuteNonQuery();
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
