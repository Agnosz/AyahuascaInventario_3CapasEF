using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//agregado
using Inventario_BE;
namespace Inventario_ADO
{
    public class DashboardADO
    {
        public List<DashboardBE> ListarTotalesPorFecha(string idProveedor)
        {
            List<DashboardBE> lista = new List<DashboardBE>();

            using (AyahuascaEntities context = new AyahuascaEntities())
            {
                var resultado = context.usp_ListarOrdenesProveedor(idProveedor);

                foreach (var item in resultado)
                {
                    DashboardBE obj = new DashboardBE
                    {
                        fecha = item.Fec_orden_de_pedido,
                        Total = item.Tot_orden_de_pedido
                    };
                    lista.Add(obj);
                }
            }

            return lista;
        }
    }
}
