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
    public class datProveedor
    {
        // Singleton
        private static readonly datProveedor _instancia = new datProveedor();
        public static datProveedor Instancia { get { return _instancia; } }

        // --- Listar todos los proveedores ---
        public List<entProveedor> ListarProveedores()
        {
            SqlCommand cmd = null;
            List<entProveedor> lista = new List<entProveedor>();
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("spListarProveedores", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    entProveedor p = new entProveedor();
                    p.IdProveedor = Convert.ToInt32(dr["IdProveedor"]);
                    p.RazonSocial = dr["RazonSocial"].ToString();
                    p.RUC = dr["RUC"].ToString();
                    p.Direccion = dr["Direccion"].ToString();
                    p.Telefono = dr["Telefono"].ToString();
                    p.Ciudad = dr["Ciudad"].ToString();
                    p.FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]);
                    p.Estado = Convert.ToBoolean(dr["Estado"]);
                    lista.Add(p);
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            finally
            {
                cmd.Connection.Close();
            }

            return lista;
        }

        // --- Insertar proveedor ---
        public bool InsertarProveedor(entProveedor p)
        {
            SqlCommand cmd = null;
            bool inserta = false;
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("spInsertarProveedor", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@RazonSocial", p.RazonSocial);
                cmd.Parameters.AddWithValue("@RUC", p.RUC);
                cmd.Parameters.AddWithValue("@Direccion", p.Direccion);
                cmd.Parameters.AddWithValue("@Telefono", p.Telefono);
                cmd.Parameters.AddWithValue("@Ciudad", p.Ciudad);
                cmd.Parameters.AddWithValue("@FechaRegistro", p.FechaRegistro);
                cmd.Parameters.AddWithValue("@Estado", p.Estado);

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

        // --- Editar proveedor ---
        public bool EditarProveedor(entProveedor p)
        {
            SqlCommand cmd = null;
            bool edita = false;
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("spEditarProveedor", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdProveedor", p.IdProveedor);
                cmd.Parameters.AddWithValue("@RazonSocial", p.RazonSocial);
                cmd.Parameters.AddWithValue("@RUC", p.RUC);
                cmd.Parameters.AddWithValue("@Direccion", p.Direccion);
                cmd.Parameters.AddWithValue("@Telefono", p.Telefono);
                cmd.Parameters.AddWithValue("@Ciudad", p.Ciudad);
                cmd.Parameters.AddWithValue("@FechaRegistro", p.FechaRegistro);
                cmd.Parameters.AddWithValue("@Estado", p.Estado);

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

        // --- Deshabilitar proveedor ---
        public bool DeshabilitarProveedor(entProveedor p)
        {
            SqlCommand cmd = null;
            bool deshabilita = false;
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("spDeshabilitarProveedor", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdProveedor", p.IdProveedor);
                cmd.Parameters.AddWithValue("@Estado", p.Estado);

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

        // --- Buscar proveedor por RUC o razón social ---
        public List<entProveedor> BuscarProveedor(string texto)
        {
            SqlCommand cmd = null;
            SqlDataReader dr = null;
            List<entProveedor> lista = new List<entProveedor>();
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("spBuscarProveedor", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@texto", texto);
                cn.Open();
                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    entProveedor p = new entProveedor();
                    p.IdProveedor = Convert.ToInt32(dr["IdProveedor"]);
                    p.RazonSocial = dr["RazonSocial"].ToString();
                    p.RUC = dr["RUC"].ToString();
                    p.Direccion = dr["Direccion"].ToString();
                    p.Telefono = dr["Telefono"].ToString();
                    p.Ciudad = dr["Ciudad"].ToString();
                    p.FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]);
                    p.Estado = Convert.ToBoolean(dr["Estado"]);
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
