
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventario_BE;
namespace Inventario_ADO
{
    public class UsuarioADO
    {
        public UsuarioBE ConsultarUsuario(string strLogin, string strPassword)
        {
            try
            {
                using (AyahuascaEntities MisVentas = new AyahuascaEntities())
                {
                    TB_USUARIOS objUsuarioWEb = MisVentas.TB_USUARIOS.FirstOrDefault(miUsuario =>
                        miUsuario.usuario == strLogin &&
                        miUsuario.clave == strPassword &&
                        miUsuario.estado == 1);

                    if (objUsuarioWEb == null)
                    {
                        return null; 
                    }
                    else
                    {
                        UsuarioBE objUsuarioBE = new UsuarioBE
                        {
                            Usu_registro = objUsuarioWEb.Usu_registro,
                            nivel_usuario = Convert.ToInt32(objUsuarioWEb.nivel_usuario)
                        };

                        return objUsuarioBE;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al consultar usuario: " + ex.Message);
            }
        }
    }
}


