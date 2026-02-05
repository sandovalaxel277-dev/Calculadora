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
            components = new System.ComponentModel.Container();
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(420, 220);
            Text = "Calculadora";

            // lblInstrucciones
            this.lblInstrucciones = new System.Windows.Forms.Label();
            this.lblInstrucciones.AutoSize = true;
            this.lblInstrucciones.Location = new System.Drawing.Point(12, 9);
            this.lblInstrucciones.Size = new System.Drawing.Size(380, 15);
            this.lblInstrucciones.Text = "Introduce dos números y pulsa una operación: Sumar, Restar, Multiplicar, Dividir.";

            // lblNum1
            this.lblNum1 = new System.Windows.Forms.Label();
            this.lblNum1.AutoSize = true;
            this.lblNum1.Location = new System.Drawing.Point(12, 40);
            this.lblNum1.Text = "Número 1:";

            // txtNum1
            this.txtNum1 = new System.Windows.Forms.TextBox();
            this.txtNum1.Location = new System.Drawing.Point(90, 36);
            this.txtNum1.Size = new System.Drawing.Size(120, 23);

            // lblNum2
            this.lblNum2 = new System.Windows.Forms.Label();
            this.lblNum2.AutoSize = true;
            this.lblNum2.Location = new System.Drawing.Point(12, 75);
            this.lblNum2.Text = "Número 2:";

            // txtNum2
            this.txtNum2 = new System.Windows.Forms.TextBox();
            this.txtNum2.Location = new System.Drawing.Point(90, 71);
            this.txtNum2.Size = new System.Drawing.Size(120, 23);

            // lblResultado
            this.lblResultado = new System.Windows.Forms.Label();
            this.lblResultado.AutoSize = true;
            this.lblResultado.Location = new System.Drawing.Point(12, 115);
            this.lblResultado.Size = new System.Drawing.Size(60, 15);
            this.lblResultado.Text = "Resultado:";

            // btnSumar
            this.btnSumar = new System.Windows.Forms.Button();
            this.btnSumar.Location = new System.Drawing.Point(240, 34);
            this.btnSumar.Size = new System.Drawing.Size(75, 27);
            this.btnSumar.Text = "Sumar";
            this.btnSumar.UseVisualStyleBackColor = true;
            this.btnSumar.Click += this.btnSumar_Click;

            // btnRestar
            this.btnRestar = new System.Windows.Forms.Button();
            this.btnRestar.Location = new System.Drawing.Point(325, 34);
            this.btnRestar.Size = new System.Drawing.Size(75, 27);
            this.btnRestar.Text = "Restar";
            this.btnRestar.UseVisualStyleBackColor = true;
            this.btnRestar.Click += this.btnRestar_Click;

            // btnMultiplicar
            this.btnMultiplicar = new System.Windows.Forms.Button();
            this.btnMultiplicar.Location = new System.Drawing.Point(240, 70);
            this.btnMultiplicar.Size = new System.Drawing.Size(75, 27);
            this.btnMultiplicar.Text = "Multiplicar";
            this.btnMultiplicar.UseVisualStyleBackColor = true;
            this.btnMultiplicar.Click += this.btnMultiplicar_Click;

            // btnDividir
            this.btnDividir = new System.Windows.Forms.Button();
            this.btnDividir.Location = new System.Drawing.Point(325, 70);
            this.btnDividir.Size = new System.Drawing.Size(75, 27);
            this.btnDividir.Text = "Dividir";
            this.btnDividir.UseVisualStyleBackColor = true;
            this.btnDividir.Click += this.btnDividir_Click;

            // Add controls to the form
            this.Controls.Add(this.lblInstrucciones);
            this.Controls.Add(this.lblNum1);
            this.Controls.Add(this.txtNum1);
            this.Controls.Add(this.lblNum2);
            this.Controls.Add(this.txtNum2);
            this.Controls.Add(this.lblResultado);
            this.Controls.Add(this.btnSumar);
            this.Controls.Add(this.btnRestar);
            this.Controls.Add(this.btnMultiplicar);
            this.Controls.Add(this.btnDividir);
        }

        #endregion
    }
}
