//using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//agregado
using Inventario_BE;
using Inventario_ADO;
namespace Inventario_BL
{
    public class DashboardBL
    {
        public List<DashboardBE> ListarTotalesPorFecha(string idProveedor)
        {
            DashboardADO objADO = new DashboardADO();
            return objADO.ListarTotalesPorFecha(idProveedor);
        }

    }
    
}
