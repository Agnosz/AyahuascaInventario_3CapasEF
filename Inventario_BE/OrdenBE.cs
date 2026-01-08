using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventario_BE
{
    public class OrdenBE
    {
        public String Num_orden_de_pedido { get; set; }

        public Decimal Tot_orden_de_pedido { get; set; }

        public DateTime Fec_orden_de_pedido { get; set; }
        public string Nom_producto { get; set; }

        public decimal Prec_costo_producto { get; set; }


        // Datos del proveedor
        public String Raz_soc_proveedor { get; set; }
        public String RUC_proveedor { get; set; }

        // Datos del empleado
        public String Nom_Empleado { get; set; }
        public String Num_documento_identidad_empleado { get; set; }
    }
}
