namespace Calculadora
{
    partial class Form1
    {
        private System.Windows.Forms.Label lblNum1;
        private System.Windows.Forms.Label lblNum2;
        private System.Windows.Forms.TextBox txtNum1;
        private System.Windows.Forms.TextBox txtNum2;
        private System.Windows.Forms.Label lblResultado;
        private System.Windows.Forms.Button btnSumar;
        private System.Windows.Forms.Button btnRestar;
        private System.Windows.Forms.Button btnMultiplicar;
        private System.Windows.Forms.Button btnDividir;
        private System.Windows.Forms.Label lblInstrucciones;
        private System.Windows.Forms.Button btnPotencia;
        private System.Windows.Forms.Button btnRaizCuadrada;
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblInstrucciones = new Label();
            btnPotencia = new Button();
            btnRaizCuadrada = new Button();
            lblNum1 = new Label();
            txtNum1 = new TextBox();
            lblNum2 = new Label();
            txtNum2 = new TextBox();
            lblResultado = new Label();
            btnSumar = new Button();
            btnRestar = new Button();
            btnMultiplicar = new Button();
            btnDividir = new Button();
            SuspendLayout();
            // 
            // lblInstrucciones
            // 
            lblInstrucciones.AutoSize = true;
            lblInstrucciones.Location = new Point(12, 9);
            lblInstrucciones.Name = "lblInstrucciones";
            lblInstrucciones.Size = new Size(760, 20);
            lblInstrucciones.TabIndex = 0;
            lblInstrucciones.Text = "Introduce dos números y pulsa una operación: Sumar, Restar, Multiplicar, Dividir, Potencia (exponente entero) o Raíz (usa Número 1).";
            // 
            // lblNum1
            // 
            lblNum1.AutoSize = true;
            lblNum1.Location = new Point(12, 40);
            lblNum1.Name = "lblNum1";
            lblNum1.Size = new Size(78, 20);
            lblNum1.TabIndex = 1;
            lblNum1.Text = "Número 1:";
            // 
            // txtNum1
            // 
            txtNum1.Location = new Point(90, 36);
            txtNum1.Name = "txtNum1";
            txtNum1.Size = new Size(120, 27);
            txtNum1.TabIndex = 2;
            // 
            // lblNum2
            // 
            lblNum2.AutoSize = true;
            lblNum2.Location = new Point(12, 75);
            lblNum2.Name = "lblNum2";
            lblNum2.Size = new Size(78, 20);
            lblNum2.TabIndex = 3;
            lblNum2.Text = "Número 2:";
            // 
            // txtNum2
            // 
            txtNum2.Location = new Point(90, 71);
            txtNum2.Name = "txtNum2";
            txtNum2.Size = new Size(120, 27);
            txtNum2.TabIndex = 4;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Location = new Point(12, 115);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(78, 20);
            lblResultado.TabIndex = 5;
            lblResultado.Text = "Resultado:";
            // 
            // btnSumar
            // 
            btnSumar.Location = new Point(240, 34);
            btnSumar.Name = "btnSumar";
            btnSumar.Size = new Size(75, 27);
            btnSumar.TabIndex = 6;
            btnSumar.Text = "Sumar";
            btnSumar.UseVisualStyleBackColor = true;
            btnSumar.Click += btnSumar_Click;
            // 
            // btnRestar
            // 
            btnRestar.Location = new Point(325, 34);
            btnRestar.Name = "btnRestar";
            btnRestar.Size = new Size(75, 27);
            btnRestar.TabIndex = 7;
            btnRestar.Text = "Restar";
            btnRestar.UseVisualStyleBackColor = true;
            btnRestar.Click += btnRestar_Click;
            // 
            // btnMultiplicar
            // 
            btnMultiplicar.Location = new Point(240, 70);
            btnMultiplicar.Name = "btnMultiplicar";
            btnMultiplicar.Size = new Size(75, 27);
            btnMultiplicar.TabIndex = 8;
            btnMultiplicar.Text = "Multiplicar";
            btnMultiplicar.UseVisualStyleBackColor = true;
            btnMultiplicar.Click += btnMultiplicar_Click;
            // 
            // btnDividir
            // 
            btnDividir.Location = new Point(325, 70);
            btnDividir.Name = "btnDividir";
            btnDividir.Size = new Size(75, 27);
            btnDividir.TabIndex = 9;
            btnDividir.Text = "Dividir";
            btnDividir.UseVisualStyleBackColor = true;
            btnDividir.Click += btnDividir_Click;
            // 
            // btnPotencia
            // 
            btnPotencia.Location = new Point(240, 106);
            btnPotencia.Name = "btnPotencia";
            btnPotencia.Size = new Size(75, 27);
            btnPotencia.TabIndex = 10;
            btnPotencia.Text = "Potencia";
            btnPotencia.UseVisualStyleBackColor = true;
            btnPotencia.Click += btnPotencia_Click;
            // 
            // btnRaizCuadrada
            // 
            btnRaizCuadrada.Location = new Point(325, 106);
            btnRaizCuadrada.Name = "btnRaizCuadrada";
            btnRaizCuadrada.Size = new Size(75, 27);
            btnRaizCuadrada.TabIndex = 11;
            btnRaizCuadrada.Text = "Raíz";
            btnRaizCuadrada.UseVisualStyleBackColor = true;
            btnRaizCuadrada.Click += btnRaizCuadrada_Click;

            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(420, 260);
            Controls.Add(lblInstrucciones);
            Controls.Add(lblNum1);
            Controls.Add(txtNum1);
            Controls.Add(lblNum2);
            Controls.Add(txtNum2);
            Controls.Add(lblResultado);
            Controls.Add(btnSumar);
            Controls.Add(btnRestar);
            Controls.Add(btnMultiplicar);
            Controls.Add(btnDividir);
            Controls.Add(btnPotencia);
            Controls.Add(btnRaizCuadrada);
            Name = "Form1";
            Text = "Calculadora";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
