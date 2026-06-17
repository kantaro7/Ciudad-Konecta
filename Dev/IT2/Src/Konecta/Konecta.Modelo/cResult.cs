using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.Modelo
{
    [DataContract]
    public class cResult
    {
        [DataMember]
        public bool Status { get; set; }

        [DataMember]
        public string Descripcion { get; set; }

        public cResult(bool pStatus, string pDescripcion)
        {
            this.Status = pStatus;
            this.Descripcion = pDescripcion;
        }
    }
}
