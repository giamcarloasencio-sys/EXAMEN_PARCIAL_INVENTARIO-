namespace Inventario
{
    public partial class frmInventario : Form
    {
        // Variables donde se guardan los datos del producto
        private string codigo;
        private string producto;
        private decimal costo;
        private int existencia;
        private int minimo;
        private bool registrado = false;

        public frmInventario()
        {
            InitializeComponent();
        }

        // ---------------------------------------------------------
        // BOTÓN REGISTRAR
        // ---------------------------------------------------------
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            bool hayError = false;

            // txtCodigo: debe tener exactamente 3 dígitos
            string textoCodigo = txtCodigo.Text.Trim();
            if (textoCodigo.Length != 3 || !textoCodigo.All(char.IsDigit))
            {
                errorProvider1.SetError(txtCodigo, "El código debe tener 3 dígitos");
                hayError = true;
            }

            // txtProducto: no puede estar vacío
            if (txtProducto.Text.Trim() == "")
            {
                errorProvider1.SetError(txtProducto, "El producto no puede estar vacío");
                hayError = true;
            }

            // txtCosto: decimal mayor que 0
            decimal costoTemp;
            if (!decimal.TryParse(txtCosto.Text, out costoTemp) || costoTemp <= 0)
            {
                errorProvider1.SetError(txtCosto, "El costo debe ser un decimal mayor que 0");
                hayError = true;
            }

            // txtExistencia: entero de 0 en adelante
            int existenciaTemp;
            if (!int.TryParse(txtExistencia.Text, out existenciaTemp) || existenciaTemp < 0)
            {
                errorProvider1.SetError(txtExistencia, "La existencia debe ser un entero de 0 en adelante");
                hayError = true;
            }

            // txtMinimo: entero mayor que 0
            int minimoTemp;
            if (!int.TryParse(txtMinimo.Text, out minimoTemp) || minimoTemp <= 0)
            {
                errorProvider1.SetError(txtMinimo, "El mínimo debe ser un entero mayor que 0");
                hayError = true;
            }

            if (hayError)
            {
                MessageBox.Show("Hay campos inválidos.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Guardar los datos en las variables
            codigo = textoCodigo;
            producto = txtProducto.Text.Trim();
            costo = costoTemp;
            existencia = existenciaTemp;
            minimo = minimoTemp;
            registrado = true;

            // Mostrar valor y bloquear campos
            MostrarResultado();
            BloquearCampos(true);

            MessageBox.Show("Producto registrado correctamente.", "Información",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ---------------------------------------------------------
        // BOTÓN APLICAR
        // ---------------------------------------------------------
        private void btnAplicar_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            // Si no hay producto registrado -> Warning
            if (!registrado)
            {
                MessageBox.Show("Debe registrar un producto antes de aplicar un movimiento.",
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // txtMovimiento: entero mayor que 0
            int movimiento;
            if (!int.TryParse(txtMovimiento.Text, out movimiento) || movimiento <= 0)
            {
                errorProvider1.SetError(txtMovimiento, "El movimiento debe ser un entero mayor que 0");
                MessageBox.Show("Hay campos inválidos.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Una salida no puede superar la existencia
            if (rbtSalida.Checked && movimiento > existencia)
            {
                errorProvider1.SetError(txtMovimiento, "La salida no puede superar la existencia");
                MessageBox.Show("Hay campos inválidos.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Sumar o restar según el RadioButton
            if (rbtEntrada.Checked)
            {
                existencia = existencia + movimiento;
            }
            else
            {
                existencia = existencia - movimiento;
            }

            // Actualizar existencia y valor
            txtExistencia.Text = existencia.ToString();
            MostrarResultado();
            txtMovimiento.Clear();

            MessageBox.Show("Movimiento aplicado correctamente.", "Información",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Se debe reponer cuando la existencia sea menor o igual al mínimo
            if (existencia <= minimo)
            {
                MessageBox.Show("El producto \"" + producto + "\" está por reponer.\n" +
                    "Existencia: " + existencia + " | Mínimo: " + minimo,
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ---------------------------------------------------------
        // BOTÓN NUEVO PRODUCTO
        // ---------------------------------------------------------
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            txtCodigo.Clear();
            txtProducto.Clear();
            txtCosto.Clear();
            txtExistencia.Clear();
            txtMinimo.Clear();
            txtMovimiento.Clear();
            rbtSalida.Checked = true;

            BloquearCampos(false);

            registrado = false;
            lblResultado.Text = "Existencia actual: -    Valor del inventario: RD$ 0.00";
            txtCodigo.Focus();
        }

        // ---------------------------------------------------------
        // BOTÓN SALIR
        // ---------------------------------------------------------
        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show("¿Desea salir de la aplicación?", "Confirmar salida",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        // ---------------------------------------------------------
        // MÉTODOS AUXILIARES
        // ---------------------------------------------------------
        private void MostrarResultado()
        {
            // Valor del inventario = existencia x costo
            decimal valor = existencia * costo;
            lblResultado.Text = "Existencia actual: " + existencia +
                "    Valor del inventario: RD$ " +
                valor.ToString("N2", System.Globalization.CultureInfo.InvariantCulture);
        }

        private void BloquearCampos(bool bloquear)
        {
            txtCodigo.ReadOnly = bloquear;
            txtProducto.ReadOnly = bloquear;
            txtCosto.ReadOnly = bloquear;
            txtExistencia.ReadOnly = bloquear;
            txtMinimo.ReadOnly = bloquear;
        }
    }
}
