using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace proyecto1ED
{
    public partial class menuAdmi : Form
    {
        private principal principalRef; 

        public menuAdmi()
        {
            InitializeComponent();
        }

        public menuAdmi(principal principalInstance)
        {
            InitializeComponent();
            principalRef = principalInstance;
        }

        private void menuAdmi_Load(object sender, EventArgs e)
        {
            Image imgBL = Image.FromFile(@"imagenes\flechaR.png");
            btnBackL.BackgroundImage = imgBL;
            btnBackL.BackgroundImageLayout = ImageLayout.Stretch;
        }

        private void btnBackL_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnOpRea_Click(object sender, EventArgs e)
        {
            this.Close();
            reabastecer frmReabastecer = new reabastecer(principalRef);
            frmReabastecer.Show();
        }

        private void btnOpCaja_Click(object sender, EventArgs e)
        {
            this.Close();
            int totalProductos = principalRef.TotalProductosVendidos;
            double totalDinero = principalRef.TotalDineroRecaudado;

            caja frmCaja = new caja(totalProductos, totalDinero);
            frmCaja.Show();
        }
    }
}
