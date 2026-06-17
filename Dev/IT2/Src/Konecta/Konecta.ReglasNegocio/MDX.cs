using Microsoft.AnalysisServices.AdomdClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;

namespace Konecta.ReglasNegocio
{
    partial class LogicaNegocio : ILogicaNegocio
    {
        #region Consultas MDX para Mercadeo

        public List<Konecta.Modelo.Cons_UnidxDescripcion> ObtenerConsumoxMarca_MDX(string pValores)
        {
            //List<string> lConsumos = new List<string>();
            //string QueryMDX = "SELECT NON EMPTY Hierarchize({DrilldownLevel({[DIM Productos].[Jerarquia Distribuidor x Marca].[ALL]},,,INCLUDE_CALC_MEMBERS)}) DIMENSION PROPERTIES PARENT_UNIQUE_NAME,HIERARCHY_UNIQUE_NAME ON COLUMNS  FROM [CuboOLAP_Konecta] WHERE ([Measures].[" + pValores + "]) CELL PROPERTIES VALUE, FORMAT_STRING, LANGUAGE, BACK_COLOR, FORE_COLOR, FONT_FLAGS";
            ////string QueryMDX = "SELECT NON EMPTY Hierarchize({DrilldownLevel({[DIM Productos].[Jerarquia x Marcas].[All]},,,INCLUDE_CALC_MEMBERS)}) DIMENSION PROPERTIES PARENT_UNIQUE_NAME,HIERARCHY_UNIQUE_NAME,[DIM Productos].[Jerarquia x Marcas].[Marca].[Id Distribuidorx Marca] ON COLUMNS  FROM [CuboOLAP_Konecta] WHERE ([Measures].[Consumos]) CELL PROPERTIES VALUE, FORMAT_STRING, LANGUAGE, BACK_COLOR, FORE_COLOR, FONT_FLAGS";

            //string XMLResultado = MDX_Query(QueryMDX);
            //XMLResultado = XMLResultado.Substring(XMLResultado.IndexOf("<CellData"));
            //XmlDocument xdoc = new XmlDocument();
            //xdoc.LoadXml(XMLResultado);
            //XmlNodeList celldata = xdoc.GetElementsByTagName("CellData");
            //XmlNodeList lista = ((XmlElement)celldata[0]).GetElementsByTagName("Cell");
            //foreach (XmlElement item in lista)
            //{
            //    XmlNodeList value = item.GetElementsByTagName("Value");
            //    lConsumos.Add(decimal.Parse(value[0].InnerText, NumberStyles.Float, CultureInfo.InvariantCulture).ToString("#.##"));
            //}
            //return lConsumos;

            List<Konecta.Modelo.Cons_UnidxDescripcion> lConsumosxMarca = new List<Konecta.Modelo.Cons_UnidxDescripcion>();
            string QueryMDX = "SELECT NON EMPTY Hierarchize({DrilldownLevel({[DIM Productos].[Jerarquia Distribuidor x Marca].[ALL]},,,INCLUDE_CALC_MEMBERS)}) DIMENSION PROPERTIES PARENT_UNIQUE_NAME,HIERARCHY_UNIQUE_NAME ON COLUMNS  FROM [CuboOLAP_Konecta] WHERE ([Measures].[" + pValores + "]) CELL PROPERTIES VALUE, FORMAT_STRING, LANGUAGE, BACK_COLOR, FORE_COLOR, FONT_FLAGS";
            //string QueryMDX = "SELECT NON EMPTY Hierarchize({DrilldownLevel({[DIM Productos].[Jerarquia x Marcas].[All]},,,INCLUDE_CALC_MEMBERS)}) DIMENSION PROPERTIES PARENT_UNIQUE_NAME,HIERARCHY_UNIQUE_NAME,[DIM Productos].[Jerarquia x Marcas].[Marca].[Id Distribuidorx Marca] ON COLUMNS  FROM [CuboOLAP_Konecta] WHERE ([Measures].[Consumos]) CELL PROPERTIES VALUE, FORMAT_STRING, LANGUAGE, BACK_COLOR, FORE_COLOR, FONT_FLAGS";
            CellSet cs = MDX_QueryCell(QueryMDX);

            var valor = cs.Cells[0].Value;

            TupleCollection tuplesOnColumns = cs.Axes[0].Set.Tuples;

            int i=0; 
            foreach (var column in tuplesOnColumns)
            {
                foreach (var member in column.Members)
                {
                    if (!member.Caption.Contains("All"))
                    {
                        Konecta.Modelo.Cons_UnidxDescripcion consumo = new Modelo.Cons_UnidxDescripcion();
                        if (cs.Cells[i].Value.ToString() != string.Empty)
                        {
                            consumo.Cons_Unid = decimal.Parse(cs.Cells[i].Value.ToString());
                        }
                        consumo.Descripcion = member.Caption;
                        lConsumosxMarca.Add(consumo);
                    }
                    i++;
                }
            }

            return lConsumosxMarca;
        }

        public decimal ObtenerConsumosxHoraxMarca_MDX(string pValores)
        {
            //string QueryMDX = "SELECT NON EMPTY Hierarchize({DrilldownLevel({[DIM Productos].[Jerarquia Distribuidor x Marca].[ALL]},,,INCLUDE_CALC_MEMBERS)}) DIMENSION PROPERTIES PARENT_UNIQUE_NAME,HIERARCHY_UNIQUE_NAME ON COLUMNS  FROM [CuboOLAP_Konecta] WHERE ([Measures].[" + pValores + "]) CELL PROPERTIES VALUE, FORMAT_STRING, LANGUAGE, BACK_COLOR, FORE_COLOR, FONT_FLAGS";
            string QueryMDX = "SELECT NON EMPTY Hierarchize({DrilldownLevel({[DIM Productos].[Jerarquia x Marcas].[ALL]},,,INCLUDE_CALC_MEMBERS)}) DIMENSION PROPERTIES PARENT_UNIQUE_NAME,HIERARCHY_UNIQUE_NAME ON COLUMNS  FROM [CuboOLAP_Konecta] WHERE ([Measures].[" + pValores + "]) CELL PROPERTIES VALUE, FORMAT_STRING, LANGUAGE, BACK_COLOR, FORE_COLOR, FONT_FLAGS";
            CellSet cs = MDX_QueryCell(QueryMDX);

            TupleCollection tuplesOnColumns = cs.Axes[0].Set.Tuples;

            int cantidadMarca=0;
            foreach (var column in tuplesOnColumns)
            {
                foreach (var member in column.Members)
                {
                    if (!member.Caption.Contains("All"))
                    {
                        cantidadMarca++;
                    }
                }
            }

            if (cs.Cells[0].Value != null)
            {
                decimal promedio = decimal.Parse(cs.Cells[0].Value.ToString())/cantidadMarca;
                promedio = promedio / 8760;
                return promedio;
            }

            return 0;

        }

        public List<Konecta.Modelo.Cons_UnidxDescripcion> ObtenerConsumosxRamo_MDX(string pValores)
        {
            //List<string> lConsumos = new List<string>();
            //string QueryMDX = "SELECT NON EMPTY Hierarchize({DrilldownLevel({[DIM Sucursales].[RamoEmpresa].[All]},,,INCLUDE_CALC_MEMBERS)}) DIMENSION PROPERTIES PARENT_UNIQUE_NAME,HIERARCHY_UNIQUE_NAME ON COLUMNS  FROM [CuboOLAP_Konecta] WHERE ([Measures].[" + pValores + "]) CELL PROPERTIES VALUE, FORMAT_STRING, LANGUAGE, BACK_COLOR, FORE_COLOR, FONT_FLAGS";

            //string XMLResultado = MDX_Query(QueryMDX);
            //XMLResultado = XMLResultado.Substring(XMLResultado.IndexOf("<CellData"));
            //XmlDocument xdoc = new XmlDocument();
            //xdoc.LoadXml(XMLResultado);
            //XmlNodeList celldata = xdoc.GetElementsByTagName("CellData");
            //XmlNodeList lista = ((XmlElement)celldata[0]).GetElementsByTagName("Cell");
            //foreach (XmlElement item in lista)
            //{
            //    //int i= 0;
            //    XmlNodeList value = item.GetElementsByTagName("Value");
            //    lConsumos.Add(decimal.Parse(value[0].InnerText, NumberStyles.Float, CultureInfo.InvariantCulture).ToString("#.##"));

            //}

            //return lConsumos;

            List<Konecta.Modelo.Cons_UnidxDescripcion> lConsumosxRamo = new List<Konecta.Modelo.Cons_UnidxDescripcion>();
            string QueryMDX = "SELECT NON EMPTY Hierarchize({DrilldownLevel({[DIM Sucursales].[RamoEmpresa].[All]},,,INCLUDE_CALC_MEMBERS)}) DIMENSION PROPERTIES PARENT_UNIQUE_NAME,HIERARCHY_UNIQUE_NAME ON COLUMNS  FROM [CuboOLAP_Konecta] WHERE ([Measures].[" + pValores + "]) CELL PROPERTIES VALUE, FORMAT_STRING, LANGUAGE, BACK_COLOR, FORE_COLOR, FONT_FLAGS";
            CellSet cs = MDX_QueryCell(QueryMDX);

            TupleCollection tuplesOnColumns = cs.Axes[0].Set.Tuples;

            int i = 0;
            foreach (var column in tuplesOnColumns)
            {
                foreach (var member in column.Members)
                {
                    if (!member.Caption.Contains("All"))
                    {
                        Konecta.Modelo.Cons_UnidxDescripcion consumo = new Modelo.Cons_UnidxDescripcion();
                        if (cs.Cells[i].Value.ToString() != string.Empty)
                        {
                            consumo.Cons_Unid = decimal.Parse(cs.Cells[i].Value.ToString());
                        }
                        consumo.Descripcion = member.Caption;
                        lConsumosxRamo.Add(consumo);
                    }
                    i++;
                }
            }

            return lConsumosxRamo;

        }

        public List<Konecta.Modelo.Cons_UnidxDescripcion> ObtenerConsumoxCompania_MDX(string pValores)
        {
            //List<string> lConsumos = new List<string>();
            //string QueryMDX = "SELECT NON EMPTY Hierarchize(DrilldownMember({{DrilldownLevel({[DIM Sucursales].[Jerarquia Empresa].[All]},,,INCLUDE_CALC_MEMBERS)}}, {[DIM Sucursales].[Jerarquia Empresa].[Ramo Empresa].&[1],[DIM Sucursales].[Jerarquia Empresa].[Ramo Empresa].&[2],[DIM Sucursales].[Jerarquia Empresa].[Ramo Empresa].&[3],[DIM Sucursales].[Jerarquia Empresa].[Ramo Empresa].&[4]},,,INCLUDE_CALC_MEMBERS)) DIMENSION PROPERTIES PARENT_UNIQUE_NAME,HIERARCHY_UNIQUE_NAME,[DIM Sucursales].[Jerarquia Empresa].[Empresa].[RamoEmpresa] ON COLUMNS  FROM [CuboOLAP_Konecta] WHERE ([Measures].[" + pValores + "]) CELL PROPERTIES VALUE, FORMAT_STRING, LANGUAGE, BACK_COLOR, FORE_COLOR, FONT_FLAGS";
            ////string QueryMDX = "SELECT NON EMPTY Hierarchize({DrilldownLevel({[DIM Productos].[Jerarquia x Marcas].[All]},,,INCLUDE_CALC_MEMBERS)}) DIMENSION PROPERTIES PARENT_UNIQUE_NAME,HIERARCHY_UNIQUE_NAME,[DIM Productos].[Jerarquia x Marcas].[Marca].[Id Distribuidorx Marca] ON COLUMNS  FROM [CuboOLAP_Konecta] WHERE ([Measures].[Consumos]) CELL PROPERTIES VALUE, FORMAT_STRING, LANGUAGE, BACK_COLOR, FORE_COLOR, FONT_FLAGS";

            //string XMLResultado = MDX_Query(QueryMDX);
            //XMLResultado = XMLResultado.Substring(XMLResultado.IndexOf("<CellData"));
            //XmlDocument xdoc = new XmlDocument();
            //xdoc.LoadXml(XMLResultado);
            //XmlNodeList celldata = xdoc.GetElementsByTagName("CellData");
            //XmlNodeList lista = ((XmlElement)celldata[0]).GetElementsByTagName("Cell");
            //foreach (XmlElement item in lista)
            //{
            //    XmlNodeList value = item.GetElementsByTagName("Value");
            //    lConsumos.Add(decimal.Parse(value[0].InnerText, NumberStyles.Float, CultureInfo.InvariantCulture).ToString("#.##"));
            //}
            //return lConsumos;

            List<Konecta.Modelo.Cons_UnidxDescripcion> lConsumosxCompania = new List<Konecta.Modelo.Cons_UnidxDescripcion>();
            string QueryMDX = "SELECT NON EMPTY Hierarchize(DrilldownMember({{DrilldownLevel({[DIM Sucursales].[Jerarquia Empresa].[All]},,,INCLUDE_CALC_MEMBERS)}}, {[DIM Sucursales].[Jerarquia Empresa].[Ramo Empresa].&[1],[DIM Sucursales].[Jerarquia Empresa].[Ramo Empresa].&[2],[DIM Sucursales].[Jerarquia Empresa].[Ramo Empresa].&[3],[DIM Sucursales].[Jerarquia Empresa].[Ramo Empresa].&[4]},,,INCLUDE_CALC_MEMBERS)) DIMENSION PROPERTIES PARENT_UNIQUE_NAME,HIERARCHY_UNIQUE_NAME,[DIM Sucursales].[Jerarquia Empresa].[Empresa].[RamoEmpresa] ON COLUMNS  FROM [CuboOLAP_Konecta] WHERE ([Measures].[" + pValores + "]) CELL PROPERTIES VALUE, FORMAT_STRING, LANGUAGE, BACK_COLOR, FORE_COLOR, FONT_FLAGS";
            CellSet cs = MDX_QueryCell(QueryMDX);

            TupleCollection tuplesOnColumns = cs.Axes[0].Set.Tuples;

            int i = 0;
            foreach (var column in tuplesOnColumns)
            {
                foreach (var member in column.Members)
                {
                    //Agregar a condición todos los ramos existentes
                    if (!member.Caption.Contains("All") && !member.Caption.Contains("RETAIL") && !member.Caption.Contains("SALUD") && !member.Caption.Contains("HOSPEDAJE") && !member.Caption.Contains("TRANSPORTE"))
                    {
                        Konecta.Modelo.Cons_UnidxDescripcion consumo = new Modelo.Cons_UnidxDescripcion();
                        if (cs.Cells[i].Value.ToString() != string.Empty)
                        {
                            consumo.Cons_Unid = decimal.Parse(cs.Cells[i].Value.ToString());
                        }
                        consumo.Descripcion = member.Caption;
                        lConsumosxCompania.Add(consumo);
                    }
                    i++;
                }
            }

            return lConsumosxCompania;
        }

        public decimal ObtenerConsumosxHoraxCompania_MDX(string pValores)
        {
            string QueryMDX = "SELECT NON EMPTY Hierarchize(DrilldownMember({{DrilldownLevel({[DIM Sucursales].[Jerarquia Empresa].[All]},,,INCLUDE_CALC_MEMBERS)}}, {[DIM Sucursales].[Jerarquia Empresa].[Ramo Empresa].&[1],[DIM Sucursales].[Jerarquia Empresa].[Ramo Empresa].&[2],[DIM Sucursales].[Jerarquia Empresa].[Ramo Empresa].&[3],[DIM Sucursales].[Jerarquia Empresa].[Ramo Empresa].&[4]},,,INCLUDE_CALC_MEMBERS)) DIMENSION PROPERTIES PARENT_UNIQUE_NAME,HIERARCHY_UNIQUE_NAME,[DIM Sucursales].[Jerarquia Empresa].[Empresa].[RamoEmpresa] ON COLUMNS  FROM [CuboOLAP_Konecta] WHERE ([Measures].[" + pValores + "]) CELL PROPERTIES VALUE, FORMAT_STRING, LANGUAGE, BACK_COLOR, FORE_COLOR, FONT_FLAGS";
            CellSet cs = MDX_QueryCell(QueryMDX);

            TupleCollection tuplesOnColumns = cs.Axes[0].Set.Tuples;

            int cantidadCompania = 0;
            foreach (var column in tuplesOnColumns)
            {
                foreach (var member in column.Members)
                {
                    if (!member.Caption.Contains("All"))
                    {
                        cantidadCompania++;
                    }
                }
            }

            if (cs.Cells[0].Value != null)
            {
                decimal promedio = decimal.Parse(cs.Cells[0].Value.ToString())/cantidadCompania;
                promedio = promedio / 8760;
                return promedio;
            }

            return 0;

        }

        public List<string> ObtenerConsumosxRamoxTrimestre_MDX(string pValores)
        {

            List<string> lConsumos = new List<string>();
            string QueryMDX = "SELECT NON EMPTY Hierarchize({DrilldownLevel({[DIM Sucursales].[RamoEmpresa].[All]},,,INCLUDE_CALC_MEMBERS)}) DIMENSION PROPERTIES PARENT_UNIQUE_NAME,HIERARCHY_UNIQUE_NAME ON COLUMNS  FROM [CuboOLAP_Konecta] WHERE ([Measures].[" + pValores + "]) CELL PROPERTIES VALUE, FORMAT_STRING, LANGUAGE, BACK_COLOR, FORE_COLOR, FONT_FLAGS";

            string XMLResultado = MDX_Query(QueryMDX);
            XMLResultado = XMLResultado.Substring(XMLResultado.IndexOf("<CellData"));
            XmlDocument xdoc = new XmlDocument();
            xdoc.LoadXml(XMLResultado);
            XmlNodeList celldata = xdoc.GetElementsByTagName("CellData");
            XmlNodeList lista = ((XmlElement)celldata[0]).GetElementsByTagName("Cell");
            foreach (XmlElement item in lista)
            {
                //int i= 0;
                XmlNodeList value = item.GetElementsByTagName("Value");
                lConsumos.Add(decimal.Parse(value[0].InnerText, NumberStyles.Float, CultureInfo.InvariantCulture).ToString("#.##"));

            }

            return lConsumos;


        }

        public long ObtenerCantidadClientes_MDX(string pValores)
        {
            //List<string> lConsumos = new List<string>();
            ////string QueryMDX = "SELECT NON EMPTY Hierarchize({DrilldownLevel({[DIM_Clientes].[Id Cliente].[All]},,,INCLUDE_CALC_MEMBERS)}) DIMENSION PROPERTIES PARENT_UNIQUE_NAME,HIERARCHY_UNIQUE_NAME,[DIM_Clientes].[Id Cliente].[Nombres] ON COLUMNS  FROM [CuboOLAP_Konecta] WHERE ([Measures].[Unidades]) CELL PROPERTIES VALUE, FORMAT_STRING, LANGUAGE, BACK_COLOR, FORE_COLOR, FONT_FLAGS";
            //string QueryMDX = "  SELECT NON EMPTY {[DIM_Clientes].[Numero Documento]} ON COLUMNS FROM [CuboOLAP_Konecta]";

            //string XMLResultado = MDX_Query(QueryMDX);
            //XMLResultado = XMLResultado.Substring(XMLResultado.IndexOf("<CellData"));
            //XmlDocument xdoc = new XmlDocument();
            //xdoc.LoadXml(XMLResultado);
            //XmlNodeList celldata = xdoc.GetElementsByTagName("CellData");
            //XmlNodeList lista = ((XmlElement)celldata[0]).GetElementsByTagName("Cell");
            //foreach (XmlElement item in lista)
            //{
            //    XmlNodeList value = item.GetElementsByTagName("Value");
            //    lConsumos.Add(decimal.Parse(value[0].InnerText, NumberStyles.Float, CultureInfo.InvariantCulture).ToString("#.##"));
            //}
            //return decimal.Parse(lConsumos[0].ToString());
            ;
            string QueryMDX = "WITH MEMBER [Measures].[Cantidad] AS [DIM_Clientes].[Numero Documento].Members.Count SELECT {[Measures].[Cantidad]} ON COLUMNS FROM [CuboOLAP_Konecta]";
            CellSet cs = MDX_QueryCell(QueryMDX);

            if (cs.Cells[0].Value != null)
            {
                return long.Parse(cs.Cells[0].Value.ToString());
            }

            return 0;
        }

        public List<Modelo.Konectado> ObtenerPersonasSeleccionadas_MDX(string pConsulta)
        {
            List<Modelo.Konectado> lista = AD.ObtenerPersonasSeleccionadas_MDX(pConsulta);
            return lista;
            //AD.

            //TupleCollection tuplesOnColumns = MDX_QueryTuplas(pConsulta);

            //List<Konecta.Modelo.Konectado> lPersonas = new List<Modelo.Konectado>();
            //string cadena = string.Empty;
            //int i = 0, contadorColumn=0;
            //string[] auxCaption = null;
            //foreach (var column in tuplesOnColumns) 
            //{
            //    auxCaption = new string[column.Members.Count]; 
            //    foreach (var member in column.Members)
            //    {
            //        if (!member.Caption.Contains("All"))
            //        {
            //            auxCaption[i] = column.Members[i].Caption;
            //            contadorColumn++;
            //        }
            //        i++;
            //    }
            //    i=0;
            //        if (contadorColumn == column.Members.Count)
            //        {
            //            Konecta.Modelo.Konectado persona= new Modelo.Konectado();
            //            if (column.Members.Count == 3)
            //            {
            //                persona.NumeroDocumento = auxCaption[0].ToString();
            //                persona.NombreUsuario = auxCaption[1].ToString();
            //                persona.Apellidos = auxCaption[2].ToString();
            //                lPersonas.Add(persona);
            //            }
            //        }
            //        contadorColumn = 0;
            //        auxCaption = null;
                
            //}

            //return lPersonas;

            

            
        }

        #endregion

        #region ConsultasGenericas

        public string ObtenerMDXConsulta(string sMDX)
        {
            try
            {
                string xml = MDX_Query(sMDX);
                return xml;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Interpreta el contenido del XML arrojado por la consulta MDX y lo devuelve com un Dataset
        /// </summary>
        /// <param name="sMDX">la consulta MDX a ejecutar</param>
        /// <returns>Dataset</returns>
        public DataSet ObtenerDatasetResultadoMDX(string sMDX)
        {
            string sResultado = ObtenerMDXConsulta(sMDX);

            if (sResultado == string.Empty) return null;

            int inicioBusqueda = 0;
            int finBusqueda = 0;
            int ultimaPosicion = 0;

            string auxBuscaTexto = @"name=""Axis0"">";
            string auxTextoFinBusqueda = @"</AxisInfo>";

            inicioBusqueda = sResultado.IndexOf(auxBuscaTexto, inicioBusqueda);
            inicioBusqueda += auxBuscaTexto.Length;
            auxBuscaTexto = @"<HierarchyInfo name=""";

            inicioBusqueda = sResultado.IndexOf(auxBuscaTexto, inicioBusqueda) + auxBuscaTexto.Length;
            ultimaPosicion = sResultado.IndexOf(auxTextoFinBusqueda, inicioBusqueda);

            List<string> sDimensionesEvaluadas = new List<string>();
            while (inicioBusqueda > 0 && inicioBusqueda < ultimaPosicion)
            {
                finBusqueda = sResultado.IndexOf("<UName", inicioBusqueda) - 1;
                sDimensionesEvaluadas.Add(sResultado.Substring(inicioBusqueda, (finBusqueda - inicioBusqueda) - 1));
                inicioBusqueda = sResultado.IndexOf(auxBuscaTexto, finBusqueda) + auxBuscaTexto.Length;
            }

            auxBuscaTexto = @"<Tuples>";
            auxTextoFinBusqueda = @"</Tuples>";
            inicioBusqueda = sResultado.IndexOf(auxBuscaTexto, finBusqueda);
            ultimaPosicion = sResultado.IndexOf(auxBuscaTexto, finBusqueda);
            List<string> sCaptions = new List<string>();
            foreach (string dimen in sDimensionesEvaluadas)
            {
                while (true)
                {
                    
                }
            }

            return new DataSet();
        }

        #endregion

        #region Consultas MDX para BI-Read

        

        public List<string> ObtenerConsumoxDiaSemanaxMarcaxProducto(string pFecha, string Empresa, string pValor)
        {

            List<string> lConsumos = new List<string>();
            string QueryMDX = "SELECT NON EMPTY Hierarchize({DrilldownLevel({[DIM_Semana].[DiaSemana].[All]},,,INCLUDE_CALC_MEMBERS)}) DIMENSION PROPERTIES PARENT_UNIQUE_NAME,HIERARCHY_UNIQUE_NAME ON COLUMNS , NON EMPTY CrossJoin(Hierarchize({DrilldownLevel({[DIM Productos].[Id Distribuidorx Marca].[All]},,,INCLUDE_CALC_MEMBERS)}), Hierarchize({DrilldownLevel({[DIM Productos].[Jerarquia x Marcas].[All]},,,INCLUDE_CALC_MEMBERS)})) DIMENSION PROPERTIES PARENT_UNIQUE_NAME,HIERARCHY_UNIQUE_NAME,[DIM Productos].[Jerarquia x Marcas].[Marca].[Id Distribuidorx Marca] ON ROWS  FROM (SELECT ({[DIM Productos].[Id Distribuidorx Marca].&[" + Empresa + "]}) ON COLUMNS  FROM [CuboOLAP_Konecta]) WHERE ([Measures].[" + pValor + "]) CELL PROPERTIES VALUE, FORMAT_STRING, LANGUAGE, BACK_COLOR, FORE_COLOR, FONT_FLAGS";

            string XMLResultado = MDX_Query(QueryMDX);
            XMLResultado = XMLResultado.Substring(XMLResultado.IndexOf("<CellData"));
            XmlDocument xdoc = new XmlDocument();
            xdoc.LoadXml(XMLResultado);
            XmlNodeList celldata = xdoc.GetElementsByTagName("CellData");
            XmlNodeList lista = ((XmlElement)celldata[0]).GetElementsByTagName("Cell");
            foreach (XmlElement item in lista)
            {
                //int i= 0;
                XmlNodeList value = item.GetElementsByTagName("Value");
                lConsumos.Add(decimal.Parse(value[0].InnerText, NumberStyles.Float, CultureInfo.InvariantCulture).ToString("#.##"));

            }

            return lConsumos;


        }

        public List<string> ObtenerConsumoxDiaSemanaxMarcaxEmpresa(string pFecha, string Empresa, string pValor)
        {

            List<string> lConsumos = new List<string>();
            string QueryMDX = "SELECT NON EMPTY CrossJoin(Hierarchize({DrilldownLevel({[DIM Productos].[Id Distribuidorx Marca].[All]},,,INCLUDE_CALC_MEMBERS)}), Hierarchize({DrilldownLevel({[DIM Sucursales].[Empresa].[All]},,,INCLUDE_CALC_MEMBERS)})) DIMENSION PROPERTIES PARENT_UNIQUE_NAME,HIERARCHY_UNIQUE_NAME,[DIM Sucursales].[Empresa].[Empresa].[RamoEmpresa] ON COLUMNS  FROM (SELECT ({[DIM Productos].[Id Distribuidorx Marca].&[" + Empresa + "]}) ON COLUMNS  FROM [CuboOLAP_Konecta]) WHERE ([DIM_Tiempo].[Year -  Half Year -  Quarter -  Month -  Date].[All],[Measures].[" + pValor + "]) CELL PROPERTIES VALUE, FORMAT_STRING, LANGUAGE, BACK_COLOR, FORE_COLOR, FONT_FLAGS";

            string XMLResultado = MDX_Query(QueryMDX);
            XMLResultado = XMLResultado.Substring(XMLResultado.IndexOf("<CellData"));
            XmlDocument xdoc = new XmlDocument();
            xdoc.LoadXml(XMLResultado);
            XmlNodeList celldata = xdoc.GetElementsByTagName("CellData");
            XmlNodeList lista = ((XmlElement)celldata[0]).GetElementsByTagName("Cell");
            foreach (XmlElement item in lista)
            {
                //int i= 0;
                try
                {
                    XmlNodeList value = item.GetElementsByTagName("Value");
                    lConsumos.Add(decimal.Parse(value[0].InnerText, NumberStyles.Float, CultureInfo.InvariantCulture).ToString("#.##"));
                }
                catch (Exception)
                {

                }


            }

            return lConsumos;


        }

        public List<string> ObtenerConsumoxDiaSemanaxMarcaxSucursal(string pFecha, string Empresa, string pValor)
        {

            List<string> lConsumos = new List<string>();
            string QueryMDX = "SELECT NON EMPTY Hierarchize({DrilldownLevel({[DIM_Semana].[DiaSemana].[All]},,,INCLUDE_CALC_MEMBERS)}) DIMENSION PROPERTIES PARENT_UNIQUE_NAME,HIERARCHY_UNIQUE_NAME ON COLUMNS , NON EMPTY CrossJoin(Hierarchize({DrilldownLevel({[DIM Productos].[Id Distribuidorx Marca].[All]},,,INCLUDE_CALC_MEMBERS)}), Hierarchize({DrilldownLevel({[DIM Productos].[Jerarquia x Marcas].[All]},,,INCLUDE_CALC_MEMBERS)})) DIMENSION PROPERTIES PARENT_UNIQUE_NAME,HIERARCHY_UNIQUE_NAME,[DIM Productos].[Jerarquia x Marcas].[Marca].[Id Distribuidorx Marca] ON ROWS  FROM (SELECT ({[DIM Productos].[Id Distribuidorx Marca].&[" + Empresa + "]}) ON COLUMNS  FROM [CuboOLAP_Konecta]) WHERE ([Measures].[" + pValor + "]) CELL PROPERTIES VALUE, FORMAT_STRING, LANGUAGE, BACK_COLOR, FORE_COLOR, FONT_FLAGS";

            string XMLResultado = MDX_Query(QueryMDX);
            XMLResultado = XMLResultado.Substring(XMLResultado.IndexOf("<CellData"));
            XmlDocument xdoc = new XmlDocument();
            xdoc.LoadXml(XMLResultado);
            XmlNodeList celldata = xdoc.GetElementsByTagName("CellData");
            XmlNodeList lista = ((XmlElement)celldata[0]).GetElementsByTagName("Cell");
            foreach (XmlElement item in lista)
            {
                //int i= 0;
                XmlNodeList value = item.GetElementsByTagName("Value");
                lConsumos.Add(decimal.Parse(value[0].InnerText, NumberStyles.Float, CultureInfo.InvariantCulture).ToString("#.##"));

            }

            return lConsumos;


        }

        //SELECT NON EMPTY CrossJoin(Hierarchize({DrilldownLevel({[DIM Productos].[Id Distribuidorx Marca].[All]},,,INCLUDE_CALC_MEMBERS)}), Hierarchize({DrilldownLevel({[DIM_Hora].[Horas].[All]},,,INCLUDE_CALC_MEMBERS)})) DIMENSION PROPERTIES PARENT_UNIQUE_NAME,HIERARCHY_UNIQUE_NAME ON COLUMNS  FROM (SELECT ({[DIM Productos].[Id Distribuidorx Marca].&[1]},{[DIM_Hora].[Horas].&[20], [DIM_Hora].[Horas].&[19], [DIM_Hora].[Horas].&[18], [DIM_Hora].[Horas].&[17], [DIM_Hora].[Horas].&[16], [DIM_Hora].[Horas].&[15], [DIM_Hora].[Horas].&[14], [DIM_Hora].[Horas].&[13], [DIM_Hora].[Horas].&[12], [DIM_Hora].[Horas].&[11], [DIM_Hora].[Horas].&[10], [DIM_Hora].[Horas].&[9]}) ON COLUMNS  FROM [CuboOLAP_Konecta]) WHERE ([DIM_Tiempo].[Year -  Half Year -  Quarter -  Month -  Date].[All],[Measures].[Consumos]) CELL PROPERTIES VALUE, FORMAT_STRING, LANGUAGE, BACK_COLOR, FORE_COLOR, FONT_FLAGS

        
        public DateTime ObtenerDomingoAnterior(DateTime fecha)
        {
            try
            {
                int dia = Convert.ToInt32(fecha.DayOfWeek);
                DateTime fechaInicioSemana = fecha.AddDays((dia) * (-1));
                return fechaInicioSemana;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }


        public DateTime ObtenerPrimerDiaMesAnterior(DateTime fechatemp)
        {
            DateTime fecha1 = new DateTime(fechatemp.Year, fechatemp.Month, 1);
            fecha1 = fecha1.AddMonths(-1);
            return fecha1;
        }

        public List<Modelo.Cons_UnidxDescripcion> ObtenerConsumoxDiaSemanaxAliado(int pcodigoMarca, int ptiempo, string pvalor)
        {
            DateTime domingoanterior;
            List<Modelo.Cons_UnidxDescripcion> ListaConsumos = new List<Modelo.Cons_UnidxDescripcion>();
            switch (ptiempo)
            {
                case 1:
                    domingoanterior = ObtenerDomingoAnterior(DateTime.Today.AddYears(-1).AddDays(-7));
                    ListaConsumos = AD.ObtenerConsumoxDiaSemanaxMarcax1Semana(pcodigoMarca, pvalor, domingoanterior.ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"));
                    break;
                case 2:
                    domingoanterior = ObtenerDomingoAnterior(DateTime.Today.AddYears(-1).AddDays(-14));
                    ListaConsumos = AD.ObtenerConsumoxDiaSemanaxMarcax2Semanas(pcodigoMarca, pvalor, domingoanterior.ToString(), domingoanterior.ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"));
                    break;
                case 3:
                    domingoanterior = ObtenerPrimerDiaMesAnterior(DateTime.Today);
                    ListaConsumos = AD.ObtenerConsumoxDiaSemanaxMarcax1Mes(pcodigoMarca, pvalor, domingoanterior.ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"));
                break;
            }
            return ListaConsumos;
        }

        public List<Modelo.Cons_UnidxDescripcion> ObtenerConsumoxDiaSemanaxSocio(int pcodigoEmpresa, int ptiempo, string pvalor)
        {
            DateTime domingoanterior;
            List<Modelo.Cons_UnidxDescripcion> ListaConsumos = new List<Modelo.Cons_UnidxDescripcion>();
            switch (ptiempo)
            {
                case 1:
                    domingoanterior = ObtenerDomingoAnterior(DateTime.Today.AddDays(-7));
                    ListaConsumos = AD.ObtenerConsumoxDiaSemanaxEmpresax1Semana(pcodigoEmpresa, pvalor, domingoanterior.ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"));
                    break;
                case 2:
                    domingoanterior = ObtenerDomingoAnterior(DateTime.Today.AddDays(-7));
                    DateTime domingoanterior2 = ObtenerDomingoAnterior(domingoanterior.AddDays(-7));
                    ListaConsumos = AD.ObtenerConsumoxDiaSemanaxEmpresax2Semanas(pcodigoEmpresa, pvalor, domingoanterior.ToString(), domingoanterior2.ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"));
                    break;
                case 3:
                    domingoanterior = ObtenerPrimerDiaMesAnterior(DateTime.Today);
                    ListaConsumos = AD.ObtenerConsumoxDiaSemanaxEmpresax1Mes(pcodigoEmpresa, pvalor, domingoanterior.ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"));
                    break;
            }
            return ListaConsumos;
        }

        /// <summary>
        /// Retorna lista de totales de unidades/bs agrupadas por hora de los Aliados(Marcas)
        /// </summary>
        /// <param name="pcodigoMarca"></param>
        /// <param name="ptiempo">1 = 1 semana, 2 = 2 semanas, 3 = 1 mes</param>
        /// <param name="pvalorMedido"></param>
        /// <returns></returns>
        public List<Modelo.Cons_UnidxDescripcion> ObtenerConsumoxHoraxAliado(int pcodigoMarca, int ptiempo, string pvalorMedido)
        {
            DateTime fechapruebas = DateTime.Today.AddYears(-1).AddMonths(-2);
            DateTime domingoanterior;
            List<Modelo.Cons_UnidxDescripcion> ListaConsumos = new List<Modelo.Cons_UnidxDescripcion>();
            switch (ptiempo)
            {
                case 1:
                    //domingoanterior = ObtenerDomingoAnterior(DateTime.Today.AddDays(-7));
                    //temp
                    
                    //OJO CAMBIO 22 de enero para pruebas
                    //domingoanterior = ObtenerDomingoAnterior(DateTime.Today.AddYears(-1).AddDays(-7));
                    domingoanterior = ObtenerDomingoAnterior(fechapruebas.AddDays(-7));

                    //end Temp
                    ListaConsumos = AD.ObtenerConsumoxHoraxMarca1Semana(pcodigoMarca, domingoanterior.ToString("yyyy-MM-ddT00:00:00"), pvalorMedido);
                    break;
                case 2:
                    //domingoanterior = ObtenerDomingoAnterior(DateTime.Today.AddDays(-7));

                    //OJO CAMBIO 22 de enero para pruebas
                    //domingoanterior = ObtenerDomingoAnterior(DateTime.Today.AddYears(-1).AddDays(-7));
                    domingoanterior = ObtenerDomingoAnterior(fechapruebas.AddDays(-7));
                    DateTime domingoanterior2 = ObtenerDomingoAnterior(domingoanterior.AddDays(-7));
                    ListaConsumos = AD.ObtenerConsumoxHoraxMarca2Semanas(pcodigoMarca, domingoanterior.ToString("yyyy-MM-ddT00:00:00"), domingoanterior2.ToString("yyyy-MM-ddT00:00:00"), pvalorMedido);
                    break;
                case 3:
                    //domingoanterior = ObtenerPrimerDiaMesAnterior(DateTime.Today);

                    //OJO CAMBIO 22 de enero para pruebas
                    //domingoanterior = ObtenerPrimerDiaMesAnterior(DateTime.Today.AddYears(-1));
                    domingoanterior = ObtenerPrimerDiaMesAnterior(fechapruebas);
                    ListaConsumos = AD.ObtenerConsumoxHoraxMarca1Mes(pcodigoMarca, domingoanterior.ToString("yyyy-MM-ddT00:00:00"), pvalorMedido);
                    break;
            }


            return ListaConsumos;

        }

        /// <summary>
        /// Retorna lista de totales de unidades/bs agrupadas por hora de los Socio(Empresas)
        /// </summary>
        /// <param name="pcodigoMarca"></param>
        /// <param name="ptiempo">1 = 1 semana, 2 = 2 semanas, 3 = 1 mes</param>
        /// <param name="pvalorMedido"></param>
        /// <returns></returns>
        public List<Modelo.Cons_UnidxDescripcion> ObtenerConsumoxHoraxSocio(int pcodigoSocio, int ptiempo, string pvalorMedido)
        {

            DateTime fechapruebas = DateTime.Today.AddYears(-1).AddMonths(-2);
            DateTime domingoanterior;
            List<Modelo.Cons_UnidxDescripcion> ListaConsumos = new List<Modelo.Cons_UnidxDescripcion>();
            switch (ptiempo)
            {
                case 1:
                    //domingoanterior = ObtenerDomingoAnterior(DateTime.Today.AddDays(-7));
                    //temp

                    //OJO ENERO
                    //domingoanterior = ObtenerDomingoAnterior(DateTime.Today.AddYears(-1).AddDays(-7));
                    domingoanterior = ObtenerDomingoAnterior(fechapruebas.AddDays(-7));
                    
                    //end Temp
                    ListaConsumos = AD.ObtenerConsumoxHoraxSocio1Semana(pcodigoSocio, domingoanterior.ToString("yyyy-MM-ddT00:00:00"), pvalorMedido);
                    break;
                case 2:
                    //domingoanterior = ObtenerDomingoAnterior(DateTime.Today.AddDays(-7));


                    //OJO
                    //domingoanterior = ObtenerDomingoAnterior(DateTime.Today.AddYears(-1).AddDays(-7));
                    domingoanterior = ObtenerDomingoAnterior(fechapruebas.AddDays(-7));
                    DateTime domingoanterior2 = ObtenerDomingoAnterior(domingoanterior.AddDays(-7));
                    ListaConsumos = AD.ObtenerConsumoxHoraxSocio2Semanas(pcodigoSocio, domingoanterior.ToString("yyyy-MM-ddT00:00:00"), domingoanterior2.ToString("yyyy-MM-ddT00:00:00"), pvalorMedido);
                    break;
                case 3:
                    //domingoanterior = ObtenerPrimerDiaMesAnterior(DateTime.Today);

                    //OJO
                    //domingoanterior = ObtenerPrimerDiaMesAnterior(DateTime.Today.AddYears(-1));
                    domingoanterior = ObtenerPrimerDiaMesAnterior(fechapruebas);
                    ListaConsumos = AD.ObtenerConsumoxHoraxSocio1Mes(pcodigoSocio, domingoanterior.ToString("yyyy-MM-ddT00:00:00"), pvalorMedido);
                    break;
            }


            return ListaConsumos;

        }

        #endregion

        #region Patrones de Consumo
        public DataSet ObtenerPatronConsumoProducto(DateTime fechaini, DateTime fechafin, int codproducto)
        {
            try
            {
                svcAccesoDatos.AccesoDatosClient accesodatos = new svcAccesoDatos.AccesoDatosClient();
                DataSet ds = accesodatos.ObtenerPatronesConsumoxProducto(new DateTime(2013, 9, 01), new DateTime(2013, 12, 31), codproducto, 4);
                return ds;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public DataSet ObtenerProductosMarcaDistribuidora(int idmarcadistribuidora)
        {
            try
            {
                svcAccesoDatos.AccesoDatosClient accesodatos = new svcAccesoDatos.AccesoDatosClient();
                DataSet ds = accesodatos.ObtenerProductosMarcasDistribuidoras(idmarcadistribuidora);
                return ds;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public DataSet ObtenerMarcaDistribuidora(int idmarcadistribuidora)
        {
            try
            {
                svcAccesoDatos.AccesoDatosClient accesodatos = new svcAccesoDatos.AccesoDatosClient();
                DataSet ds = accesodatos.ObtenerMarcasxDistribuidor(idmarcadistribuidora);
                return ds;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public DataSet ObtenerDetalleCategoriasPatron(int codcategoria, int periodo, int idproducto, int idpatron)
        {
            try
            {
                svcAccesoDatos.AccesoDatosClient accesodatos = new svcAccesoDatos.AccesoDatosClient();
                DataSet ds = accesodatos.ObtenerDetalleCategorias(codcategoria, periodo, idproducto, idpatron);
                return ds;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public DataSet ObtenerListaJsonPeronasPatron(string categorias)
        {
            try
            {
                svcAccesoDatos.AccesoDatosClient accesodatos = new svcAccesoDatos.AccesoDatosClient();
                DataSet json = accesodatos.ObtenerClienteMicrosegmentacion(categorias);
                return json;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public DataSet ObtenerPatrones(int periodo)
        {
            try
            {
                svcAccesoDatos.AccesoDatosClient accesodatos = new svcAccesoDatos.AccesoDatosClient();
                DataSet json = accesodatos.ObtenerPatrones(periodo, 20);
                return json;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public DataSet ObtenerPatronesDetalles(int periodo, int idpatron, int idcategoria)
        {
            try
            {
                svcAccesoDatos.AccesoDatosClient accesodatos = new svcAccesoDatos.AccesoDatosClient();
                DataSet json = accesodatos.ObtenerPatronesDetalleCategoria(idcategoria, periodo, idpatron);
                return json;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion

        #region Consultas a BI01

        private string MDX_Query(string pQuery)
        {
            try
            {
                AdomdConnection conn = new AdomdConnection("Data Source=DIGITALESBI01.DIGITALES2008.COM;Catalog=Konecta_DWH");
                conn.Open();
                AdomdCommand cmd = new AdomdCommand(pQuery, conn);
                System.Xml.XmlReader rd = cmd.ExecuteXmlReader();
                string reader = rd.ReadInnerXml();
                return reader;

            }
            catch (Exception e)
            {

                return e.InnerException.Message.ToString();
            }

        }

        private TupleCollection MDX_QueryTuplas(string pQuery)
        {
            try
            {
                AdomdConnection conn = new AdomdConnection("Data Source=konectabi01.gstserv02.com; Id=rvillarroel@gstserv02.com; Password=Konecta2015;Catalog=Konecta_DWH");
                conn.Open();
                AdomdCommand cmd = new AdomdCommand();
                cmd.Connection = conn;
                cmd.CommandText = pQuery;
                CellSet cs = cmd.ExecuteCellSet();
                TupleCollection tuplesOnColumns = cs.Axes[0].Set.Tuples;
                return tuplesOnColumns;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private CellSet MDX_QueryCell(string pQuery)
        {
            try
            {
                AdomdConnection conn = new AdomdConnection("Data Source=DIGITALESBI01.DIGITALES2008.COM;Catalog=Konecta_DWH");
                conn.Open();
                AdomdCommand cmd = new AdomdCommand();
                cmd.Connection = conn;
                cmd.CommandText = pQuery;
                CellSet cs = cmd.ExecuteCellSet();
                return cs;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion


    }
}
