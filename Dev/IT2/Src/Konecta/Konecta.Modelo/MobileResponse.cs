using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.Modelo
{
    [DataContract]
    public class MobileResponse
    {
        [DataMember]
        public int id { get; set; }
        [DataMember]
        public string descripcion { get; set; }
        [DataMember]
        public object estructura { get; set; }
    }
    public enum ResponsesID
    {
        exitoso = 0, fallido, correoRepetido, usuarioExistente, correoNoEnviado, registroFallido, loginFallido, generarBenefFallido, especificarContrasenia, contraseniaInvalida
           , codKonectadoIncorreto, cargaDatosFallido, registrarseRequerido, activarRequerido, recuperacioncontraseniafallido, contraseniaNoEncontrada
           , respuestaIncorrecta, validacionCodFallido, infVentaPorBeneficio, codEmpresaNoEspecif, correoNoRegistrado, cantItemsIncorrecta, noEnvioItemsLista, generarTokenFallido
           , insertDetalleCompra, errorReservaBenef, tokenNoObtenido
    }
}
