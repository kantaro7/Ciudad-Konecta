using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Xml;

namespace Konecta.AccesoDatos
{
    public static class DataMap
    {
        

        /// <summary>
        /// Convert an IList&lt;T&gt; into a DataTable schema
        /// </summary>
        public static DataTable CreateDataTable<T>() where T : class
        {
            Type objType = typeof(T);
            DataTable table = new DataTable(objType.Name);
            PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(objType);
            foreach (PropertyDescriptor property in properties)
            {
                Type propertyType = property.PropertyType;
                if (!CanUseType(propertyType)) continue; //shallow only

                //nullables must use underlying types
                if (propertyType.IsGenericType && propertyType.GetGenericTypeDefinition() == typeof(Nullable<>))
                    propertyType = Nullable.GetUnderlyingType(propertyType);
                //enums also need special treatment
                if (propertyType.IsEnum)
                    propertyType = Enum.GetUnderlyingType(propertyType); //probably Int32
                //if you have nested application classes, they just get added. Check if this is valid?
                Debug.WriteLine("table.Columns.Add(\"" + property.Name + "\", typeof(" + propertyType.Name + "));");
                table.Columns.Add(property.Name, propertyType);
            }
            return table;
        }

        /// <summary>
        /// Convert an IList&lt;T&gt; into a DataTable
        /// </summary>
        /// <example><code>
        /// IList&lt;Person&gt; people = new List&lt;Person&gt;
        ///    {
        ///        new Person { Id= 1, DoB = DateTime.Now, Name = "Bob", Sex = Person.Sexes.Male }
        ///    };
        /// DataTable dt = DataUtil.ConvertToDataTable(people);
        /// </code></example>
        public static DataTable ConvertToDataTable<T>(IList<T> list) where T : class
        {
            DataTable table = CreateDataTable<T>();
            Type objType = typeof(T);
            PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(objType);
            //Debug.WriteLine("foreach (" + objType.Name + " item in list) {");
            foreach (T item in list)
            {
                DataRow row = table.NewRow();
                foreach (PropertyDescriptor property in properties)
                {
                    if (!CanUseType(property.PropertyType)) continue; //shallow only
                    //Debug.WriteLine("row[\"" + property.Name + "\"] = item." + property.Name + "; //.HasValue ? (object)item." + property.Name + ": DBNull.Value;");
                    row[property.Name] = property.GetValue(item) ?? DBNull.Value; //can't use null
                }
                Debug.WriteLine("//===");
                table.Rows.Add(row);
            }
            return table;
        }

        private static bool CanUseType(Type propertyType)
        {
            //only strings and value types
            if (propertyType.IsArray) return false;
            if (!propertyType.IsValueType && propertyType != typeof(string)) return false;
            return true;
        }

        /// <summary>
        /// Convert DataTable to IList&lt;T&gt;. Some column names should match property names- or you'll have a list of empty T entities.
        /// </summary>
        /// <example><code>
        /// IList&lt;Person&gt; people = new List&lt;Person&gt;
        ///    {
        ///        new Person { Id= 1, DoB = DateTime.Now, Name = "Bob", Sex = Person.Sexes.Male }
        ///    };
        /// DataTable dt = DataUtil.ConvertToDataTable(people);
        /// IList&lt;Person&gt; people2 = DataUtil.ConvertToList&lt;Person&gt;(dt); //round trip
        /// //Note that people2 is a list of cloned Person objects
        /// </code></example>
        public static List<T> ConvertToList<T>(DataTable dt) where T : class, new()
        {
            if (dt == null || dt.Rows.Count == 0) return null;
            List<T> list = new List<T>();
            foreach (DataRow row in dt.Rows)
            {
                T obj = ConvertDataRowToEntity<T>(row);
                list.Add(obj);
            }
            return list;
        }

        /// <summary>
        /// Convert a single DataRow into an object of type T.
        /// </summary>
        public static T ConvertDataRowToEntity<T>(DataRow row) where T : class, new()
        {
            Type objType = typeof(T);
            T obj = Activator.CreateInstance<T>(); //hence the new() contsraint
            //Debug.WriteLine(objType.Name + " = new " + objType.Name + "();");
            foreach (DataColumn column in row.Table.Columns)
            {
                //may error if no match
                PropertyInfo property =
                    objType.GetProperty(column.ColumnName,
                    BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                if (property == null || !property.CanWrite)
                {
                    //Debug.WriteLine("//Property " + column.ColumnName + " not in object");
                    continue; //or throw
                }
                object value = row[column.ColumnName];
                if (value == DBNull.Value) value = null;
                property.SetValue(obj, value, null);
                Debug.WriteLine("obj." + property.Name + " = row[\"" + column.ColumnName + "\"];");
            }
            return obj;
        }

        /// <summary>
        /// Convertir un objeto SqlDataReader en una entidad del modelo 
        /// </summary>
        /// <typeparam name="T">El tipo de objeto que se creara como resultado</typeparam>
        /// <param name="row">El objeto SqlDataReader que contiene la informacion a mostrar</param>
        /// <returns>Objeto de tipo T</returns>
        public static T ConvertSqlReaderToEntity<T>(SqlDataReader row) where T : class, new()
        {
            Type objType = typeof(T);
            T obj = Activator.CreateInstance<T>(); //hence the new() contsraint

            XmlDocument xDoc = new XmlDocument();

            string ruta = System.Web.Hosting.HostingEnvironment.ApplicationPhysicalPath;

            if (!File.Exists(@ruta + "\\Diccionario.xml")) throw new System.IO.FileNotFoundException("No se encuentra el archivo que define la transformación");
            xDoc.Load(@ruta + "\\Diccionario.xml");
            XmlNodeList Atributos = xDoc.GetElementsByTagName(objType.FullName);

            if (Atributos.Count == 0) throw new IndexOutOfRangeException("No se encuentra el grupo que define este objeto");

            foreach (MemberInfo mi in obj.GetType().GetMembers())
            {
                PropertyInfo pi = mi as PropertyInfo;
                if (mi.MemberType == MemberTypes.Property)
                {

                    foreach (XmlElement xmlElement in Atributos)
                    {
                        string campo = xmlElement.GetAttribute(mi.Name);
                        pi.SetValue(obj, row[campo], null);
                    }
                }
            }


            return obj;
        }

        #region Manejo de maestros genericos
        //PERSONALIZADO EEGA 02/07/2013
        public static T ConvertDataRowToEntityFromObject<T>(DataRow row, XmlElement nodo) where T : class, new()
        {
            Type objType = typeof(T);
            T obj = Activator.CreateInstance<T>(); //hence the new() contsraint
            //Debug.WriteLine(objType.Name + " = new " + objType.Name + "();");

            string _idField = nodo.GetAttribute("Codigo");
            string _descField = nodo.GetAttribute("Descripcion");

            //may error if no match
            PropertyInfo property = objType.GetProperty("Codigo", BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            if (property == null || !property.CanWrite)
            {
                //Debug.WriteLine("//Property " + column.ColumnName + " not in object");
                return null; //or throw
            }
            object value = row[_idField];
            if (value == DBNull.Value) value = null;
            property.SetValue(obj, value, null);

            property = objType.GetProperty("Descripcion", BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            if (property == null || !property.CanWrite)
            {
                //Debug.WriteLine("//Property " + column.ColumnName + " not in object");
                return null; //or throw
            }
            value = row[_descField];
            if (value == DBNull.Value) value = null;
            property.SetValue(obj, value, null);
            return obj;
        }

        public static List<T> GetFullMasterTable<T>() where T : class, new()
        {
            List<T> list = new List<T>();
            T obj = Activator.CreateInstance<T>(); //hence the new() contsraint
            try
            {
                //Abre el dicionario para obtener los campos
                Type objType = typeof(T);

                XmlNodeList Atributos = GetAttributesByDictionary(objType);

                //se obtienen los valores de los origenes de Tabla, Codigo y Descripcion
                XmlElement nodo = Atributos[0] as XmlElement;
                string _tabName = nodo.GetAttribute("Tabla");
                string _idField = nodo.GetAttribute("Codigo");
                string _descField = nodo.GetAttribute("Descripcion");

                string _sql = "Select {1},{2} from {0} where 0=0 ";
                _sql = string.Format(_sql, _tabName, _idField, _descField);

                DataSet ds = new DataSet();
                AccesoDatos ad = new AccesoDatos();
                ds = ad.ObtenerMaestro(_idField, _descField, _tabName, "");
                //MetodosBD.CreaDS(ds, objType.FullName, _sql, MetodosBD.ObtCNxSucursal(""));
                DataTable dt = ds.Tables[0];

                if (Atributos.Count == 0) throw new IndexOutOfRangeException("No se encuentra el grupo que define este objeto");

                if (dt == null || dt.Rows.Count == 0) return null;

                foreach (DataRow row in dt.Rows)
                {
                    T ob = ConvertDataRowToEntityFromObject<T>(row, nodo);
                    list.Add(ob);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error en DataMap.GetFullMasterTable", ex);
            }
            return list;
        }

        private static XmlNodeList GetAttributesByDictionary(Type objType)
        {
            XmlDocument xDoc = new XmlDocument();
            string ruta = System.Web.Hosting.HostingEnvironment.ApplicationPhysicalPath;

            //Arma la consulta que buscara los datgos segun el diccionario            
            if (!File.Exists(@ruta + "\\Diccionario.xml")) throw new System.IO.FileNotFoundException("No se encuentra el archivo [Diccionario] que define la transformación");
            xDoc.Load(@ruta + "\\Diccionario.xml");
            //se obtienen los nodos del diccionario
            XmlNodeList Atributos = xDoc.GetElementsByTagName(objType.FullName);
            return Atributos;
        }

        //public static T EditMasterTableRecord<T>(object editObject) where T : class, new()
        //{
        //    Type objType = typeof(T);
        //    T obj = Activator.CreateInstance<T>(); //hence the new() contsraint

        //    PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(objType);


        //    XmlNodeList Atributos = GetAttributesByDictionary(objType);
        //    XmlElement nodo = Atributos[0] as XmlElement;

        //    string _tabName = nodo.GetAttribute("Tabla");
        //    string _idField = nodo.GetAttribute("Codigo");
        //    string _descField = nodo.GetAttribute("Descripcion");
        //    int _codigo = 0; string _descripcion = "";

        //    foreach (PropertyDescriptor eachproperty in properties)
        //    {
        //        if (!CanUseType(eachproperty.PropertyType)) continue; //shallow only
        //        if (eachproperty.Name.ToLower() == "codigo") _codigo = int.Parse(eachproperty.GetValue(editObject).ToString());
        //        if (eachproperty.Name.ToLower() == "descripcion") _descripcion = eachproperty.GetValue(editObject).ToString();

        //    }

        //    string _sql = "update {0} set {1}='{2}' where {3}={4} ";
        //    _sql = string.Format(_sql, _tabName, _descField, _descripcion, _idField, _codigo);

        //    //MetodosBD.EjecutarSQL(MetodosBD.ObtCNxSucursal(""), _sql);

        //    //may error if no match
        //    PropertyInfo property = objType.GetProperty("Codigo", BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
        //    if (property == null || !property.CanWrite)
        //    {
        //        return null; //or throw
        //    }
        //    object value = _codigo;
        //    if (value == DBNull.Value) value = null;
        //    property.SetValue(obj, value, null);

        //    property = objType.GetProperty("Descripcion", BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
        //    if (property == null || !property.CanWrite)
        //    {
        //        return null; //or throw
        //    }
        //    value = _descripcion;
        //    if (value == DBNull.Value) value = null;
        //    property.SetValue(obj, value, null);
        //    return obj;

        //}

        //public static T InsertmasterTablerecord<T>(object insertObject) where T : class, new()
        //{
        //    Type objType = typeof(T);
        //    T obj = Activator.CreateInstance<T>(); //hence the new() contsraint

        //    PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(objType);


        //    XmlNodeList Atributos = GetAttributesByDictionary(objType);
        //    XmlElement nodo = Atributos[0] as XmlElement;

        //    string _tabName = nodo.GetAttribute("Tabla");
        //    string _idField = nodo.GetAttribute("Codigo");
        //    string _descField = nodo.GetAttribute("Descripcion");
        //    int _codigo = 0; string _descripcion = "";

        //    foreach (PropertyDescriptor eachproperty in properties)
        //    {
        //        if (!CanUseType(eachproperty.PropertyType)) continue; //shallow only
        //        //Debug.WriteLine("row[\"" + property.Name + "\"] = item." + property.Name + "; //.HasValue ? (object)item." + property.Name + ": DBNull.Value;");
        //        if (eachproperty.Name.ToLower() == "descripcion") _descripcion = eachproperty.GetValue(insertObject).ToString();

        //    }

        //    string _sql = "insert into {0} ({1}) values ('{2}')";
        //    _sql = string.Format(_sql, _tabName, _descField, _descripcion);

        //    MetodosBD.EjecutarSQL(MetodosBD.ObtCNxSucursal(""), _sql);

        //    DataSet dRes = new DataSet();
        //    MetodosBD.CreaDS(dRes, _tabName, string.Format("select max({0}) as {0} from {1}", _idField, _tabName), MetodosBD.ObtCNxSucursal(""));

        //    if (dRes.Tables[0].Rows.Count == 1)
        //    {
        //        _codigo = int.Parse(dRes.Tables[0].Rows[0][_idField].ToString());
        //    }

        //    //may error if no match
        //    PropertyInfo property = objType.GetProperty("Codigo", BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
        //    if (property == null || !property.CanWrite)
        //    {
        //        //Debug.WriteLine("//Property " + column.ColumnName + " not in object");
        //        return null; //or throw
        //    }
        //    object value = _codigo;
        //    if (value == DBNull.Value) value = null;
        //    property.SetValue(obj, value, null);

        //    property = objType.GetProperty("Descripcion", BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
        //    if (property == null || !property.CanWrite)
        //    {
        //        //Debug.WriteLine("//Property " + column.ColumnName + " not in object");
        //        return null; //or throw
        //    }
        //    value = _descripcion;
        //    if (value == DBNull.Value) value = null;
        //    property.SetValue(obj, value, null);
        //    return obj;
        //}

        //public static void DeleteMasterTableRecord<T>(object deleteObject) where T : class
        //{
        //    Type objType = typeof(T);
        //    T obj = Activator.CreateInstance<T>(); //hence the new() contsraint

        //    PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(objType);


        //    XmlNodeList Atributos = GetAttributesByDictionary(objType);
        //    XmlElement nodo = Atributos[0] as XmlElement;

        //    string _tabName = nodo.GetAttribute("Tabla");
        //    string _idField = nodo.GetAttribute("Codigo");

        //    int _codigo = 0;

        //    foreach (PropertyDescriptor eachproperty in properties)
        //    {
        //        if (!CanUseType(eachproperty.PropertyType)) continue; //shallow only
        //        //Debug.WriteLine("row[\"" + property.Name + "\"] = item." + property.Name + "; //.HasValue ? (object)item." + property.Name + ": DBNull.Value;");
        //        if (eachproperty.Name.ToLower() == "codigo") _codigo = int.Parse(eachproperty.GetValue(deleteObject).ToString());

        //    }

        //    string _sql = "delete {0} where {1} =  {2}";
        //    _sql = string.Format(_sql, _tabName, _idField, _codigo);

        //    MetodosBD.EjecutarSQL(MetodosBD.ObtCNxSucursal(""), _sql);
        //}

        public static T GetEntityFromIdentity<T>(int pObjectIdentity) where T : class, new()
        {
            T obj = null;
            if (pObjectIdentity <= 0) return null;
            try
            {
                Type objType = typeof(T);
                obj = Activator.CreateInstance<T>(); //hence the new() contsraint

                XmlNodeList Atributos = GetAttributesByDictionary(objType);

                //se obtienen los valores de los origenes de Tabla, Codigo y Descripcion
                XmlElement nodo = Atributos[0] as XmlElement;
                string _tabName = nodo.GetAttribute("Tabla");
                string _idField = nodo.GetAttribute("Codigo");
                string _descField = nodo.GetAttribute("Descripcion");

                string _sql = "Select {1},{2} from {0} where {1}={3} ";
                _sql = string.Format(_sql, _tabName, _idField, _descField, pObjectIdentity);

                DataSet ds = new DataSet();

                AccesoDatos ad = new AccesoDatos();
                ds = ad.ObtenerMaestro(_idField, _descField, _tabName, "");

                //MetodosBD.CreaDS(ds, objType.FullName, _sql, MetodosBD.ObtCNxSucursal(""));
                DataTable dt = ds.Tables[0];

                if (Atributos.Count == 0) throw new IndexOutOfRangeException("No se encuentra el grupo que define este objeto");

                if (dt == null || dt.Rows.Count == 0) return null;

                if (dt.Rows.Count > 0)
                {
                    obj = ConvertDataRowToEntityFromObject<T>(dt.Rows[0], nodo);
                }

            }
            catch (Exception e)
            {
                throw new Exception("Error en DataMap.GetEntityFromIdentity", e);
            }
            return obj;
        }

        #endregion Manejo de maestros genericos

    
    

    
    }
}
