using CapaDatos;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica
{
    public class logProveedor
    {
        // Singleton
        private static readonly logProveedor _instancia = new logProveedor();
        public static logProveedor Instancia { get { return _instancia; } }

        private logProveedor() { }

        // --- Listar todos los proveedores ---
        public List<entProveedor> ListarProveedores()
        {
            return datProveedor.Instancia.ListarProveedores();
        }

        // --- Insertar proveedor ---
        public bool InsertarProveedor(entProveedor p)
        {
            if (string.IsNullOrWhiteSpace(p.RazonSocial))
                throw new ArgumentException("La razón social es obligatoria.");
            if (string.IsNullOrWhiteSpace(p.RUC))
                throw new ArgumentException("El RUC es obligatorio.");
            if (p.FechaRegistro == DateTime.MinValue)
                p.FechaRegistro = DateTime.Now;

            return datProveedor.Instancia.InsertarProveedor(p);
        }

        // --- Editar proveedor ---
        public bool EditarProveedor(entProveedor p)
        {
            if (p.IdProveedor <= 0)
                throw new ArgumentException("El ID del proveedor no es válido.");
            return datProveedor.Instancia.EditarProveedor(p);
        }

        // --- Deshabilitar proveedor ---
        public bool DeshabilitarProveedor(entProveedor p)
        {
            if (p.IdProveedor <= 0)
                throw new ArgumentException("El ID del proveedor no es válido.");
            return datProveedor.Instancia.DeshabilitarProveedor(p);
        }

        // --- Buscar proveedor por RUC o razón social ---
        public List<entProveedor> BuscarProveedor(string texto)
        {
            return datProveedor.Instancia.BuscarProveedor(texto);
        }
    }
}
