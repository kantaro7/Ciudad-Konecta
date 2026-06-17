using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.Modelo
{
    public class Konexiones
    {

        public enum EstatusKonexionFiltro
        {
            Todas = 0,
            Pendientes = 17,
            Aprobadas = 18,
            Rechazadas = 19,
            Canceladas = 20
        }

        public long Codigo { get; set; }
        public Konectado KonectadoRelacion { get; set; }
        public DateTime FechaRelacion { get; set; }
        public TipoKonexion TipoKonexion { get; set; }
        public Estatus Estatus { get; set; }
        public bool Enviada { get; set; }

    }
}
