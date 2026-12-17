namespace Inventario
{
    partial class frmInventario
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el diseñador

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            errorProvider1 = new ErrorProvider(components);
            lblCodigo = new Label();
            txtCodigo = new TextBox();
            lblProducto = new Label();
            txtProducto = new TextBox();
            lblCosto = new Label();
            txtCosto = new TextBox();
            lblExistencia = new Label();
            txtExistencia = new TextBox();
            lblMinimo = new Label();
            txtMinimo = new TextBox();
            lblMovimiento = new Label();
            txtMovimiento = new TextBox();
            rbtEntrada = new RadioButton();
            rbtSalida = new RadioButton();
            lblResultado = new Label();
            btnRegistrar = new Button();
            btnAplicar = new Button();
            btnNuevo = new Button();
            btnSalir = new Button();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();

            // errorProvider1
            errorProvider1.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProvider1.ContainerControl = this;

            // lblCodigo
            lblCodigo.AutoSize = true;
            lblCodigo.Location = new Point(20, 25);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Text = "Código:";

            // txtCodigo
            txtCodigo.Location = new Point(90, 22);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(100, 23);

            // lblProducto
            lblProducto.AutoSize = true;
            lblProducto.Location = new Point(230, 25);
            lblProducto.Name = "lblProducto";
            lblProducto.Text = "Producto:";

            // txtProducto
            txtProducto.Location = new Point(300, 22);
            txtProducto.Name = "txtProducto";
            txtProducto.Size = new Size(250, 23);

            // lblCosto
            lblCosto.AutoSize = true;
            lblCosto.Location = new Point(20, 65);
            lblCosto.Name = "lblCosto";
            lblCosto.Text = "Costo:";

            // txtCosto
            txtCosto.Location = new Point(90, 62);
            txtCosto.Name = "txtCosto";
            txtCosto.Size = new Size(100, 23);

            // lblExistencia
            lblExistencia.AutoSize = true;
            lblExistencia.Location = new Point(210, 65);
            lblExistencia.Name = "lblExistencia";
            lblExistencia.Text = "Existencia:";

            // txtExistencia
            txtExistencia.Location = new Point(285, 62);
            txtExistencia.Name = "txtExistencia";
            txtExistencia.Size = new Size(90, 23);

            // lblMinimo
            lblMinimo.AutoSize = true;
            lblMinimo.Location = new Point(400, 65);
            lblMinimo.Name = "lblMinimo";
            lblMinimo.Text = "Mínimo:";

            // txtMinimo
            txtMinimo.Location = new Point(460, 62);
            txtMinimo.Name = "txtMinimo";
            txtMinimo.Size = new Size(90, 23);

            // lblMovimiento
            lblMovimiento.AutoSize = true;
            lblMovimiento.Location = new Point(20, 108);
            lblMovimiento.Name = "lblMovimiento";
            lblMovimiento.Text = "Movimiento:";

            // txtMovimiento
            txtMovimiento.Location = new Point(110, 105);
            txtMovimiento.Name = "txtMovimiento";
            txtMovimiento.Size = new Size(90, 23);

            // rbtEntrada
            rbtEntrada.AutoSize = true;
            rbtEntrada.Location = new Point(240, 107);
            rbtEntrada.Name = "rbtEntrada";
            rbtEntrada.Text = "Entrada";

            // rbtSalida
            rbtSalida.AutoSize = true;
            rbtSalida.Checked = true;
            rbtSalida.Location = new Point(330, 107);
            rbtSalida.Name = "rbtSalida";
            rbtSalida.TabStop = true;
            rbtSalida.Text = "Salida";

            // lblResultado
            lblResultado.AutoSize = true;
            lblResultado.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblResultado.Location = new Point(20, 155);
            lblResultado.Name = "lblResultado";
            lblResultado.Text = "Existencia actual: -    Valor del inventario: RD$ 0.00";

            // btnRegistrar
            btnRegistrar.Location = new Point(20, 205);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(110, 32);
            btnRegistrar.Text = "Registrar";
            btnRegistrar.Click += btnRegistrar_Click;

            // btnAplicar
            btnAplicar.Location = new Point(145, 205);
            btnAplicar.Name = "btnAplicar";
            btnAplicar.Size = new Size(110, 32);
            btnAplicar.Text = "Aplicar";
            btnAplicar.Click += btnAplicar_Click;

            // btnNuevo
            btnNuevo.Location = new Point(270, 205);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(120, 32);
            btnNuevo.Text = "Nuevo producto";
            btnNuevo.Click += btnNuevo_Click;

            // btnSalir
            btnSalir.Location = new Point(450, 205);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(100, 32);
            btnSalir.Text = "Salir";
            btnSalir.Click += btnSalir_Click;

            // frmInventario
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(580, 260);
            Controls.Add(lblCodigo);
            Controls.Add(txtCodigo);
            Controls.Add(lblProducto);
            Controls.Add(txtProducto);
            Controls.Add(lblCosto);
            Controls.Add(txtCosto);
            Controls.Add(lblExistencia);
            Controls.Add(txtExistencia);
            Controls.Add(lblMinimo);
            Controls.Add(txtMinimo);
            Controls.Add(lblMovimiento);
            Controls.Add(txtMovimiento);
            Controls.Add(rbtEntrada);
            Controls.Add(rbtSalida);
            Controls.Add(lblResultado);
            Controls.Add(btnRegistrar);
            Controls.Add(btnAplicar);
            Controls.Add(btnNuevo);
            Controls.Add(btnSalir);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frmInventario";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Almacén La Económica - Inventario (frmInventario)";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ErrorProvider errorProvider1;
        private Label lblCodigo;
        private TextBox txtCodigo;
        private Label lblProducto;
        private TextBox txtProducto;
        private Label lblCosto;
        private TextBox txtCosto;
        private Label lblExistencia;
        private TextBox txtExistencia;
        private Label lblMinimo;
        private TextBox txtMinimo;
        private Label lblMovimiento;
        private TextBox txtMovimiento;
        private RadioButton rbtEntrada;
        private RadioButton rbtSalida;
        private Label lblResultado;
        private Button btnRegistrar;
        private Button btnAplicar;
        private Button btnNuevo;
        private Button btnSalir;
    }
}
