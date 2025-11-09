using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class datProducto
    {
        // Singleton
        private static readonly datProducto _instancia = new datProducto();
        public static datProducto Instancia { get { return _instancia; } }

        // --- Listar productos ---
        public List<entProducto> ListarProductos()
        {
            SqlCommand cmd = null;
            List<entProducto> lista = new List<entProducto>();
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("spListarProductos", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    entProducto p = new entProducto();
                    p.IdProducto = Convert.ToInt32(dr["IdProducto"]);
                    p.Codigo = dr["Codigo"].ToString();
                    p.Nombre = dr["Nombre"].ToString();
                    p.Descripcion = dr["Descripcion"].ToString();
                    p.Categoria = dr["Categoria"].ToString();
                    p.ProveedorId = Convert.ToInt32(dr["ProveedorId"]);
                    p.PrecioCompra = Convert.ToDecimal(dr["PrecioCompra"]);
                    p.PrecioVenta = Convert.ToDecimal(dr["PrecioVenta"]);
                    p.Stock = Convert.ToInt32(dr["Stock"]);
                    p.Lote = dr["Lote"].ToString();
                    p.FechaVencimiento = dr["FechaVencimiento"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(dr["FechaVencimiento"]);
                    p.UnidadMedida = dr["UnidadMedida"].ToString();
                    p.Estado = Convert.ToBoolean(dr["Estado"]);
                    p.FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]);

                    lista.Add(p);
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            finally { cmd.Connection.Close(); }

            return lista;
        }

        // --- Insertar producto ---
        public bool InsertarProducto(entProducto p)
        {
            SqlCommand cmd = null;
            bool inserta = false;
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("spInsertarProducto", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Codigo", p.Codigo);
                cmd.Parameters.AddWithValue("@Nombre", p.Nombre);
                cmd.Parameters.AddWithValue("@Descripcion", p.Descripcion);
                cmd.Parameters.AddWithValue("@Categoria", p.Categoria);
                cmd.Parameters.AddWithValue("@ProveedorId", p.ProveedorId);
                cmd.Parameters.AddWithValue("@PrecioCompra", p.PrecioCompra);
                cmd.Parameters.AddWithValue("@PrecioVenta", p.PrecioVenta);
                cmd.Parameters.AddWithValue("@Stock", p.Stock);
                cmd.Parameters.AddWithValue("@Lote", string.IsNullOrEmpty(p.Lote) ? DBNull.Value : (object)p.Lote);
                cmd.Parameters.AddWithValue("@FechaVencimiento", p.FechaVencimiento == DateTime.MinValue ? DBNull.Value : (object)p.FechaVencimiento);
                cmd.Parameters.AddWithValue("@UnidadMedida", p.UnidadMedida);
                cmd.Parameters.AddWithValue("@Estado", p.Estado);
                cmd.Parameters.AddWithValue("@FechaRegistro", p.FechaRegistro);

                cn.Open();
                int i = cmd.ExecuteNonQuery();
                if (i > 0) inserta = true;
            }
            catch (Exception e)
            {
                throw e;
            }
            finally { cmd.Connection.Close(); }

            return inserta;
        }

        // --- Editar producto ---
        public bool EditarProducto(entProducto p)
        {
            SqlCommand cmd = null;
            bool edita = false;
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("spEditarProducto", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@IdProducto", p.IdProducto);
                cmd.Parameters.AddWithValue("@Codigo", p.Codigo);
                cmd.Parameters.AddWithValue("@Nombre", p.Nombre);
                cmd.Parameters.AddWithValue("@Descripcion", p.Descripcion);
                cmd.Parameters.AddWithValue("@Categoria", p.Categoria);
                cmd.Parameters.AddWithValue("@ProveedorId", p.ProveedorId);
                cmd.Parameters.AddWithValue("@PrecioCompra", p.PrecioCompra);
                cmd.Parameters.AddWithValue("@PrecioVenta", p.PrecioVenta);
                cmd.Parameters.AddWithValue("@Stock", p.Stock);
                cmd.Parameters.AddWithValue("@Lote", string.IsNullOrEmpty(p.Lote) ? DBNull.Value : (object)p.Lote);
                cmd.Parameters.AddWithValue("@FechaVencimiento", p.FechaVencimiento == DateTime.MinValue ? DBNull.Value : (object)p.FechaVencimiento);
                cmd.Parameters.AddWithValue("@UnidadMedida", p.UnidadMedida);
                cmd.Parameters.AddWithValue("@Estado", p.Estado);
                cmd.Parameters.AddWithValue("@FechaRegistro", p.FechaRegistro);

                cn.Open();
                int i = cmd.ExecuteNonQuery();
                if (i > 0) edita = true;
            }
            catch (Exception e)
            {
                throw e;
            }
            finally { cmd.Connection.Close(); }

            return edita;
        }

        // --- Deshabilitar producto ---
        public bool DeshabilitarProducto(int idProducto)
        {
            SqlCommand cmd = null;
            bool deshabilita = false;
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("spDeshabilitarProducto", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@IdProducto", idProducto);
                cmd.Parameters.AddWithValue("@Estado", false);

                cn.Open();
                int i = cmd.ExecuteNonQuery();
                if (i > 0) deshabilita = true;
            }
            catch (Exception e)
            {
                throw e;
            }
            finally { cmd.Connection.Close(); }

            return deshabilita;
        }

        // --- Buscar producto por nombre o código ---
        public List<entProducto> BuscarProducto(string texto)
        {
            SqlCommand cmd = null;
            SqlDataReader dr = null;
            List<entProducto> lista = new List<entProducto>();

            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("spBuscarProducto", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@texto", texto);

                cn.Open();
                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    entProducto p = new entProducto();
                    p.IdProducto = Convert.ToInt32(dr["IdProducto"]);
                    p.Codigo = dr["Codigo"].ToString();
                    p.Nombre = dr["Nombre"].ToString();
                    p.Descripcion = dr["Descripcion"].ToString();
                    p.Categoria = dr["Categoria"].ToString();
                    p.ProveedorId = Convert.ToInt32(dr["ProveedorId"]);
                    p.PrecioCompra = Convert.ToDecimal(dr["PrecioCompra"]);
                    p.PrecioVenta = Convert.ToDecimal(dr["PrecioVenta"]);
                    p.Stock = Convert.ToInt32(dr["Stock"]);
                    p.Lote = dr["Lote"].ToString();
                    p.FechaVencimiento = dr["FechaVencimiento"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(dr["FechaVencimiento"]);
                    p.UnidadMedida = dr["UnidadMedida"].ToString();
                    p.Estado = Convert.ToBoolean(dr["Estado"]);
                    p.FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]);

                    lista.Add(p);
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            finally { cmd.Connection.Close(); }

            return lista;
        }
    }
}
