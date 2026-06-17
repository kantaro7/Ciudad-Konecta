using System.Collections.Generic;
using Konecta.Modelo;
using System.Runtime.InteropServices;
using System;

namespace Konecta.WcfVirtualPrint
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "svcVirtualPrint" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select svcVirtualPrint.svc or svcVirtualPrint.svc.cs at the Solution Explorer and start debugging.
    [Guid("9E5E5FB2-219D-4ee7-AB27-E4DBED8E123E"), ClassInterface(ClassInterfaceType.None),ComDefaultInterface(typeof(IsvcVirtualPrint))]
    public class svcVirtualPrint : IsvcVirtualPrint
    {

        ReglasNegocio.LogicaNegocio svcReglasNegocio = new ReglasNegocio.LogicaNegocio();

        #region Método Virtual Print

        public Konectado BuscarCliente(string nDocumento)
        {
            Konectado konectado = svcReglasNegocio.ObtenerKonectado(string.Empty, nDocumento, string.Empty, 0);
            return konectado;
        }

        public List<BeneficioKonectado> BuscarBeneficio(Modelo.Konectado konectado, int IdEmpresa)
        {
            List<BeneficioKonectado> listBeneficioKonectado = null;

           //listBeneficioKonectado = svcReglasNegocio.ObtenerBeneficios(konectado, IdEmpresa, 1);
            listBeneficioKonectado = svcReglasNegocio.ObtenerBeneficiosVP(konectado, IdEmpresa, 1);

            return listBeneficioKonectado;
        }

        public List<BeneficioKonectado> BuscarBeneficioKonectado(string nDocumento, int IdEmpresa)
        {
            Konectado Konectado = BuscarCliente(nDocumento);

            List<BeneficioKonectado> listBeneficioKonectado = BuscarBeneficio(Konectado, IdEmpresa);

            return listBeneficioKonectado;
        }

        public int CantidadBeneficios(string nDocumento, int IdEmpresa)
        {
            Konectado konectado = svcReglasNegocio.ObtenerKonectado(string.Empty, nDocumento, string.Empty, 0);

            List<BeneficioKonectado> listBeneficioKonectado = null;

            //listBeneficioKonectado = svcReglasNegocio.ObtenerBeneficios(konectado, IdEmpresa, 1); 
            listBeneficioKonectado = svcReglasNegocio.ObtenerBeneficiosVP(konectado, IdEmpresa, 1);

            return listBeneficioKonectado.Count;
        }

        public void NotificarBeneficioKonectado(Modelo.BeneficioKonectado beneficioKonectado)
        {
            svcReglasNegocio.NotificarBeneficioKonectado(beneficioKonectado);
        }

        #endregion

        #region Métodos Aplicativo Trivia        

        public List<BeneficioKonectado> BuscarBeneficioKonectadoTrivia(string nDocumento, int IdEmpresa)
        {
            Konectado Konectado = BuscarCliente(nDocumento);

            List<BeneficioKonectado> listBeneficioKonectado = BuscarBeneficioTrivia(Konectado, IdEmpresa);

            return listBeneficioKonectado;
        }

        public List<BeneficioKonectado> BuscarBeneficioTrivia(Konectado konectado, int IdEmpresa)
        {
            List<BeneficioKonectado> listBeneficioKonectado = new List<BeneficioKonectado>();

            //Se verifica por cada beneficio activo del KONECTADO si alguno es de trivia
            //foreach (BeneficioKonectado bn in svcReglasNegocio.ObtenerBeneficios(konectado, IdEmpresa, 10))
            foreach (BeneficioKonectado bn in svcReglasNegocio.ObtenerBeneficiosVP(konectado, IdEmpresa, 10))
            {
                if (bn.Beneficio.TipoBeneficio.Codigo == 6 && bn.IntentosRestantes > 0) //TIPO DE BENEFICIO = 6 (TRIVIA)
                {
                    BeneficioKonectado b = new BeneficioKonectado();
                        b.Aplicado = bn.Aplicado;
                        bn.Beneficio.MediosDifusion = null;
                        b.Beneficio = bn.Beneficio;
                        b.Codigo = bn.Codigo;
                        b.CodigoBarra = bn.CodigoBarra;
                        b.Estatus = bn.Estatus;
                        b.Evento = bn.Evento;
                        b.FechaAplicado = bn.FechaAplicado;
                        b.IntentosRestantes = bn.IntentosRestantes;
                    listBeneficioKonectado.Add(b);
                }
            }

            return listBeneficioKonectado;
        }

        public void ActualizarBeneficioTrivia(BeneficioKonectado beneficioKonectado, bool Correcta)
        {
            try
            {
                if (Correcta)
                { svcReglasNegocio.ActualizarRespuestaCorrecta(beneficioKonectado); }
                else
                { svcReglasNegocio.ActualizarIntentoFallido(beneficioKonectado); }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);

            }
            
        }

        public List<Beneficio> Obtenerbeneficios()
        {
            List<Beneficio> listBeneficio = new List<Beneficio>();
            listBeneficio = svcReglasNegocio.ObtenerBeneficiosActivosKonectaVP(Modelo.TipoBeneficio.PostAsignacion, MedioDifusion.Trivia);
            //listBeneficio = svcReglasNegocio.ObtenerBeneficiosActivosKonecta(Modelo.TipoBeneficio.PostAsignacion, MedioDifusion.Monolito);
            return listBeneficio;
        }

        public long RegistrarKonectado(string NumeroDocumento, DateTime FechaNacimiento)
        {
            long CodKonectado = 0;
            Konectado  Usuario= new Konectado();
            Usuario.NumeroDocumento = NumeroDocumento;
            Usuario.FechaNacimiento = FechaNacimiento;
            //Usuario.DatosSeguridad = new SeguridadKonectado();
            CodKonectado = svcReglasNegocio.RegistrarKonectado(Usuario);
            return CodKonectado;
        }

        public long InsertarBeneficioKonectado(long Cod_Beneficio, string NumeroDocumento)
        {
            long Insertar = 0;
            Insertar = svcReglasNegocio.InsertarBeneficioKonectado(Cod_Beneficio, NumeroDocumento);            
            return Insertar;
        }

        public Beneficio ObetenerBenefecioXCodigo(long Cod_Benefecio)
        {
            Beneficio ObjBeneficio = new Beneficio();
            ObjBeneficio = svcReglasNegocio.ObtenerBeneficioPorCodigo(Cod_Benefecio);
            return ObjBeneficio;
        }

        #endregion
    }
}
