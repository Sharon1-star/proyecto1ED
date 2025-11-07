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
//using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace proyecto1ED
{

    public partial class accesoAdmi : Form
    {
        private readonly Dictionary<string, string> usuario = new Dictionary<string, string>()
        {
            {"admin","1234" },
            {"user1","password" }
        };

        public accesoAdmi()
        {
            InitializeComponent();
        }

        private principal principalRef;

        public accesoAdmi(principal principalInstance)
        {
            InitializeComponent();
            principalRef = principalInstance;
        }

        private void accesoAdmi_Load(object sender, EventArgs e)
        {
            //btnRegresar
            Image imgBack = Image.FromFile(@"imagenes\flechaR.png");
            btnRegresar.BackgroundImage = imgBack;
            btnRegresar.BackgroundImageLayout = ImageLayout.Stretch;

            //pbUser
            Image imgUser = Image.FromFile(@"imagenes\user.png");
            pbUser.BackgroundImage = imgUser;
            pbUser.BackgroundImageLayout = ImageLayout.Stretch;
        }
        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text.Trim();
            string contra = txtContra.Text.Trim();

            if (usuario.ContainsKey(user) && usuario[user] == contra)
            {
                this.Close();
                menuAdmi frmMenuAdmi = new menuAdmi(principalRef);
                frmMenuAdmi.Show();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña inválido, intente de nuevo.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                txtContra.Clear();
                txtUser.Clear();
                txtUser.Focus();
            }
        }

    }
}