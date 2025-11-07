namespace proyecto1ED
{
    public class Producto
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public int Cantidad { get; set; }
        public double Precio { get; set; }

        public Producto(string codigo, string nombre, int cantidad, double precio)
        {
            Codigo = codigo;
            Nombre = nombre;
            Cantidad = cantidad;
            Precio = precio;
        }

        public void Reabastecer(int cantidad)
        {
            Cantidad += cantidad;
        }

        public bool Vender()
        {
            if (Cantidad > 0)
            {
                Cantidad--;
                return true;
            }
            return false;
        }
    }
}