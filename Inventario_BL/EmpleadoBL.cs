using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventario_ADO;
using Inventario_BE;


namespace Inventario_BL
{
    public class EmpleadoBL
    {

        EmpleadoADO objEmpleado = new EmpleadoADO();

        public List<EmpleadoBE> ListarEmpleados()
        {
            return objEmpleado.ListarEmpleados();
        }


    }
}
