using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventario_ADO;
using Inventario_BE;

namespace Inventario_BL
{
    public class ProveedorBL
    {
        ProveedorADO objProveedor = new ProveedorADO();

        public ProveedorOrdenBE ConsultarProveedor(int idProveedor)
        {
            return objProveedor.ConsultarProveedor(idProveedor);
        }

        public List<ProveedorBE> ListarProveedores()
        {
            return objProveedor.ListarProveedores();
        }
    }
}
