using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ENTITY
{
    public class Response<T>
    {

        public bool Exito { get; set; }
        public string Mensaje { get; set; }
        public T Data { get; set; }
        public IList<T> DataList { get; set; }

        // Constructor completo
        public Response(bool exito, string mensaje, T data, IList<T> dataList)
        {
            Exito = exito;
            Mensaje = mensaje;
            Data = data;
            DataList = dataList;
        }

        // Constructor vacío
        public Response() { }
    }

}

