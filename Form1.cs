namespace Calculadora
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private bool TryReadInputs(out double a, out double b)
        {
            a = 0; b = 0;
            if (!double.TryParse(txtNum1.Text, out a))
            {
                MessageBox.Show("Número 1 no es válido. Introduce un número.", "Entrada inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNum1.Focus();
                return false;
            }
            if (!double.TryParse(txtNum2.Text, out b))
            {
                MessageBox.Show("Número 2 no es válido. Introduce un número.", "Entrada inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNum2.Focus();
                return false;
            }
            return true;
        }

        // Lee solo el primer número (útil para raíz y potencia de base)
        private bool TryReadSingleInput(out double a)
        {
            a = 0;
            if (!double.TryParse(txtNum1.Text, out a))
            {
                MessageBox.Show("Número no es válido. Introduce un número.", "Entrada inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNum1.Focus();
                return false;
            }
            return true;
        }

        // Valida que txtNum2 contiene un exponente entero (puede ser negativo)
        private bool TryReadIntegerExponent(out int exp)
        {
            exp = 0;
            if (!int.TryParse(txtNum2.Text, out exp))
            {
                MessageBox.Show("El exponente debe ser un número entero.", "Entrada inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNum2.Focus();
                return false;
            }
            return true;
        }

        private void btnSumar_Click(object sender, EventArgs e)
        {
            if (!TryReadInputs(out double a, out double b)) return;
            lblResultado.Text = "Resultado: " + (a + b).ToString();
        }

        private void btnRestar_Click(object sender, EventArgs e)
        {
            if (!TryReadInputs(out double a, out double b)) return;
            lblResultado.Text = "Resultado: " + (a - b).ToString();
        }

        private void btnMultiplicar_Click(object sender, EventArgs e)
        {
            if (!TryReadInputs(out double a, out double b)) return;
            lblResultado.Text = "Resultado: " + (a * b).ToString();
        }

        private void btnDividir_Click(object sender, EventArgs e)
        {
            if (!TryReadInputs(out double a, out double b)) return;
            if (b == 0)
            {
                MessageBox.Show("No se puede dividir entre cero.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            lblResultado.Text = "Resultado: " + (a / b).ToString();
        }

        // Raíz cuadrada (usa solo txtNum1)
        private void btnRaizCuadrada_Click(object sender, EventArgs e)
        {
            if (!TryReadSingleInput(out double a)) return;
            if (a < 0)
            {
                MessageBox.Show("No se puede calcular la raíz cuadrada de un número negativo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            lblResultado.Text = "Resultado: " + Math.Sqrt(a).ToString();
        }

        // Potencia entera (base en txtNum1, exponente entero en txtNum2)
        private void btnPotencia_Click(object sender, EventArgs e)
        {
            if (!TryReadSingleInput(out double a)) return;
            if (!TryReadIntegerExponent(out int exp)) return;

            double resultado = Math.Pow(a, exp);
            lblResultado.Text = "Resultado: " + resultado.ToString();
        }
    }
}
