namespace proyecto1ED
{
    partial class reabastecer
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            btnReabastecer = new Button();
            txtCodigo = new TextBox();
            txtCantidad = new TextBox();
            btnBackMenu = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(192, 64, 0);
            label1.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.FromArgb(255, 192, 128);
            label1.Location = new Point(30, 33);
            label1.Name = "label1";
            label1.Size = new Size(213, 18);
            label1.TabIndex = 0;
            label1.Text = "Reabastecer productos";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Verdana", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(30, 90);
            label2.Name = "label2";
            label2.Size = new Size(365, 16);
            label2.TabIndex = 1;
            label2.Text = "Ingrese el código del producto que desea reabastecer";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Verdana", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(30, 195);
            label3.Name = "label3";
            label3.Size = new Size(264, 16);
            label3.TabIndex = 2;
            label3.Text = "Ingrese la cantidad que desea ingresar";
            // 
            // btnReabastecer
            // 
            btnReabastecer.FlatStyle = FlatStyle.Flat;
            btnReabastecer.Font = new Font("Verdana", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            btnReabastecer.Location = new Point(30, 303);
            btnReabastecer.Name = "btnReabastecer";
            btnReabastecer.Size = new Size(116, 49);
            btnReabastecer.TabIndex = 3;
            btnReabastecer.Text = "Reabastecer";
            btnReabastecer.UseVisualStyleBackColor = true;
            btnReabastecer.Click += btnReabastecer_Click;
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(30, 125);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(100, 23);
            txtCodigo.TabIndex = 4;
            txtCodigo.TextChanged += txtCodigo_TextChanged;
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(30, 239);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(100, 23);
            txtCantidad.TabIndex = 5;
            txtCantidad.TextChanged += textBox2_TextChanged;
            // 
            // btnBackMenu
            // 
            btnBackMenu.FlatStyle = FlatStyle.Flat;
            btnBackMenu.ForeColor = SystemColors.ButtonFace;
            btnBackMenu.Location = new Point(12, 375);
            btnBackMenu.Name = "btnBackMenu";
            btnBackMenu.Size = new Size(50, 53);
            btnBackMenu.TabIndex = 13;
            btnBackMenu.TextAlign = ContentAlignment.MiddleLeft;
            btnBackMenu.UseVisualStyleBackColor = true;
            btnBackMenu.Click += btnBackMenu_Click;
            // 
            // reabastecer
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(423, 429);
            ControlBox = false;
            Controls.Add(btnBackMenu);
            Controls.Add(txtCantidad);
            Controls.Add(txtCodigo);
            Controls.Add(btnReabastecer);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "reabastecer";
            Load += reabastecer_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Button btnReabastecer;
        private TextBox txtCodigo;
        private TextBox txtCantidad;
        private Button btnBackMenu;
    }
}