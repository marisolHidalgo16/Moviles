using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AccesoDatos;
using Core.Entidades;
using Core.Enums;

namespace Utilitarios
{
    public static class Utilitarios
    {
        public static Error crearError(enumErrores enumErrores)
        {
            Error error = new Error();
            error.codigo = enumErrores;
            error.mensaje = enumErrores.ToString();

            return error;
        }

        public static void crearBitacora(string clase, string metodo, string )
        {
            try
            {
                using (DataClasses1DataContext linq = new DataClasses1DataContext())
                {
                    linq.SP_INSERTAR_BITACORA();
                }
            }
            catch (Exception ex)
            {
                //Bitacorear en txt
            }
        }
    }
}
