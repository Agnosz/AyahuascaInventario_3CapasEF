using System;
using System.Collections.Generic;
using Inventario_ADO;
using Inventario_BE;

namespace Inventario_BL
{
    public class ProductoBL
    {
        ProductoADO objProductoADO = new ProductoADO();

        public List<ProductoBE> ListarProductosBajoStock(decimal umbral)
        {
            return objProductoADO.ListarProductosBajoStock(umbral);
        }

        public ProductoBE ObtenerProductoMayorRotacion()
        {
            return objProductoADO.ObtenerProductoMayorRotacion();
        }
    }
}