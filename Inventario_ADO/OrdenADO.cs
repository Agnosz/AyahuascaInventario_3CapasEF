using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventario_BE;
using System.Data.Entity.Core;
using System.Data.Entity.Core.Objects;

namespace Inventario_ADO
{
    public class OrdenADO
    {

        public List<OrdenBE> ListarOrdenesPorProveedor(string idProveedor)
        {
            try
            {
                List<OrdenBE> listaOrdenes = new List<OrdenBE>();

                using (AyahuascaEntities contexto = new AyahuascaEntities())
                {
                    var query = contexto.usp_ListarOrdenesProveedor(idProveedor);

                    foreach (var resultado in query)
                    {
                        OrdenBE orden = new OrdenBE();
                        orden.Num_orden_de_pedido = resultado.Num_orden_de_pedido;
                        orden.Tot_orden_de_pedido = Convert.ToDecimal(resultado.Tot_orden_de_pedido);
                        orden.Fec_orden_de_pedido = Convert.ToDateTime(resultado.Fec_orden_de_pedido);
                        orden.Nom_producto = resultado.Nom_producto;
                        orden.Prec_costo_producto = Convert.ToDecimal(resultado.Prec_costo_producto);

                        listaOrdenes.Add(orden);
                    }
                }

                return listaOrdenes;
            }
            catch (EntityException ex)
            {
                throw new Exception("Error al listar órdenes del proveedor: " + ex.Message);
            }
        }



        public List<OrdenBE> ListarOrdenes_Paginacion(string strIdProveedor, string strIdEmpleado, Int16 intNumPag)
        {
           
            AyahuascaEntities contexto = new AyahuascaEntities();
            List<OrdenBE> listaOrdenes = new List<OrdenBE>();

            try
            {
                
                var query = contexto.usp_ListarOrdenes_Paginacion(strIdProveedor, strIdEmpleado, intNumPag);

                
                foreach (var resultado in query)
                {
                    OrdenBE objOrden = new OrdenBE();
                    objOrden.Num_orden_de_pedido = resultado.Num_orden_de_pedido;
                    objOrden.Fec_orden_de_pedido = Convert.ToDateTime(resultado.Fec_orden_de_pedido);
                    objOrden.Tot_orden_de_pedido = Convert.ToDecimal(resultado.Tot_orden_de_pedido);

                    objOrden.Raz_soc_proveedor = resultado.Raz_soc_proveedor;
                    objOrden.RUC_proveedor = resultado.RUC_proveedor;

                    objOrden.Nom_Empleado = resultado.Nom_empleado;
                    objOrden.Num_documento_identidad_empleado = resultado.Num_documento_identidad_empleado;

                    
                    listaOrdenes.Add(objOrden);
                }

                return listaOrdenes;
            }
            catch (EntityException ex)
            {
                throw new Exception("Error al listar las órdenes de pedido: " + ex.Message);
            }
        }



        public Int16 NumPag_ListarOrdenes_Paginacion(string strIdProveedor, string strIdEmpleado)
        {
            AyahuascaEntities contexto = new AyahuascaEntities();
            Int16 registros = 0;

            try
            {
                
                ObjectParameter numReg = new ObjectParameter("NUMPAGINAS", typeof(Int16));

                
                contexto.usp_NumPag_ListarOrdenes_Paginacion(strIdProveedor, strIdEmpleado, numReg);

                registros = Convert.ToInt16(numReg.Value);
                return registros;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener número de páginas: " + ex.Message);
            }
        }





    }
}
