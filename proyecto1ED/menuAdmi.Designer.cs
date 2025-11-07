namespace proyecto1ED
{
    partial class menuAdmi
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
            label3 = new Label();
            btnOpRea = new Button();
            btnOpCaja = new Button();
            label1 = new Label();
            label2 = new Label();
            btnBackL = new Button();
            SuspendLayout();
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Navy;
            label3.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label3.ForeColor = Color.FromArgb(192, 192, 255);
            label3.Location = new Point(79, 43);
            label3.Name = "label3";
            label3.Size = new Size(322, 18);
            label3.TabIndex = 7;
            label3.Text = "SELECCIONE QUE DESEA REALIZAR";
            // 
            // btnOpRea
            // 
            btnOpRea.FlatStyle = FlatStyle.Flat;
            btnOpRea.Font = new Font("Verdana", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            btnOpRea.Location = new Point(183, 112);
            btnOpRea.Name = "btnOpRea";
            btnOpRea.Size = new Size(110, 51);
            btnOpRea.TabIndex = 8;
            btnOpRea.Text = "Reabastecer";
            btnOpRea.UseVisualStyleBackColor = true;
            btnOpRea.Click += btnOpRea_Click;
            // 
            // btnOpCaja
            // 
            btnOpCaja.FlatStyle = FlatStyle.Flat;
            btnOpCaja.Font = new Font("Verdana", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            btnOpCaja.Location = new Point(183, 229);
            btnOpCaja.Name = "btnOpCaja";
            btnOpCaja.Size = new Size(110, 47);
            btnOpCaja.TabIndex = 9;
            btnOpCaja.Text = "Cierre de caja";
            btnOpCaja.UseVisualStyleBackColor = true;
            btnOpCaja.Click += btnOpCaja_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Verdana", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(118, 83);
            label1.Name = "label1";
            label1.Size = new Size(237, 16);
            label1.TabIndex = 10;
            label1.Text = "Reabastecer máquina expendedora";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Verdana", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(173, 191);
            label2.Name = "label2";
            label2.Size = new Size(139, 16);
            label2.TabIndex = 11;
            label2.Text = "Cierre de caja diario";
            // 
            // btnBackL
            // 
            btnBackL.FlatStyle = FlatStyle.Flat;
            btnBackL.ForeColor = SystemColors.ButtonFace;
            btnBackL.Location = new Point(1, 281);
            btnBackL.Name = "btnBackL";
            btnBackL.Size = new Size(50, 53);
            btnBackL.TabIndex = 12;
            btnBackL.TextAlign = ContentAlignment.MiddleLeft;
            btnBackL.UseVisualStyleBackColor = true;
            btnBackL.Click += btnBackL_Click;
            // 
            // menuAdmi
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(506, 333);
            ControlBox = false;
            Controls.Add(btnBackL);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnOpCaja);
            Controls.Add(btnOpRea);
            Controls.Add(label3);
            Name = "menuAdmi";
            Load += menuAdmi_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label3;
        private Button btnOpRea;
        private Button btnOpCaja;
        private Label label1;
        private Label label2;
        private Button btnBackL;
    }
}