
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace proyecto1ED
{
    public partial class reabastecer : Form
    {
        private Queue<Producto>[,] maquina;
        private principal principalRef;

        public reabastecer(principal principalInstance)
        {
            InitializeComponent();
            principalRef = principalInstance;
            maquina = principalInstance.GetMaquina();
        }

        private void btnBackMenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void reabastecer_Load(object sender, EventArgs e)
        {
            Image imgBackMenu = Image.FromFile(@"imagenes\flechaR.png");
            btnBackMenu.BackgroundImage = imgBackMenu;
            btnBackMenu.BackgroundImageLayout = ImageLayout.Stretch;
        }

        private void btnReabastecer_Click(object sender, EventArgs e)
        {
            string codigo = txtCodigo.Text.Trim();
            if (!int.TryParse(txtCantidad.Text.Trim(), out int cantidad) || cantidad <= 0)
            {
                MessageBox.Show("Ingrese una cantidad válida mayor a 0.");
                return;
            }

            bool productoEncontrado = false;

            Dictionary<string, (string nombre, double precio)> productosInfo = new Dictionary<string, (string, double)>
            {
                {"11", ("Papas", 2.00)}, {"12", ("7 Up", 4.00)}, {"13", ("Agua", 1.10)},
                {"21", ("M&Ms", 3.00)}, {"22", ("Pringles", 5.00)}, {"23", ("Bombón", 1.35)},
                {"31", ("Brownie", 2.10)}, {"32", ("Chocolate", 3.00)}, {"33", ("Coca-Cola", 2.00)},
                {"41", ("KitKat", 1.25)}, {"42", ("Jugo", 2.00)}, {"43", ("Oreo", 1.00)},
                {"51", ("Muffin", 4.00)}, {"52", ("Doritos", 1.00)}, {"53", ("Chicles", 2.50)}
            };

            if (!productosInfo.ContainsKey(codigo))
            {
                MessageBox.Show("Código de producto no válido.");
                return;
            }

            for (int i = 0; i < 5 && !productoEncontrado; i++)
            {
                for (int j = 0; j < 3 && !productoEncontrado; j++)
                {
                    if (maquina[i, j] != null && maquina[i, j].Count > 0)
                    {
                        if (maquina[i, j].Peek().Codigo == codigo)
                        {
                            var info = productosInfo[codigo];

                            for (int k = 0; k < cantidad; k++)
                            {
                                maquina[i, j].Enqueue(new Producto(codigo, info.nombre, 1, info.precio));
                            }

                            MessageBox.Show($"Se han reabastecido {cantidad} unidades de {info.nombre}.Stock actual: { maquina[i, j].Count}");
                            productoEncontrado = true;
                        }
                    }
                    else if (maquina[i, j] != null && maquina[i, j].Count == 0)
                    {
                        string codigoEsperado = GetCodigoParaPosicion(i, j);
                        if (codigoEsperado == codigo)
                        {
                            var info = productosInfo[codigo];

                            for (int k = 0; k < cantidad; k++)
                            {
                                maquina[i, j].Enqueue(new Producto(codigo, info.nombre, 1, info.precio));
                            }

                            MessageBox.Show($"Se han reabastecido {cantidad} unidades de {info.nombre}. Stock actual: { maquina[i, j].Count}");
                            productoEncontrado = true;
                        }
                    }
                }
            }

            if (!productoEncontrado)
            {
                MessageBox.Show("Código de producto no encontrado.");
            }

            txtCodigo.Clear();
            txtCantidad.Clear();
            txtCodigo.Focus();
        }

        private string GetCodigoParaPosicion(int fila, int columna)
        {
            string[,] matriz = {
                {"11", "12", "13"},
                {"21", "22", "23"},
                {"31", "32", "33"},
                {"41", "42", "43"},
                {"51", "52", "53"}
            };
            return matriz[fila, columna];
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCodigo_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

