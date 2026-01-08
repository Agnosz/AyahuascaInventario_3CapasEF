using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventario_ADO;
using Inventario_BE;

namespace Inventario_BL
{
    public class OrdenBL
    {
        OrdenADO objOrden = new OrdenADO();

        public List<OrdenBE> ListarOrdenesPorProveedor(string idProveedor)
        {
            return objOrden.ListarOrdenesPorProveedor(idProveedor);
        }

        public List<OrdenBE> ListarOrdenes_Paginacion(string strIdProveedor, string strIdEmpleado, Int16 intNumPag)
        {
            return objOrden.ListarOrdenes_Paginacion(strIdProveedor, strIdEmpleado, intNumPag);
        }

        public Int16 NumPag_ListarOrdenes_Paginacion(string strIdProveedor, string strIdEmpleado)
        {
            return objOrden.NumPag_ListarOrdenes_Paginacion( strIdProveedor,  strIdEmpleado);
        }
    }
}
