// Inventario_ADO/ProductoADO.cs
using System;
using System.Collections.Generic;
using System.Linq;
using Inventario_BE;

namespace Inventario_ADO
{
    public class ProductoADO
    {
        // el metodo que lista los productos de stock baj
        public List<ProductoBE> ListarProductosBajoStock(decimal umbral)
        {
            try
            {
                using (AyahuascaEntities contexto = new AyahuascaEntities())
                {
                    var query = from prod in contexto.TB_PRODUCTO
                                where prod.Stk_actual < umbral
                                select new ProductoBE
                                {
                                    ID_Producto = prod.ID_Producto,
                                    Nom_producto = prod.Nom_producto,
                                    Stk_actual = prod.Stk_actual,
                                    Pre_producto = prod.Pre_producto
                                };
                    return query.ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al buscar productos bajo stock: " + ex.Message);
            }
        }

        // el metodo que obtiene el producto con mas rotacionn
        public ProductoBE ObtenerProductoMayorRotacion()
        {
            try
            {
                using (AyahuascaEntities contexto = new AyahuascaEntities())
                {
                    var query = (from mov in contexto.TB_HISTORIAL_MOVIMIENTO
                                 where mov.ID_Producto != null
                                 group mov by mov.ID_Producto into grp
                                 join prod in contexto.TB_PRODUCTO on grp.Key equals prod.ID_Producto
                                 orderby grp.Count() descending
                                 select new ProductoBE
                                 {
                                     ID_Producto = prod.ID_Producto,
                                     Nom_producto = prod.Nom_producto,
                                     Stk_actual = prod.Stk_actual,
                                     Rotacion = grp.Count()
                                 }).FirstOrDefault();
                    return query;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener el producto con mayor rotación: " + ex.Message);
            }
        }
    }
}
