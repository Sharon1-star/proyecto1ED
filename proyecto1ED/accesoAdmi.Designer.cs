namespace proyecto1ED
{
    partial class accesoAdmi
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(accesoAdmi));
            label1 = new Label();
            label2 = new Label();
            btnIngresar = new Button();
            txtUser = new TextBox();
            txtContra = new TextBox();
            pbUser = new PictureBox();
            label3 = new Label();
            btnRegresar = new Button();
            ((System.ComponentModel.ISupportInitialize)pbUser).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Verdana", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(126, 71);
            label1.Name = "label1";
            label1.Size = new Size(134, 16);
            label1.TabIndex = 0;
            label1.Text = "Ingrese su usuario:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Verdana", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            label2.ForeColor = SystemColors.ActiveCaptionText;
            label2.Location = new Point(115, 149);
            label2.Name = "label2";
            label2.Size = new Size(161, 16);
            label2.TabIndex = 1;
            label2.Text = "Ingrese su contraseña:";
            // 
            // btnIngresar
            // 
            btnIngresar.FlatStyle = FlatStyle.Flat;
            btnIngresar.Font = new Font("Verdana", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            btnIngresar.ForeColor = SystemColors.ActiveCaptionText;
            btnIngresar.Location = new Point(141, 231);
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Size = new Size(100, 47);
            btnIngresar.TabIndex = 2;
            btnIngresar.Text = "Ingresar";
            btnIngresar.UseVisualStyleBackColor = true;
            btnIngresar.Click += btnIngresar_Click;
            // 
            // txtUser
            // 
            txtUser.Location = new Point(141, 99);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(100, 23);
            txtUser.TabIndex = 3;
            // 
            // txtContra
            // 
            txtContra.Location = new Point(142, 177);
            txtContra.Name = "txtContra";
            txtContra.Size = new Size(100, 23);
            txtContra.TabIndex = 4;
            // 
            // pbUser
            // 
            pbUser.InitialImage = (Image)resources.GetObject("pbUser.InitialImage");
            pbUser.Location = new Point(12, 71);
            pbUser.Name = "pbUser";
            pbUser.Size = new Size(85, 75);
            pbUser.TabIndex = 5;
            pbUser.TabStop = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.FromArgb(0, 64, 0);
            label3.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label3.ForeColor = Color.FromArgb(128, 255, 128);
            label3.Location = new Point(12, 31);
            label3.Name = "label3";
            label3.Size = new Size(381, 18);
            label3.TabIndex = 6;
            label3.Text = "BIENVENIDO AL PERFIL ADMINISTRADOR";
            // 
            // btnRegresar
            // 
            btnRegresar.FlatStyle = FlatStyle.Flat;
            btnRegresar.ForeColor = SystemColors.ButtonFace;
            btnRegresar.Location = new Point(11, 244);
            btnRegresar.Name = "btnRegresar";
            btnRegresar.Size = new Size(50, 53);
            btnRegresar.TabIndex = 7;
            btnRegresar.TextAlign = ContentAlignment.MiddleLeft;
            btnRegresar.UseVisualStyleBackColor = true;
            btnRegresar.Click += btnRegresar_Click;
            // 
            // accesoAdmi
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(399, 302);
            ControlBox = false;
            Controls.Add(btnRegresar);
            Controls.Add(label3);
            Controls.Add(pbUser);
            Controls.Add(txtContra);
            Controls.Add(txtUser);
            Controls.Add(btnIngresar);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "accesoAdmi";
            ShowIcon = false;
            ShowInTaskbar = false;
            Load += accesoAdmi_Load;
            ((System.ComponentModel.ISupportInitialize)pbUser).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button btnIngresar;
        private TextBox txtUser;
        private TextBox txtContra;
        private PictureBox pbUser;
        private Label label3;
        private Button btnRegresar;
    }
}