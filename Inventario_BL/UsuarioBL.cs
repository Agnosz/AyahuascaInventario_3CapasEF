using Inventario_ADO;
using Inventario_BE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventario_BL
{
    public class UsuarioBL
    {
        UsuarioADO objUsuarioADO = new UsuarioADO();

        public UsuarioBE ConsultarUsuario(String Usu_registro, String clave)
        {
            return objUsuarioADO.ConsultarUsuario(Usu_registro, clave);
        }

    }
}
