using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            svcVirtualPrint.IsvcVirtualPrintClient svcvirtualPrint = new svcVirtualPrint.IsvcVirtualPrintClient(new BasicHttpBinding() { MaxReceivedMessageSize = 2147483647 }, new EndpointAddress("http://localhost:65158/svcVirtualPrint.svc"));
            //IsvcVirtualPrintClient svcvirtualPrint = new IsvcVirtualPrintClient(new BasicHttpBinding() { MaxReceivedMessageSize = 2147483647 }, new EndpointAddress("http://localhost:65158/svcVirtualPrint.svc"));


            svcVirtualPrint.BeneficioKonectado[] ben = (svcVirtualPrint.BeneficioKonectado[])svcvirtualPrint.BuscarBeneficioKonectadoTrivia("22701281", 0);

           
            svcvirtualPrint.ActualizarBeneficioTrivia(ben[0], false);
             
        }
    }
}
