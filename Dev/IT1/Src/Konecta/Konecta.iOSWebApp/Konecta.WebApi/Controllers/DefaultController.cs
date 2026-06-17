using Konecta.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Konecta.WebApi.Controllers
{
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class DefaultController : ApiController
    {
        #region Empresas Beneficios


        Konecta.Modelo.Empresa empresa1 = new Konecta.Modelo.Empresa()
        {
            Codigo = 1,
            Descripcion = "SIGO,S.A.",
            Direccion = "Edif CPA - Oficinas Corporativas",
            Rif = "J-08003048-6",
            Telefono = "02952622000",
            Ramo = null,
            OperadorContacto = new Konecta.Modelo.Usuario()

        };

        Konecta.Modelo.Empresa empresa2 = new Konecta.Modelo.Empresa
        {

            Codigo = 2,
            Descripcion = "SUN SOL, C.A.",
            Direccion = "Oficina Principal SUN SOL",
            Rif = "J-000000-5",
            Telefono = "02952622261",
            Ramo = null,
            OperadorContacto = new Konecta.Modelo.Usuario()
        };

        Konecta.Modelo.Empresa empresa3 = new Konecta.Modelo.Empresa
        {
            Codigo = 3,
            Descripcion = "McDonalds de Venezuela C.A.",
            Direccion = "Oficina Principal Caracas",
            Rif = "J-08000000-8",
            Telefono = "0212222555",
            Ramo = null,
            OperadorContacto = new Konecta.Modelo.Usuario()
        };

        Konecta.Modelo.Empresa empresa4 = new Konecta.Modelo.Empresa
        {

            Codigo = 4,
            Descripcion = "KFC C.A.",
            Direccion = "Oficina Central Franquisia Valencia",
            Rif = "J-0800055-5",
            Telefono = "02812225000",
            Ramo = null,
            OperadorContacto = new Konecta.Modelo.Usuario()
        };

        #endregion

        
        
        public IHttpActionResult GetProduct(long CodigoTipoBeneficio = 4)
        {

            List<Konecta.Modelo.Beneficio> beneficios = new List<Konecta.Modelo.Beneficio>();
            CodigoTipoBeneficio = 4;
            #region Cupones
            if (CodigoTipoBeneficio == 4)
            {
                beneficios.Add(new Konecta.Modelo.Beneficio()
                {
                    Beneficiados = new List<Konecta.Modelo.Konectado>(),
                    CantidadBeneficiados = 40,
                    Codigo = 1,
                    Descripcion = "Promocion Chivas Regal compra una botella de chivas regal y te regalamos otra",
                    Empresa = empresa1,
                    Estatus = new Konecta.Modelo.Estatus(),
                    FechaCreacion = new DateTime(),
                    FechaInicio = new DateTime(),
                    FechaVencimiento = new DateTime(),
                    KonectsAdicionales = 10,
                    MediosDifusion = new List<Konecta.Modelo.MedioDifusion>() { new MedioDifusion() { Codigo = 1, Descripcion = "Ciudad Konecta Mobile", Contenido = new Contenido() { URL = "http://2.bp.blogspot.com/--IZutJLI6qk/UpHDJUyjcmI/AAAAAAAAG-0/tyblyQdfDZQ/s1600/IMG_1388.JPG" } } },
                    Regla = new Konecta.Modelo.Regla(),
                    TipoBeneficio = new Konecta.Modelo.TipoBeneficio(),
                    Titulo = "Promocion Chivas Regal",
                    UsuarioCreador = new Konecta.Modelo.Usuario()
                });

                beneficios.Add(new Konecta.Modelo.Beneficio()
                {
                    Beneficiados = new List<Konecta.Modelo.Konectado>(),
                    CantidadBeneficiados = 89,
                    Codigo = 2,
                    Descripcion = "Promocion Hoteles Sun Sol, ",
                    Empresa = empresa2,
                    Estatus = new Konecta.Modelo.Estatus(),
                    FechaCreacion = new DateTime(),
                    FechaInicio = new DateTime(),
                    FechaVencimiento = new DateTime(),
                    KonectsAdicionales = 10,
                    MediosDifusion = new List<Konecta.Modelo.MedioDifusion>() { new MedioDifusion() { Codigo = 1, Descripcion = "Ciudad Konecta Mobile", Contenido = new Contenido() { URL = "http://2.bp.blogspot.com/--IZutJLI6qk/UpHDJUyjcmI/AAAAAAAAG-0/tyblyQdfDZQ/s1600/IMG_1388.JPG" } } },
                    Regla = new Konecta.Modelo.Regla(),
                    TipoBeneficio = new Konecta.Modelo.TipoBeneficio(),
                    Titulo = "Promocion Hoteles Sun Sol",
                    UsuarioCreador = new Konecta.Modelo.Usuario()
                });

                beneficios.Add(new Konecta.Modelo.Beneficio()
                {
                    Beneficiados = new List<Konecta.Modelo.Konectado>(),
                    CantidadBeneficiados = 500,
                    Codigo = 3,
                    Descripcion = "Cupon de descuento en hamburguesa Big Mac",
                    Empresa = empresa3,
                    Estatus = new Konecta.Modelo.Estatus(),
                    FechaCreacion = new DateTime(),
                    FechaInicio = new DateTime(),
                    FechaVencimiento = new DateTime(),
                    KonectsAdicionales = 10,
                    MediosDifusion = new List<Konecta.Modelo.MedioDifusion>() { new MedioDifusion() { Codigo = 1, Descripcion = "Ciudad Konecta Mobile", Contenido = new Contenido() { URL = "http://mobileservices.konecta.com.ve/konectamobileservice/konectamobileservice.svc/images/cupon3.png" } } },
                    Regla = new Konecta.Modelo.Regla(),
                    TipoBeneficio = new Konecta.Modelo.TipoBeneficio(),
                    Titulo = "Cupon Descuento McDonald",
                    UsuarioCreador = new Konecta.Modelo.Usuario()
                });

                beneficios.Add(new Konecta.Modelo.Beneficio()
                {
                    Beneficiados = new List<Konecta.Modelo.Konectado>(),
                    CantidadBeneficiados = 200,
                    Codigo = 4,
                    Descripcion = "Cupon de descuento en cualquier producto KFC",
                    Empresa = empresa4,
                    Estatus = new Konecta.Modelo.Estatus(),
                    FechaCreacion = new DateTime(),
                    FechaInicio = new DateTime(),
                    FechaVencimiento = new DateTime(),
                    KonectsAdicionales = 10,
                    MediosDifusion = new List<Konecta.Modelo.MedioDifusion>() { new MedioDifusion() { Codigo = 1, Descripcion = "Ciudad Konecta Mobile", Contenido = new Contenido() { URL = "http://mobileservices.konecta.com.ve/konectamobileservice/konectamobileservice.svc/images/cupon4.png" } } },
                    Regla = new Konecta.Modelo.Regla(),
                    TipoBeneficio = new Konecta.Modelo.TipoBeneficio(),
                    Titulo = "Cupon Descuento en KFC",
                    UsuarioCreador = new Konecta.Modelo.Usuario()
                });
                beneficios.Add(new Konecta.Modelo.Beneficio()
                {
                    Beneficiados = new List<Konecta.Modelo.Konectado>(),
                    CantidadBeneficiados = 200,
                    Codigo = 4,
                    Descripcion = "Cupon de descuento en cualquier producto KFC",
                    Empresa = empresa4,
                    Estatus = new Konecta.Modelo.Estatus(),
                    FechaCreacion = new DateTime(),
                    FechaInicio = new DateTime(),
                    FechaVencimiento = new DateTime(),
                    KonectsAdicionales = 10,
                    MediosDifusion = new List<Konecta.Modelo.MedioDifusion>() { new MedioDifusion() { Codigo = 1, Descripcion = "Ciudad Konecta Mobile", Contenido = new Contenido() { URL = "http://mobileservices.konecta.com.ve/konectamobileservice/konectamobileservice.svc/images/cupon5.png" } } },
                    Regla = new Konecta.Modelo.Regla(),
                    TipoBeneficio = new Konecta.Modelo.TipoBeneficio(),
                    Titulo = "Cupon Descuento en KFC",
                    UsuarioCreador = new Konecta.Modelo.Usuario()
                });
                beneficios.Add(new Konecta.Modelo.Beneficio()
                {
                    Beneficiados = new List<Konecta.Modelo.Konectado>(),
                    CantidadBeneficiados = 89,
                    Codigo = 2,
                    Descripcion = "Promocion Hoteles Sun Sol, ",
                    Empresa = empresa2,
                    Estatus = new Konecta.Modelo.Estatus(),
                    FechaCreacion = new DateTime(),
                    FechaInicio = new DateTime(),
                    FechaVencimiento = new DateTime(),
                    KonectsAdicionales = 10,
                    MediosDifusion = new List<Konecta.Modelo.MedioDifusion>() { new MedioDifusion() { Codigo = 1, Descripcion = "Ciudad Konecta Mobile", Contenido = new Contenido() { URL = "http://mobileservices.konecta.com.ve/konectamobileservice/konectamobileservice.svc/images/cupon6.png" } } },
                    Regla = new Konecta.Modelo.Regla(),
                    TipoBeneficio = new Konecta.Modelo.TipoBeneficio(),
                    Titulo = "Promocion Hoteles Sun Sol",
                    UsuarioCreador = new Konecta.Modelo.Usuario()
                });
                beneficios.Add(new Konecta.Modelo.Beneficio()
                {
                    Beneficiados = new List<Konecta.Modelo.Konectado>(),
                    CantidadBeneficiados = 500,
                    Codigo = 3,
                    Descripcion = "Cupon de descuento en hamburguesa Big Mac",
                    Empresa = empresa3,
                    Estatus = new Konecta.Modelo.Estatus(),
                    FechaCreacion = new DateTime(),
                    FechaInicio = new DateTime(),
                    FechaVencimiento = new DateTime(),
                    KonectsAdicionales = 10,
                    MediosDifusion = new List<Konecta.Modelo.MedioDifusion>() { new MedioDifusion() { Codigo = 1, Descripcion = "Ciudad Konecta Mobile", Contenido = new Contenido() { URL = "http://mobileservices.konecta.com.ve/konectamobileservice/konectamobileservice.svc/images/cupon7.png" } } },
                    Regla = new Konecta.Modelo.Regla(),
                    TipoBeneficio = new Konecta.Modelo.TipoBeneficio(),
                    Titulo = "Cupon Descuento McDonald",
                    UsuarioCreador = new Konecta.Modelo.Usuario()
                });
                beneficios.Add(new Konecta.Modelo.Beneficio()
                {
                    Beneficiados = new List<Konecta.Modelo.Konectado>(),
                    CantidadBeneficiados = 500,
                    Codigo = 3,
                    Descripcion = "Cupon de descuento en hamburguesa Big Mac",
                    Empresa = empresa3,
                    Estatus = new Konecta.Modelo.Estatus(),
                    FechaCreacion = new DateTime(),
                    FechaInicio = new DateTime(),
                    FechaVencimiento = new DateTime(),
                    KonectsAdicionales = 10,
                    MediosDifusion = new List<Konecta.Modelo.MedioDifusion>() { new MedioDifusion() { Codigo = 1, Descripcion = "Ciudad Konecta Mobile", Contenido = new Contenido() { URL = "http://mobileservices.konecta.com.ve/konectamobileservice/konectamobileservice.svc/images/cupon8.png" } } },
                    Regla = new Konecta.Modelo.Regla(),
                    TipoBeneficio = new Konecta.Modelo.TipoBeneficio(),
                    Titulo = "Cupon Descuento McDonald",
                    UsuarioCreador = new Konecta.Modelo.Usuario()
                });
                beneficios.Add(new Konecta.Modelo.Beneficio()
                {
                    Beneficiados = new List<Konecta.Modelo.Konectado>(),
                    CantidadBeneficiados = 500,
                    Codigo = 3,
                    Descripcion = "Cupon de descuento en hamburguesa Big Mac",
                    Empresa = empresa3,
                    Estatus = new Konecta.Modelo.Estatus(),
                    FechaCreacion = new DateTime(),
                    FechaInicio = new DateTime(),
                    FechaVencimiento = new DateTime(),
                    KonectsAdicionales = 10,
                    MediosDifusion = new List<Konecta.Modelo.MedioDifusion>() { new MedioDifusion() { Codigo = 1, Descripcion = "Ciudad Konecta Mobile", Contenido = new Contenido() { URL = "http://mobileservices.konecta.com.ve/konectamobileservice/konectamobileservice.svc/images/cupon9.png" } } },
                    Regla = new Konecta.Modelo.Regla(),
                    TipoBeneficio = new Konecta.Modelo.TipoBeneficio(),
                    Titulo = "Cupon Descuento McDonald",
                    UsuarioCreador = new Konecta.Modelo.Usuario()
                });

            }
            #endregion

            #region Articulos

            if (CodigoTipoBeneficio == 3)
            {
                beneficios.Add(new Konecta.Modelo.Beneficio()
                {
                    Beneficiados = new List<Konecta.Modelo.Konectado>(),
                    CantidadBeneficiados = 40,
                    Codigo = 1,
                    Descripcion = "Promocion Chivas Regal compra una botella de chivas regal y te regalamos otra",
                    Empresa = empresa1,
                    Estatus = new Konecta.Modelo.Estatus(),
                    FechaCreacion = new DateTime(),
                    FechaInicio = new DateTime(),
                    FechaVencimiento = new DateTime(),
                    KonectsAdicionales = 10,
                    MediosDifusion = new List<Konecta.Modelo.MedioDifusion>() { new MedioDifusion() { Codigo = 1, Descripcion = "Ciudad Konecta Mobile", Contenido = new Contenido() { URL = "http://mobileservices.konecta.com.ve/konectamobileservice/konectamobileservice.svc/images/articulo1.png" } } },
                    Regla = new Konecta.Modelo.Regla(),
                    TipoBeneficio = new Konecta.Modelo.TipoBeneficio(),
                    Titulo = "Promocion Chivas Regal",
                    UsuarioCreador = new Konecta.Modelo.Usuario()
                });

                beneficios.Add(new Konecta.Modelo.Beneficio()
                {
                    Beneficiados = new List<Konecta.Modelo.Konectado>(),
                    CantidadBeneficiados = 89,
                    Codigo = 2,
                    Descripcion = "Promocion Hoteles Sun Sol, ",
                    Empresa = empresa2,
                    Estatus = new Konecta.Modelo.Estatus(),
                    FechaCreacion = new DateTime(),
                    FechaInicio = new DateTime(),
                    FechaVencimiento = new DateTime(),
                    KonectsAdicionales = 10,
                    MediosDifusion = new List<Konecta.Modelo.MedioDifusion>() { new MedioDifusion() { Codigo = 1, Descripcion = "Ciudad Konecta Mobile", Contenido = new Contenido() { URL = "http://mobileservices.konecta.com.ve/konectamobileservice/konectamobileservice.svc/images/articulo2.png" } } },
                    Regla = new Konecta.Modelo.Regla(),
                    TipoBeneficio = new Konecta.Modelo.TipoBeneficio(),
                    Titulo = "Promocion Hoteles Sun Sol",
                    UsuarioCreador = new Konecta.Modelo.Usuario()
                });

                beneficios.Add(new Konecta.Modelo.Beneficio()
                {
                    Beneficiados = new List<Konecta.Modelo.Konectado>(),
                    CantidadBeneficiados = 500,
                    Codigo = 3,
                    Descripcion = "Cupon de descuento en hamburguesa Big Mac",
                    Empresa = empresa3,
                    Estatus = new Konecta.Modelo.Estatus(),
                    FechaCreacion = new DateTime(),
                    FechaInicio = new DateTime(),
                    FechaVencimiento = new DateTime(),
                    KonectsAdicionales = 10,
                    MediosDifusion = new List<Konecta.Modelo.MedioDifusion>() { new MedioDifusion() { Codigo = 1, Descripcion = "Ciudad Konecta Mobile", Contenido = new Contenido() { URL = "http://mobileservices.konecta.com.ve/konectamobileservice/konectamobileservice.svc/images/articulo3.png" } } },
                    Regla = new Konecta.Modelo.Regla(),
                    TipoBeneficio = new Konecta.Modelo.TipoBeneficio(),
                    Titulo = "Cupon Descuento McDonald",
                    UsuarioCreador = new Konecta.Modelo.Usuario()
                });

                beneficios.Add(new Konecta.Modelo.Beneficio()
                {
                    Beneficiados = new List<Konecta.Modelo.Konectado>(),
                    CantidadBeneficiados = 200,
                    Codigo = 4,
                    Descripcion = "Cupon de descuento en cualquier producto KFC",
                    Empresa = empresa4,
                    Estatus = new Konecta.Modelo.Estatus(),
                    FechaCreacion = new DateTime(),
                    FechaInicio = new DateTime(),
                    FechaVencimiento = new DateTime(),
                    KonectsAdicionales = 10,
                    MediosDifusion = new List<Konecta.Modelo.MedioDifusion>() { new MedioDifusion() { Codigo = 1, Descripcion = "Ciudad Konecta Mobile", Contenido = new Contenido() { URL = "http://mobileservices.konecta.com.ve/konectamobileservice/konectamobileservice.svc/images/articulo4.png" } } },
                    Regla = new Konecta.Modelo.Regla(),
                    TipoBeneficio = new Konecta.Modelo.TipoBeneficio(),
                    Titulo = "Cupon Descuento en KFC",
                    UsuarioCreador = new Konecta.Modelo.Usuario()
                });
                beneficios.Add(new Konecta.Modelo.Beneficio()
                {
                    Beneficiados = new List<Konecta.Modelo.Konectado>(),
                    CantidadBeneficiados = 200,
                    Codigo = 4,
                    Descripcion = "Cupon de descuento en cualquier producto KFC",
                    Empresa = empresa4,
                    Estatus = new Konecta.Modelo.Estatus(),
                    FechaCreacion = new DateTime(),
                    FechaInicio = new DateTime(),
                    FechaVencimiento = new DateTime(),
                    KonectsAdicionales = 10,
                    MediosDifusion = new List<Konecta.Modelo.MedioDifusion>() { new MedioDifusion() { Codigo = 1, Descripcion = "Ciudad Konecta Mobile", Contenido = new Contenido() { URL = "http://mobileservices.konecta.com.ve/konectamobileservice/konectamobileservice.svc/images/articulo5.png" } } },
                    Regla = new Konecta.Modelo.Regla(),
                    TipoBeneficio = new Konecta.Modelo.TipoBeneficio(),
                    Titulo = "Cupon Descuento en KFC",
                    UsuarioCreador = new Konecta.Modelo.Usuario()
                });


            }

            #endregion

            #region Evento
            if (CodigoTipoBeneficio == 5)
            {
                beneficios.Add(new Konecta.Modelo.Beneficio()
                {
                    Beneficiados = new List<Konecta.Modelo.Konectado>(),
                    CantidadBeneficiados = 40,
                    Codigo = 1,
                    Descripcion = "Promocion Chivas Regal compra una botella de chivas regal y te regalamos otra",
                    Empresa = empresa1,
                    Estatus = new Konecta.Modelo.Estatus(),
                    FechaCreacion = new DateTime(),
                    FechaInicio = new DateTime(),
                    FechaVencimiento = new DateTime(),
                    KonectsAdicionales = 10,
                    MediosDifusion = new List<Konecta.Modelo.MedioDifusion>() { new MedioDifusion() { Codigo = 1, Descripcion = "Ciudad Konecta Mobile", Contenido = new Contenido() { URL = "http://mobileservices.konecta.com.ve/konectamobileservice/konectamobileservice.svc/images/evento1.png" } } },
                    Regla = new Konecta.Modelo.Regla(),
                    TipoBeneficio = new Konecta.Modelo.TipoBeneficio(),
                    Titulo = "Promocion Chivas Regal",
                    UsuarioCreador = new Konecta.Modelo.Usuario()
                });

                beneficios.Add(new Konecta.Modelo.Beneficio()
                {
                    Beneficiados = new List<Konecta.Modelo.Konectado>(),
                    CantidadBeneficiados = 89,
                    Codigo = 2,
                    Descripcion = "Promocion Hoteles Sun Sol, ",
                    Empresa = empresa2,
                    Estatus = new Konecta.Modelo.Estatus(),
                    FechaCreacion = new DateTime(),
                    FechaInicio = new DateTime(),
                    FechaVencimiento = new DateTime(),
                    KonectsAdicionales = 10,
                    MediosDifusion = new List<Konecta.Modelo.MedioDifusion>() { new MedioDifusion() { Codigo = 1, Descripcion = "Ciudad Konecta Mobile", Contenido = new Contenido() { URL = "http://mobileservices.konecta.com.ve/konectamobileservice/konectamobileservice.svc/images/evento2.png" } } },
                    Regla = new Konecta.Modelo.Regla(),
                    TipoBeneficio = new Konecta.Modelo.TipoBeneficio(),
                    Titulo = "Promocion Hoteles Sun Sol",
                    UsuarioCreador = new Konecta.Modelo.Usuario()
                });

                beneficios.Add(new Konecta.Modelo.Beneficio()
                {
                    Beneficiados = new List<Konecta.Modelo.Konectado>(),
                    CantidadBeneficiados = 500,
                    Codigo = 3,
                    Descripcion = "Cupon de descuento en hamburguesa Big Mac",
                    Empresa = empresa3,
                    Estatus = new Konecta.Modelo.Estatus(),
                    FechaCreacion = new DateTime(),
                    FechaInicio = new DateTime(),
                    FechaVencimiento = new DateTime(),
                    KonectsAdicionales = 10,
                    MediosDifusion = new List<Konecta.Modelo.MedioDifusion>() { new MedioDifusion() { Codigo = 1, Descripcion = "Ciudad Konecta Mobile", Contenido = new Contenido() { URL = "http://mobileservices.konecta.com.ve/konectamobileservice/konectamobileservice.svc/images/evento3.png" } } },
                    Regla = new Konecta.Modelo.Regla(),
                    TipoBeneficio = new Konecta.Modelo.TipoBeneficio(),
                    Titulo = "Cupon Descuento McDonald",
                    UsuarioCreador = new Konecta.Modelo.Usuario()
                });

                beneficios.Add(new Konecta.Modelo.Beneficio()
                {
                    Beneficiados = new List<Konecta.Modelo.Konectado>(),
                    CantidadBeneficiados = 200,
                    Codigo = 4,
                    Descripcion = "Cupon de descuento en cualquier producto KFC",
                    Empresa = empresa4,
                    Estatus = new Konecta.Modelo.Estatus(),
                    FechaCreacion = new DateTime(),
                    FechaInicio = new DateTime(),
                    FechaVencimiento = new DateTime(),
                    KonectsAdicionales = 10,
                    MediosDifusion = new List<Konecta.Modelo.MedioDifusion>() { new MedioDifusion() { Codigo = 1, Descripcion = "Ciudad Konecta Mobile", Contenido = new Contenido() { URL = "http://mobileservices.konecta.com.ve/konectamobileservice/konectamobileservice.svc/images/evento4.png" } } },
                    Regla = new Konecta.Modelo.Regla(),
                    TipoBeneficio = new Konecta.Modelo.TipoBeneficio(),
                    Titulo = "Cupon Descuento en KFC",
                    UsuarioCreador = new Konecta.Modelo.Usuario()
                });
                beneficios.Add(new Konecta.Modelo.Beneficio()
                {
                    Beneficiados = new List<Konecta.Modelo.Konectado>(),
                    CantidadBeneficiados = 200,
                    Codigo = 4,
                    Descripcion = "Cupon de descuento en cualquier producto KFC",
                    Empresa = empresa4,
                    Estatus = new Konecta.Modelo.Estatus(),
                    FechaCreacion = new DateTime(),
                    FechaInicio = new DateTime(),
                    FechaVencimiento = new DateTime(),
                    KonectsAdicionales = 10,
                    MediosDifusion = new List<Konecta.Modelo.MedioDifusion>() { new MedioDifusion() { Codigo = 1, Descripcion = "Ciudad Konecta Mobile", Contenido = new Contenido() { URL = "http://mobileservices.konecta.com.ve/konectamobileservice/konectamobileservice.svc/images/evento5.png" } } },
                    Regla = new Konecta.Modelo.Regla(),
                    TipoBeneficio = new Konecta.Modelo.TipoBeneficio(),
                    Titulo = "Cupon Descuento en KFC",
                    UsuarioCreador = new Konecta.Modelo.Usuario()
                });
                beneficios.Add(new Konecta.Modelo.Beneficio()
                {
                    Beneficiados = new List<Konecta.Modelo.Konectado>(),
                    CantidadBeneficiados = 89,
                    Codigo = 2,
                    Descripcion = "Promocion Hoteles Sun Sol, ",
                    Empresa = empresa2,
                    Estatus = new Konecta.Modelo.Estatus(),
                    FechaCreacion = new DateTime(),
                    FechaInicio = new DateTime(),
                    FechaVencimiento = new DateTime(),
                    KonectsAdicionales = 10,
                    MediosDifusion = new List<Konecta.Modelo.MedioDifusion>() { new MedioDifusion() { Codigo = 1, Descripcion = "Ciudad Konecta Mobile", Contenido = new Contenido() { URL = "http://mobileservices.konecta.com.ve/konectamobileservice/konectamobileservice.svc/images/evento6.png" } } },
                    Regla = new Konecta.Modelo.Regla(),
                    TipoBeneficio = new Konecta.Modelo.TipoBeneficio(),
                    Titulo = "Promocion Hoteles Sun Sol",
                    UsuarioCreador = new Konecta.Modelo.Usuario()
                });
                beneficios.Add(new Konecta.Modelo.Beneficio()
                {
                    Beneficiados = new List<Konecta.Modelo.Konectado>(),
                    CantidadBeneficiados = 500,
                    Codigo = 3,
                    Descripcion = "Cupon de descuento en hamburguesa Big Mac",
                    Empresa = empresa3,
                    Estatus = new Konecta.Modelo.Estatus(),
                    FechaCreacion = new DateTime(),
                    FechaInicio = new DateTime(),
                    FechaVencimiento = new DateTime(),
                    KonectsAdicionales = 10,
                    MediosDifusion = new List<Konecta.Modelo.MedioDifusion>() { new MedioDifusion() { Codigo = 1, Descripcion = "Ciudad Konecta Mobile", Contenido = new Contenido() { URL = "http://mobileservices.konecta.com.ve/konectamobileservice/konectamobileservice.svc/images/evento7.png" } } },
                    Regla = new Konecta.Modelo.Regla(),
                    TipoBeneficio = new Konecta.Modelo.TipoBeneficio(),
                    Titulo = "Cupon Descuento McDonald",
                    UsuarioCreador = new Konecta.Modelo.Usuario()
                });
                beneficios.Add(new Konecta.Modelo.Beneficio()
                {
                    Beneficiados = new List<Konecta.Modelo.Konectado>(),
                    CantidadBeneficiados = 500,
                    Codigo = 3,
                    Descripcion = "Cupon de descuento en hamburguesa Big Mac",
                    Empresa = empresa3,
                    Estatus = new Konecta.Modelo.Estatus(),
                    FechaCreacion = new DateTime(),
                    FechaInicio = new DateTime(),
                    FechaVencimiento = new DateTime(),
                    KonectsAdicionales = 10,
                    MediosDifusion = new List<Konecta.Modelo.MedioDifusion>() { new MedioDifusion() { Codigo = 1, Descripcion = "Ciudad Konecta Mobile", Contenido = new Contenido() { URL = "http://mobileservices.konecta.com.ve/konectamobileservice/konectamobileservice.svc/images/evento8.png" } } },
                    Regla = new Konecta.Modelo.Regla(),
                    TipoBeneficio = new Konecta.Modelo.TipoBeneficio(),
                    Titulo = "Cupon Descuento McDonald",
                    UsuarioCreador = new Konecta.Modelo.Usuario()
                });


            }
            #endregion

            #region Promocion
            if (CodigoTipoBeneficio == 2)
            {
                beneficios.Add(new Konecta.Modelo.Beneficio()
                {
                    Beneficiados = new List<Konecta.Modelo.Konectado>(),
                    CantidadBeneficiados = 40,
                    Codigo = 1,
                    Descripcion = "Promocion Chivas Regal compra una botella de chivas regal y te regalamos otra",
                    Empresa = empresa1,
                    Estatus = new Konecta.Modelo.Estatus(),
                    FechaCreacion = new DateTime(),
                    FechaInicio = new DateTime(),
                    FechaVencimiento = new DateTime(),
                    KonectsAdicionales = 10,
                    MediosDifusion = new List<Konecta.Modelo.MedioDifusion>() { new MedioDifusion() { Codigo = 1, Descripcion = "Ciudad Konecta Mobile", Contenido = new Contenido() { URL = "http://mobileservices.konecta.com.ve/konectamobileservice/konectamobileservice.svc/images/promocion1.png" } } },
                    Regla = new Konecta.Modelo.Regla(),
                    TipoBeneficio = new Konecta.Modelo.TipoBeneficio(),
                    Titulo = "Promocion Chivas Regal",
                    UsuarioCreador = new Konecta.Modelo.Usuario()
                });

                beneficios.Add(new Konecta.Modelo.Beneficio()
                {
                    Beneficiados = new List<Konecta.Modelo.Konectado>(),
                    CantidadBeneficiados = 89,
                    Codigo = 2,
                    Descripcion = "Promocion Hoteles Sun Sol, ",
                    Empresa = empresa2,
                    Estatus = new Konecta.Modelo.Estatus(),
                    FechaCreacion = new DateTime(),
                    FechaInicio = new DateTime(),
                    FechaVencimiento = new DateTime(),
                    KonectsAdicionales = 10,
                    MediosDifusion = new List<Konecta.Modelo.MedioDifusion>() { new MedioDifusion() { Codigo = 1, Descripcion = "Ciudad Konecta Mobile", Contenido = new Contenido() { URL = "http://mobileservices.konecta.com.ve/konectamobileservice/konectamobileservice.svc/images/promocion2.png" } } },
                    Regla = new Konecta.Modelo.Regla(),
                    TipoBeneficio = new Konecta.Modelo.TipoBeneficio(),
                    Titulo = "Promocion Hoteles Sun Sol",
                    UsuarioCreador = new Konecta.Modelo.Usuario()
                });

                beneficios.Add(new Konecta.Modelo.Beneficio()
                {
                    Beneficiados = new List<Konecta.Modelo.Konectado>(),
                    CantidadBeneficiados = 500,
                    Codigo = 3,
                    Descripcion = "Cupon de descuento en hamburguesa Big Mac",
                    Empresa = empresa3,
                    Estatus = new Konecta.Modelo.Estatus(),
                    FechaCreacion = new DateTime(),
                    FechaInicio = new DateTime(),
                    FechaVencimiento = new DateTime(),
                    KonectsAdicionales = 10,
                    MediosDifusion = new List<Konecta.Modelo.MedioDifusion>() { new MedioDifusion() { Codigo = 1, Descripcion = "Ciudad Konecta Mobile", Contenido = new Contenido() { URL = "http://mobileservices.konecta.com.ve/konectamobileservice/konectamobileservice.svc/images/promocion3.png" } } },
                    Regla = new Konecta.Modelo.Regla(),
                    TipoBeneficio = new Konecta.Modelo.TipoBeneficio(),
                    Titulo = "Cupon Descuento McDonald",
                    UsuarioCreador = new Konecta.Modelo.Usuario()
                });

                beneficios.Add(new Konecta.Modelo.Beneficio()
                {
                    Beneficiados = new List<Konecta.Modelo.Konectado>(),
                    CantidadBeneficiados = 200,
                    Codigo = 4,
                    Descripcion = "Cupon de descuento en cualquier producto KFC",
                    Empresa = empresa4,
                    Estatus = new Konecta.Modelo.Estatus(),
                    FechaCreacion = new DateTime(),
                    FechaInicio = new DateTime(),
                    FechaVencimiento = new DateTime(),
                    KonectsAdicionales = 10,
                    MediosDifusion = new List<Konecta.Modelo.MedioDifusion>() { new MedioDifusion() { Codigo = 1, Descripcion = "Ciudad Konecta Mobile", Contenido = new Contenido() { URL = "http://mobileservices.konecta.com.ve/konectamobileservice/konectamobileservice.svc/images/promocion4.png" } } },
                    Regla = new Konecta.Modelo.Regla(),
                    TipoBeneficio = new Konecta.Modelo.TipoBeneficio(),
                    Titulo = "Cupon Descuento en KFC",
                    UsuarioCreador = new Konecta.Modelo.Usuario()
                });
                beneficios.Add(new Konecta.Modelo.Beneficio()
                {
                    Beneficiados = new List<Konecta.Modelo.Konectado>(),
                    CantidadBeneficiados = 200,
                    Codigo = 4,
                    Descripcion = "Cupon de descuento en cualquier producto KFC",
                    Empresa = empresa4,
                    Estatus = new Konecta.Modelo.Estatus(),
                    FechaCreacion = new DateTime(),
                    FechaInicio = new DateTime(),
                    FechaVencimiento = new DateTime(),
                    KonectsAdicionales = 10,
                    MediosDifusion = new List<Konecta.Modelo.MedioDifusion>() { new MedioDifusion() { Codigo = 1, Descripcion = "Ciudad Konecta Mobile", Contenido = new Contenido() { URL = "http://mobileservices.konecta.com.ve/konectamobileservice/konectamobileservice.svc/images/promocion5.png" } } },
                    Regla = new Konecta.Modelo.Regla(),
                    TipoBeneficio = new Konecta.Modelo.TipoBeneficio(),
                    Titulo = "Cupon Descuento en KFC",
                    UsuarioCreador = new Konecta.Modelo.Usuario()
                });
                beneficios.Add(new Konecta.Modelo.Beneficio()
                {
                    Beneficiados = new List<Konecta.Modelo.Konectado>(),
                    CantidadBeneficiados = 89,
                    Codigo = 2,
                    Descripcion = "Promocion Hoteles Sun Sol, ",
                    Empresa = empresa2,
                    Estatus = new Konecta.Modelo.Estatus(),
                    FechaCreacion = new DateTime(),
                    FechaInicio = new DateTime(),
                    FechaVencimiento = new DateTime(),
                    KonectsAdicionales = 10,
                    MediosDifusion = new List<Konecta.Modelo.MedioDifusion>() { new MedioDifusion() { Codigo = 1, Descripcion = "Ciudad Konecta Mobile", Contenido = new Contenido() { URL = "http://mobileservices.konecta.com.ve/konectamobileservice/konectamobileservice.svc/images/promocion6.png" } } },
                    Regla = new Konecta.Modelo.Regla(),
                    TipoBeneficio = new Konecta.Modelo.TipoBeneficio(),
                    Titulo = "Promocion Hoteles Sun Sol",
                    UsuarioCreador = new Konecta.Modelo.Usuario()
                });


            }
            #endregion

            return Ok(beneficios);
        }

    }
}
