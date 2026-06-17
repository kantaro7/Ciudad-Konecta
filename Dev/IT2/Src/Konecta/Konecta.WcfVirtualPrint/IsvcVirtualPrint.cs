using System.Collections.Generic;
using System.ServiceModel;
using Konecta.Modelo;
using System.Runtime.InteropServices;
using System;

namespace Konecta.WcfVirtualPrint
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IsvcVirtualPrint" in both code and config file together.
    [ServiceContract]
    [Guid("694C1820-04B6-4988-928F-FD858B95C880")]
    [InterfaceType(ComInterfaceType.InterfaceIsDual)]
    public interface IsvcVirtualPrint
    {
        [OperationContract]
        Konectado BuscarCliente(string nDocumento);

        [OperationContract]
        List<BeneficioKonectado> BuscarBeneficio(Konectado konectado, int IdEmpresa);

        [OperationContract]
        List<BeneficioKonectado> BuscarBeneficioKonectado(string nDocumento, int IdEmpresa);

        [OperationContract]
        int CantidadBeneficios(string nDocumento, int IdEmpresa);

        [OperationContract]
        void NotificarBeneficioKonectado(BeneficioKonectado beneficioKonectado);

        [OperationContract]
        List<BeneficioKonectado> BuscarBeneficioKonectadoTrivia(string nDocumento, int IdEmpresa);

        [OperationContract]
        List<BeneficioKonectado> BuscarBeneficioTrivia(Konectado konectado, int IdEmpresa);

        [OperationContract]
        void ActualizarBeneficioTrivia(BeneficioKonectado beneficioKonectado, bool Correcta);

        [OperationContract]
        List<Beneficio> Obtenerbeneficios();

        [OperationContract]
        long RegistrarKonectado(string NumeroDocumento, DateTime FechaNacimiento);

        [OperationContract]
        long InsertarBeneficioKonectado(long Cod_Beneficio, string NumeroDocumento);

        [OperationContract]
        Beneficio ObetenerBenefecioXCodigo(long Cod_Benefecio);
    }


}
