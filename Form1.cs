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
    }
}
