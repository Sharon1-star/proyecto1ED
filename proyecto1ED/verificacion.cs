using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proyecto1ED
{
    using System;
    using System.Collections.Generic;
    using System.Windows.Forms;

    namespace proyecto1ED
    {
        public class Verificacion
        {
            private Dictionary<string, (string Nombre, double Precio, int Cantidad)> productos;

            public double Saldo { get; set; }

            public Verificacion()
            {
                productos = new Dictionary<string, (string, double, int)>
                {
                    { "11", ("Papas", 2.00, 5) },
                    { "12", ("7Up", 4.00, 5) },
                    { "13", ("Agua", 1.10, 5) },
                    { "21", ("M&Ms", 3.00, 5) },
                    { "22", ("Pringles", 5.00, 5) },
                    { "23", ("Bombón", 1.35, 5) },
                    { "31", ("Brownie", 2.10, 5) },
                    { "32", ("Chocolate", 3.00, 5) },
                    { "33", ("Coca-Cola", 2.00, 5) },
                    { "41", ("KitKat", 1.25, 5) },
                    { "42", ("Jugo", 2.00, 5) },
                    { "43", ("Oreo", 1.00, 5) },
                    { "51", ("Muffin", 4.00, 5) },
                    { "52", ("Doritos", 1.00, 5) },
                    { "53", ("Chicles", 2.50, 5) }
                };
            }

            public bool ValidarCodigo(string codigo)
            {
                if (!productos.ContainsKey(codigo))
                {
                    MessageBox.Show("Código inválido. Intente de nuevo.");
                    return false;
                }
                return true;
            }

            public bool VerificarFondos(string codigo)
            {
                var producto = productos[codigo];
                if (Saldo < producto.Precio)
                {
                    MessageBox.Show($"Fondos insuficientes.\nPrecio: ${producto.Precio}\nSaldo disponible: ${Saldo}");
                    return false;
                }
                return true;
            }

            public bool VerificarCantidad(string codigo)
            {
                var producto = productos[codigo];
                if (producto.Cantidad <= 0)
                {
                    MessageBox.Show("Producto agotado.");
                    return false;
                }
                return true;
            }

            public void ProcesarCompra(string codigo)
            {
                if (!ValidarCodigo(codigo)) return;
                if (!VerificarCantidad(codigo)) return;
                if (!VerificarFondos(codigo)) return;

                var p = productos[codigo];

                productos[codigo] = (p.Nombre, p.Precio, p.Cantidad - 1);
                Saldo -= p.Precio;

                MessageBox.Show($"Compra exitosa: {p.Nombre}\nSaldo restante: ${Saldo:F2}");
            }
        }
    }
}

