using CapaDatos;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica
{
    public class logProducto
    {
        // Singleton
        private static readonly logProducto _instancia = new logProducto();
        public static logProducto Instancia { get { return _instancia; } }

        // --- Listar productos ---
        public List<entProducto> ListarProductos()
        {
            return datProducto.Instancia.ListarProductos();
        }

        // --- Insertar producto ---
        public bool InsertarProducto(entProducto p)
        {
            if (string.IsNullOrWhiteSpace(p.Nombre) || string.IsNullOrWhiteSpace(p.Codigo))
                throw new Exception("El producto debe tener un nombre y un código.");

            if (p.PrecioCompra < 0 || p.PrecioVenta < 0)
                throw new Exception("Los precios no pueden ser negativos.");

            if (p.Stock < 0)
                throw new Exception("El stock no puede ser negativo.");

            return datProducto.Instancia.InsertarProducto(p);
        }

        // --- Editar producto ---
        public bool EditarProducto(entProducto p)
        {
            if (p.IdProducto <= 0)
                throw new Exception("Debe seleccionar un producto válido para editar.");

            return datProducto.Instancia.EditarProducto(p);
        }

        // --- Deshabilitar producto ---
        public bool DeshabilitarProducto(int idProducto)
        {
            if (idProducto <= 0)
                throw new Exception("Debe seleccionar un producto válido para deshabilitar.");

            return datProducto.Instancia.DeshabilitarProducto(idProducto);
        }

        // --- Buscar producto por nombre o código ---
        public List<entProducto> BuscarProducto(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return ListarProductos();

            return datProducto.Instancia.BuscarProducto(texto.Trim());
        }
    }
}
