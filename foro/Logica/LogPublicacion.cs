using AccesoDatos;
using Core.Entidades;
using Core.Request;
using Core.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logica
{
    public class LogPublicacion
    {
        public ResObtenerPublicaciones obtener(ReqObtenerPublicaciones req)
        {
            ResObtenerPublicaciones res = new ResObtenerPublicaciones();

            using (DataClasses1DataContext linq = new DataClasses1DataContext())
            {
                res.listaDePublicaciones = this.factoriaListaPublicaciones(linq.SP_OBTENER_PUBLICACIONES().ToList());
            }// Aqui se muere linq
                return res;
        }

        // La factoriiiaaa!
        private List <Publicacion> factoriaListaPublicaciones(List<SP_OBTENER_PUBLICACIONESResult> listaTipoComplejo)
        {
            List<Publicacion> listaPublicaciones = new List<Publicacion>();

            foreach(SP_OBTENER_PUBLICACIONESResult cadaTipoComplejo in listaTipoComplejo)
            {
                Publicacion publicacion = new Publicacion();
                publicacion.guid = cadaTipoComplejo.GUID_PUBLICACION;
                publicacion.idTema = cadaTipoComplejo.GUID_TEMA;
                publicacion.idUsuario = cadaTipoComplejo.GUID_USUARIO;
                publicacion.titulo = cadaTipoComplejo.TITULO;
                publicacion.mensaje = cadaTipoComplejo.MENSAJE;
                publicacion.fechaPublicacion = (DateTime)cadaTipoComplejo.FECHA_REGISTRO.Value;

                listaPublicaciones.Add(publicacion);
            }
            return listaPublicaciones;
        }

    }
}