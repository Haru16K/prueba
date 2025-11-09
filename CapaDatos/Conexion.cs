using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CapaDatos
{
    public class Conexion
    {
        private static readonly Conexion _instancia = new Conexion();
        public static Conexion Instancia { get { return _instancia; } }
        private Conexion() { }

        public SqlConnection Conectar()
        {
            // Conexión a LocalDB con autenticación de Windows
            SqlConnection cn = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=FarmaciaSANET;Integrated Security=True");
            return cn;
        }

        public void ProbarConexion()
        {
            SqlConnection cn = Conectar();
            try
            {
                cn.Open();
                MessageBox.Show("✅ Conexión exitosa a la base de datos.", "Conexión SQL", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error al conectar:\n" + ex.Message, "Conexión SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (cn.State == System.Data.ConnectionState.Open)
                    cn.Close();
            }
        }
    }
}
