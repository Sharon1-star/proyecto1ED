namespace proyecto1ED
{
    partial class caja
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
            btnRMenu = new Button();
            btnCierreCaja = new Button();
            label1 = new Label();
            lblFecha = new Label();
            lblProducto = new Label();
            lblTotal = new Label();
            btnBackMenu = new Button();
            SuspendLayout();
            // 
            // btnRMenu
            // 
            btnRMenu.FlatStyle = FlatStyle.Flat;
            btnRMenu.ForeColor = SystemColors.ButtonFace;
            btnRMenu.Location = new Point(12, 338);
            btnRMenu.Name = "btnRMenu";
            btnRMenu.Size = new Size(50, 53);
            btnRMenu.TabIndex = 20;
            btnRMenu.TextAlign = ContentAlignment.MiddleLeft;
            btnRMenu.UseVisualStyleBackColor = true;
            btnRMenu.Click += btnBackMenu_Click;
            // 
            // btnCierreCaja
            // 
            btnCierreCaja.FlatStyle = FlatStyle.Flat;
            btnCierreCaja.Font = new Font("Verdana", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            btnCierreCaja.Location = new Point(147, 254);
            btnCierreCaja.Name = "btnCierreCaja";
            btnCierreCaja.Size = new Size(141, 66);
            btnCierreCaja.TabIndex = 17;
            btnCierreCaja.Text = "Cerrar caja";
            btnCierreCaja.UseVisualStyleBackColor = true;
            btnCierreCaja.Click += btnCierreCaja_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Navy;
            label1.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.FromArgb(128, 255, 255);
            label1.Location = new Point(29, 31);
            label1.Name = "label1";
            label1.Size = new Size(185, 18);
            label1.TabIndex = 14;
            label1.Text = "Cierre de caja diario";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(46, 82);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(0, 15);
            lblFecha.TabIndex = 24;
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Location = new Point(46, 149);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(0, 15);
            lblProducto.TabIndex = 25;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(46, 213);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(0, 15);
            lblTotal.TabIndex = 26;
            // 
            // btnBackMenu
            // 
            btnBackMenu.FlatStyle = FlatStyle.Flat;
            btnBackMenu.ForeColor = SystemColors.ButtonFace;
            btnBackMenu.Location = new Point(12, 288);
            btnBackMenu.Name = "btnBackMenu";
            btnBackMenu.Size = new Size(50, 53);
            btnBackMenu.TabIndex = 27;
            btnBackMenu.TextAlign = ContentAlignment.MiddleLeft;
            btnBackMenu.UseVisualStyleBackColor = true;
            btnBackMenu.Click += btnBackMenu_Click_1;
            // 
            // caja
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(330, 353);
            ControlBox = false;
            Controls.Add(btnBackMenu);
            Controls.Add(lblTotal);
            Controls.Add(lblProducto);
            Controls.Add(lblFecha);
            Controls.Add(btnRMenu);
            Controls.Add(btnCierreCaja);
            Controls.Add(label1);
            Name = "caja";
            StartPosition = FormStartPosition.CenterScreen;
            Load += caja_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnRMenu;
        private Button btnCierreCaja;
        private Label label1;
        private Label lblFecha;
        private Label lblProducto;
        private Label lblTotal;
        private Button btnBackMenu;
    }
}