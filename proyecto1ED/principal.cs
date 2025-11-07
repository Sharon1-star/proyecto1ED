
using proyecto1ED;

namespace proyecto1ED
{
    public partial class principal : Form
    {
        accesoAdmi frmAdmin;
        Queue<Producto>[,] maquina = new Queue<Producto>[5, 3];
        public double Saldo { get; set; }
        public int TotalProductosVendidos { get; private set; }
        public double TotalDineroRecaudado { get; private set; }


        public principal()
        {
            InitializeComponent();
            InicializarProductos();
        }

        private void InicializarProductos()
        {
            maquina = new Queue<Producto>[5, 3];

            // FILA 1
            maquina[0, 0] = new Queue<Producto>();
            for (int i = 0; i < 3; i++)
                maquina[0, 0].Enqueue(new Producto("11", "Papas", 1, 2.00)); 

            maquina[0, 1] = new Queue<Producto>();
            for (int i = 0; i < 3; i++)
                maquina[0, 1].Enqueue(new Producto("12", "7 Up", 1, 4.00));

            maquina[0, 2] = new Queue<Producto>();
            for (int i = 0; i < 3; i++)
                maquina[0, 2].Enqueue(new Producto("13", "Agua", 1, 1.10));

            // FILA 2
            maquina[1, 0] = new Queue<Producto>();
            for (int i = 0; i < 3; i++)
                maquina[1, 0].Enqueue(new Producto("21", "M&Ms", 1, 3.00));

            maquina[1, 1] = new Queue<Producto>();
            for (int i = 0; i < 3; i++)
                maquina[1, 1].Enqueue(new Producto("22", "Pringles", 1, 5.00));

            maquina[1, 2] = new Queue<Producto>();
            for (int i = 0; i < 3; i++)
                maquina[1, 2].Enqueue(new Producto("23", "Bombón", 1, 1.35));

            // FILA 3
            maquina[2, 0] = new Queue<Producto>();
            for (int i = 0; i < 3; i++)
                maquina[2, 0].Enqueue(new Producto("31", "Brownie", 1, 2.10));

            maquina[2, 1] = new Queue<Producto>();
            for (int i = 0; i < 3; i++)
                maquina[2, 1].Enqueue(new Producto("32", "Chocolate", 1, 3.00));

            maquina[2, 2] = new Queue<Producto>();
            for (int i = 0; i < 3; i++)
                maquina[2, 2].Enqueue(new Producto("33", "Coca-Cola", 1, 2.00));

            // FILA 4
            maquina[3, 0] = new Queue<Producto>();
            for (int i = 0; i < 3; i++)
                maquina[3, 0].Enqueue(new Producto("41", "KitKat", 1, 1.25));

            maquina[3, 1] = new Queue<Producto>();
            for (int i = 0; i < 3; i++)
                maquina[3, 1].Enqueue(new Producto("42", "Jugo", 1, 2.00));

            maquina[3, 2] = new Queue<Producto>();
            for (int i = 0; i < 3; i++)
                maquina[3, 2].Enqueue(new Producto("43", "Oreo", 1, 1.00));

            // FILA 5
            maquina[4, 0] = new Queue<Producto>();
            for (int i = 0; i < 3; i++)
                maquina[4, 0].Enqueue(new Producto("51", "Muffin", 1, 4.00));

            maquina[4, 1] = new Queue<Producto>();
            for (int i = 0; i < 3; i++)
                maquina[4, 1].Enqueue(new Producto("52", "Doritos", 1, 1.00));

            maquina[4, 2] = new Queue<Producto>();
            for (int i = 0; i < 3; i++)
                maquina[4, 2].Enqueue(new Producto("53", "Chicles", 1, 2.50));
        }

        private bool ProcesarCompra(string codigo)
        {
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (maquina[i, j] != null && maquina[i, j].Count > 0 && maquina[i, j].Peek().Codigo == codigo)
                    {
                        Producto producto = maquina[i, j].Peek();

                        if (maquina[i, j].Peek().Cantidad == 0)
                        {
                            MessageBox.Show("Producto agotado.");
                            return false;
                        }

                        if (Saldo < producto.Precio)
                        {
                            MessageBox.Show($"Fondos insuficientes. Precio: ${ ((float)producto.Precio)}\nSaldo disponible: ${ ((float)Saldo)}");
                            return false;
                        }

                        maquina[i, j].Dequeue();
                        Saldo -= producto.Precio;

                        TotalProductosVendidos++;
                        TotalDineroRecaudado += producto.Precio;

                        MessageBox.Show($"Compra exitosa: \n{producto.Nombre}\nStock restante: { maquina[i, j].Count}\nSaldo restante: ${ ((float)Saldo)}");
                        return true;
                    }
                }
            }

            MessageBox.Show("Producto agotado.");
            return false;

        }

        // ?? Método para devolver los totales
        public (int, double) ObtenerTotales()
        {
            return (TotalProductosVendidos, TotalDineroRecaudado);
        }

        private void btnProcesar_Click(object sender, EventArgs e)
        {
            string codigo = txtCodigo.Text.Trim();

            if (string.IsNullOrEmpty(codigo))
            {
                MessageBox.Show("Por favor ingrese un código de producto.");
                return;
            }

            if (!double.TryParse(txtMonto.Text, out double monto) || monto <= 0)
            {
                MessageBox.Show("Ingrese un monto válido mayor a 0.");
                return;
            }

            Saldo = monto;
            ProcesarCompra(codigo);
            limpiarTxt();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //FILA 1 
            //papas f11
            Image imgPapas = Image.FromFile(@"imagenes\papas1.png");
            btnPapas11.BackgroundImage = imgPapas;
            btnPapas11.BackgroundImageLayout = ImageLayout.Stretch;

            //7up f12
            Image img7up = Image.FromFile(@"imagenes\7up.png");
            btn7up12.BackgroundImage = img7up;
            btn7up12.BackgroundImageLayout = ImageLayout.Stretch;

            //agua f13
            Image imgAgua = Image.FromFile(@"imagenes\agua.png");
            btnAgua13.BackgroundImage = imgAgua;
            btnAgua13.BackgroundImageLayout = ImageLayout.Stretch;

            //FILA 2
            //mms f21
            Image imgMms = Image.FromFile(@"imagenes\mms.png");
            btnMms21.BackgroundImage = imgMms;
            btnMms21.BackgroundImageLayout = ImageLayout.Stretch;

            //pringles f22
            Image imgPringles = Image.FromFile(@"imagenes\pringles.png");
            btnPringles22.BackgroundImage = imgPringles;
            btnPringles22.BackgroundImageLayout = ImageLayout.Stretch;

            //bombon f23
            Image imgBombon = Image.FromFile(@"imagenes\bombon.png");
            btnBombon23.BackgroundImage = imgBombon;
            btnBombon23.BackgroundImageLayout = ImageLayout.Stretch;

            //FILA 3
            //brownie f31
            Image imgBrownie = Image.FromFile(@"imagenes\brownie.png");
            btnBrownie31.BackgroundImage = imgBrownie;
            btnBrownie31.BackgroundImageLayout = ImageLayout.Stretch;

            //chocolate f32
            Image imgChocolate = Image.FromFile(@"imagenes\chocolate.png");
            btnChocolate32.BackgroundImage = imgChocolate;
            btnChocolate32.BackgroundImageLayout = ImageLayout.Stretch;

            //coca f33
            Image imgCoca = Image.FromFile(@"imagenes\coca.png");
            btnCoca33.BackgroundImage = imgCoca;
            btnCoca33.BackgroundImageLayout = ImageLayout.Stretch;

            //FILA f4
            //kitkat f41
            Image imgKitkat = Image.FromFile(@"imagenes\kitkat.png");
            btnKitkat41.BackgroundImage = imgKitkat;
            btnKitkat41.BackgroundImageLayout = ImageLayout.Stretch;

            //jugo f42
            Image imgJugo = Image.FromFile(@"imagenes\jugo.png");
            btnJugo42.BackgroundImage = imgJugo;
            btnJugo42.BackgroundImageLayout = ImageLayout.Stretch;

            //oreo f43
            Image imgOreo = Image.FromFile(@"imagenes\oreo.png");
            btnOreo43.BackgroundImage = imgOreo;
            btnOreo43.BackgroundImageLayout = ImageLayout.Stretch;

            //FILA f5
            //muffin f51
            Image imgMuffin = Image.FromFile(@"imagenes\muffin.png");
            btnMuffin51.BackgroundImage = imgMuffin;
            btnMuffin51.BackgroundImageLayout = ImageLayout.Stretch;

            //doritos f52
            Image imgDoritos = Image.FromFile(@"imagenes\doritos.png");
            btnDoritos52.BackgroundImage = imgDoritos;
            btnDoritos52.BackgroundImageLayout = ImageLayout.Stretch;

            //chicles 53
            Image imgChicles = Image.FromFile(@"imagenes\chicles.png");
            btnChicles53.BackgroundImage = imgChicles;
            btnChicles53.BackgroundImageLayout = ImageLayout.Stretch;

            //Btn salir
            Image imgSalir = Image.FromFile(@"imagenes\salir.png");
            btnSalir.BackgroundImage = imgSalir;
            btnSalir.BackgroundImageLayout = ImageLayout.Stretch;
        }

        private void limpiarTxt()
        {
            txtCodigo.Clear();
            txtMonto.Clear();
            txtCodigo.Focus();
        }

        private void btnAcceder_Click(object sender, EventArgs e)
        {
            frmAdmin = new accesoAdmi(this);
            frmAdmin.ShowDialog(this);
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        public Queue<Producto>[,] GetMaquina()
        {
            return maquina;
        }
    }
}