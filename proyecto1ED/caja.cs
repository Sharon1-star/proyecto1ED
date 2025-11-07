using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace proyecto1ED
{
    public partial class caja : Form
    {

        private int productosVendidos;
        private double dineroRecaudado;


        public caja(int productosVendidos, double dineroRecaudado)
        {
            InitializeComponent();
            this.productosVendidos = productosVendidos;
            this.dineroRecaudado = dineroRecaudado;
        }
        public caja()
        {
            InitializeComponent();
        }

        private void btnBackMenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void caja_Load(object sender, EventArgs e)
        {
            Image imgRMenu = Image.FromFile(@"imagenes\flechaR.png");
            btnBackMenu.BackgroundImage = imgRMenu;
            btnBackMenu.BackgroundImageLayout = ImageLayout.Stretch;

            // 🔹 Al cargar el form, los labels están vacíos (esperan a que el usuario presione el botón)
            lblFecha.Text = "";
            lblProducto.Text = "";
            lblTotal.Text = "";


        }

        private void btnCierreCaja_Click(object sender, EventArgs e)
        {

            string fecha = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");

            // Mostrar los datos en los labels
            lblFecha.Text = $"Fecha: {fecha}";
            lblProducto.Text = $"Productos vendidos: {productosVendidos}";
            lblTotal.Text = $"Total recaudado: ${dineroRecaudado:F2}";

            // Crear el contenido del cierre
            string contenidoCierre =
                "CIERRE DE CAJA\n" +
                "------------------------------------\n" +
                $"Fecha y hora: {fecha}\n" +
                $"Total de productos vendidos: {productosVendidos}\n" +
                $"Total dinero recaudado: ${dineroRecaudado:F2}\n" +
                "------------------------------------\n";


            // Mostrar el mensaje en pantalla
            MessageBox.Show(contenidoCierre, "Cierre de Caja",
                MessageBoxButtons.OK, MessageBoxIcon.Information);


        }

        private void btnBackMenu_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}


