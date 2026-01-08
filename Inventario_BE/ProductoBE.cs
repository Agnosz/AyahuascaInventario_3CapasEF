using System;

namespace Inventario_BE
{
    public class ProductoBE
    {
        public int ID_Producto { get; set; }
        public string Nom_producto { get; set; }
        public decimal Stk_actual { get; set; }
        public decimal Pre_producto { get; set; }

        public int Rotacion { get; set; }
    }
}
