using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace Konecta.Web.Models
{
    public class ptnCat
    {
        public int Codigo { get; set; }
        public int Valor { get; set; }
        public int CantPersonas { get; set; }
        public string Nombre { get; set; }
        public float Porcentaje { get; set; }
        public bool isMax { get; set; }

        public ptnCat()
        {
        }
        public List<ptnCat> ptnCatdev(DataTable dt)
        {
            List<ptnCat> lCat = new List<ptnCat>();
            int i = 0;
            foreach (DataRow item in dt.Rows)
            {
                i++;
                lCat.Add(new ptnCat() {
                    Codigo = i,
                    Valor = int.Parse(item["cantidad"].ToString()),
                    CantPersonas = int.Parse(item["cantidadpersonas"].ToString()),
                    Nombre = item["Categoria"].ToString(),
                    Porcentaje = 0,
                    isMax = false
                });
            }
            ptnCat aux = new ptnCat();
            foreach (ptnCat item in lCat)
            {
                if (item.Valor > aux.Valor)
                {
                    aux = item;
                }
            }
            lCat.Find(pp => pp.Codigo == aux.Codigo).isMax = true;
            lCat.ForEach(pp => pp.Porcentaje = ((pp.Valor * 100) / aux.Valor));
            return lCat;
        }
    }
}