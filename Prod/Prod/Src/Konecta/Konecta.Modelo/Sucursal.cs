using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Konecta.Modelo
{
    public class Sucursal
    {
        public bool EnPerfilAliado { get; set; }
        public int Codigo { get; set; }
        public int CodFormato { get; set; }
        public Ciudad Ciudad { get; set; }
        public string Descripcion { get; set; }
        public bool EsActiva { get; set; }
        /// <summary>
        /// Corresponde a la coordenada en el eje X
        /// </summary>
        public decimal Longitud { get; set; }
        /// <summary>
        /// Corresponde a la coordenada en el eje Y
        /// </summary>
        public decimal Latitud { get; set; }
    }
}
