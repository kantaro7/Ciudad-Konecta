using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Konecta.Mercadeo.Models
{
    public class ClasesAux
    {
        public string campo1 { get; set; }
        public string campo2 { get; set; }
    }

    /// <summary>
    /// Representa el resultado de un request, donde se indica si el resultado fue exitoso, o en caso contrario, indica el mensaje de error o de validacion correspondientemente.
    /// @Autor: Miguel Ramirez.
    /// @Fecha: 02/12/2016.
    /// </summary>
    public class cRequestResult
    {
        #region Campos

        protected bool _hayError = false;
        protected bool _esValido = true;
        protected string _mensajeError;
        protected string _mensajeValidacion;

        #endregion

        #region Propiedades

        /// <summary>
        /// Indica si ocurrio una excepcion en el request.
        /// </summary>
        public bool HayError { get { return _hayError; } }

        /// <summary>
        /// Indica si falta una validacion por cumplir.
        /// </summary>
        public bool EsValido { get { return _esValido; } }

        /// <summary>
        /// Descripcion del error ocurrido durante el request.
        /// </summary>
        public string MensajeError
        {
            get { return _mensajeError; }
            set
            {
                _mensajeError = value;
                _hayError = !String.IsNullOrEmpty(value);
            }
        }

        /// <summary>
        /// Descripcion de la validacion que no se cumplio durante el request.
        /// </summary>
        public string MensajeValidacion
        {
            get { return _mensajeValidacion; }
            set
            {
                _mensajeValidacion = value;
                _esValido = String.IsNullOrEmpty(value);
            }
        }

        /// <summary>
        /// Objeto resultado generado exitosamente por el request.
        /// </summary>
        public object Resultado { get; set; }

        #endregion

        #region Constructores

        #endregion

        #region Metodos

        #endregion



    }
}