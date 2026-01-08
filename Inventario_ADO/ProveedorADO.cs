using Inventario_BE;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventario_ADO
{
    public class ProveedorADO
    {
        public ProveedorOrdenBE ConsultarProveedor(int idProveedor)
        {
            try
            {
                ProveedorOrdenBE objProveedor = null;

                using (AyahuascaEntities contexto = new AyahuascaEntities())
                {
                    var resultado = contexto.Usp_ConsultarProveedor(idProveedor).FirstOrDefault();

                    if (resultado != null)
                    {
                        objProveedor = new ProveedorOrdenBE
                        {
                            Cod_prv = resultado.Cod_prv,
                            Raz_soc_prv = resultado.Raz_soc_prv,
                            Dir_prv = resultado.Dir_prv,
                            Tel_prv = resultado.Tel_prv,
                            Ruc_Prv = resultado.Ruc_Prv,
                            Contacto_prov = resultado.Contacto_prov,
                            Correo_prov = resultado.Correo_prov,
                            Departamento = resultado.Departamento,
                            Provincia = resultado.Provincia,
                            Distrito = resultado.Distrito,
                            Fec_Registro = resultado.Fec_Registro,
                            Usu_Registro = resultado.Usu_Registro,
                            Fec_Ult_Mod = resultado.Fec_Ult_Mod,
                            Usu_Ult_Mod = resultado.Usu_Ult_Mod,
                            Est_prv = resultado.Est_prv,
                            Estado = resultado.Estado
                        };
                    }
                }

                return objProveedor;
            }
            catch (EntityException ex)
            {
                throw new Exception("Error al consultar proveedor: " + ex.Message);
            }
        }



        public List<ProveedorBE> ListarProveedores()
        {
            try
            {
                using (AyahuascaEntities contexto = new AyahuascaEntities())
                {
                    return (from prov in contexto.TB_PROVEEDOR
                            select new ProveedorBE
                            {
                                ID_Proveedor = prov.ID_Proveedor,
                                Raz_soc_proveedor = prov.Raz_soc_proveedor
                            }).ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar proveedores: " + ex.Message);
            }
        }


    }
}
