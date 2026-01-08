using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventario_BE
{
    public class ProveedorOrdenBE
    {
        public string Cod_prv { get; set; }
        public string Raz_soc_prv { get; set; }
        public string Dir_prv { get; set; }
        public string Tel_prv { get; set; }
        public string Ruc_Prv { get; set; }
        public string Contacto_prov { get; set; }
        public string Correo_prov { get; set; }
        public string Departamento { get; set; }
        public string Provincia { get; set; }
        public string Distrito { get; set; }
        public DateTime? Fec_Registro { get; set; }
        public string Usu_Registro { get; set; }
        public DateTime? Fec_Ult_Mod { get; set; }
        public string Usu_Ult_Mod { get; set; }
        public int Est_prv { get; set; }
        public string Estado { get; set; }

    }
}
