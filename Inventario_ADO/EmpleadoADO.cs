using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventario_BE;

namespace Inventario_ADO
{
    public class EmpleadoADO
    {
        public List<EmpleadoBE> ListarEmpleados()
        {
            try
            {
                using (AyahuascaEntities contexto = new AyahuascaEntities())
                {
                    return (from Emp in contexto.TB_EMPLEADO
                            select new EmpleadoBE
                            {
                                ID_empleado = (short)Emp.ID_Empleado,
                                Nom_Empleado = Emp.Nom_Empleado + " " + Emp.Ape_Empleado
                            }).ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar empleados: " + ex.Message);
            }
        }

    }
}
