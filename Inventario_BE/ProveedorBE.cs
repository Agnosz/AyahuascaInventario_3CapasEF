using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventario_BE
{
    public class ProveedorBE
    {
        public String ID_Proveedor { get; set; }
        public String RUC_proveedor { get; set; }

        public String Raz_soc_proveedor { get; set; }

        public String Con_proveedor { get; set; }

        public String Tel_proveedor { get; set; }

        public String Email_proveedor { get; set; }

        public String Dir_proveedor { get; set; }

        public Int16 Est_proveedor { get; set; }

        public String ID_Ubigeo { get; set; }

        public String Usr_Reg { get; set; }

        public DateTime Fec_Reg { get; set; }

        public String Usu_Ult_Mod { get; set; }

        public DateTime Fec_Ult_Mod { get; set; }

        public Int16 Est { get; set; }

        public String Num_orden_de_pedido { get; set; }

        public Decimal Tot_orden_de_pedido { get; set; }

        public DateTime Fec_orden_de_pedido { get; set; }

        public String Nom_producto { get; set; }

        public Decimal Prec_costo_producto { get; set; }

    }
}
