namespace prySilvaER3
{
    public partial class frmRepuestos : Form
    {
        public frmRepuestos()
        {
            InitializeComponent();
        }

        public struct REPUESTOS
        {
            public string Marca;
            public string Origen;
            public int NumeroRepuesto;
            public string Descripcion;
            public float Precio;
        };

        const int MAX = 100;
        public REPUESTOS[] R;
        public int cantRepuestos = 0;

        private void limpiarCarga()
        {
            lstMarca1.Text = "";
            lstOrigen1.Text = "";
            txtNumeroRepuesto.Clear();
            txtDescripcion.Clear();
            numPrecio.Value = 0;
            
            lstMarca2.Text = "";
            optNacional.Checked = true;
        }

        private void frmRepuestos_Load(object sender, EventArgs e)
        {
            R = new REPUESTOS[MAX];
            cantRepuestos = 0;

            limpiarCarga();
        }

        private void txtNumeroRepuesto_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            // NO es un dígito y NO es Backspace ?
            if (!(Char.IsDigit(e.KeyChar)) && (e.KeyChar != (char)Keys.Back))
            {
                e.Handled = true;
            }
        }

        private bool buscarRepuesto(int num)
        {
            bool existe = false;
            int i = 0;

            while (i < cantRepuestos)
            {
                if (num == R[i].NumeroRepuesto)
                {
                    existe = true;
                    break;
                }
                i++;
            }
            return existe;
        }

        private bool validaciones()
        {
            bool resultado = false;

            if (lstMarca1.Text != "" && lstOrigen1.Text != ""
            && txtNumeroRepuesto.Text != "" && txtDescripcion.Text != "")
            {
                if (!buscarRepuesto(int.Parse(txtNumeroRepuesto.Text)))
                {
                    resultado = true;
                }
                else
                {
                    MessageBox.Show("El Número de repuesto ingresado ya existe", "Atención",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Debe completar los datos faltantes", "Atención",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            return resultado;
        }

        private void cmdRegistrar_Click_1(object sender, EventArgs e)
        {
            if (validaciones())
            {
                R[cantRepuestos].Marca = lstMarca1.Text;
                R[cantRepuestos].Origen = lstOrigen1.Text;
                R[cantRepuestos].NumeroRepuesto = int.Parse(txtNumeroRepuesto.Text);
                R[cantRepuestos].Descripcion = txtDescripcion.Text;
                R[cantRepuestos].Precio = float.Parse(numPrecio.Value.ToString());
                cantRepuestos++;

                if (cantRepuestos == MAX)
                {
                    MessageBox.Show("Se completó la capacidad de carga de datos",
                        "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                    cmdRegistrar.Enabled = false;
                }
                limpiarCarga();
            }
        }

        private void cmdConsultar_Click(object sender, EventArgs e)
        {
            string marca = lstMarca2.Text;
            string origen;
            bool Noexiste = true;

            lbConsulta.Items.Clear();

            if (optNacional.Checked == true)
            {
                origen = "N";
            }
            else
            {
                origen = "I";
            }

            for (int i = 0; i < cantRepuestos; i++)
            {
                if (R[i].Marca == marca && R[i].Origen == origen)
                {
                    lbConsulta.Items.Add("N° Repuesto: " + R[i].NumeroRepuesto +
                    " - Descripción: " + R[i].Descripcion +
                    " - Precio: $" + R[i].Precio.ToString("0.00"));

                    Noexiste = false;
                }
            }

            if (Noexiste)
            {
                lbConsulta.Items.Add("No existen repuestos para la marca y origen seleccionados.");
            }

            limpiarCarga();
        }

        private void cmdSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}