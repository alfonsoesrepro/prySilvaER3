namespace prySilvaER3
{
    partial class frmRepuestos
    {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRepuestos));
            cmdConsultar = new Button();
            grpConsulta = new GroupBox();
            lbConsulta = new ListBox();
            optImportado = new RadioButton();
            optNacional = new RadioButton();
            lstMarca2 = new ComboBox();
            lblOrigen2 = new Label();
            lblMarca2 = new Label();
            cmdSalir = new Button();
            cmdRegistrar = new Button();
            grpRegistro = new GroupBox();
            numPrecio = new NumericUpDown();
            lblSigno = new Label();
            lblPrecio = new Label();
            txtNumeroRepuesto = new TextBox();
            lstOrigen1 = new ComboBox();
            lstMarca1 = new ComboBox();
            txtDescripcion = new TextBox();
            lblDescripcion = new Label();
            lblNumeroRepuesto = new Label();
            lblOrigen1 = new Label();
            lblMarca1 = new Label();
            grpConsulta.SuspendLayout();
            grpRegistro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numPrecio).BeginInit();
            SuspendLayout();
            // 
            // cmdConsultar
            // 
            cmdConsultar.Location = new Point(447, 282);
            cmdConsultar.Name = "cmdConsultar";
            cmdConsultar.Size = new Size(97, 32);
            cmdConsultar.TabIndex = 9;
            cmdConsultar.Text = "Consultar";
            cmdConsultar.UseVisualStyleBackColor = true;
            cmdConsultar.Click += cmdConsultar_Click;
            // 
            // grpConsulta
            // 
            grpConsulta.Controls.Add(lbConsulta);
            grpConsulta.Controls.Add(optImportado);
            grpConsulta.Controls.Add(optNacional);
            grpConsulta.Controls.Add(lstMarca2);
            grpConsulta.Controls.Add(lblOrigen2);
            grpConsulta.Controls.Add(lblMarca2);
            grpConsulta.Location = new Point(12, 264);
            grpConsulta.Name = "grpConsulta";
            grpConsulta.Size = new Size(414, 245);
            grpConsulta.TabIndex = 8;
            grpConsulta.TabStop = false;
            grpConsulta.Text = "Búsqueda";
            // 
            // lbConsulta
            // 
            lbConsulta.FormattingEnabled = true;
            lbConsulta.ItemHeight = 15;
            lbConsulta.Location = new Point(16, 135);
            lbConsulta.Name = "lbConsulta";
            lbConsulta.Size = new Size(369, 94);
            lbConsulta.TabIndex = 12;
            // 
            // optImportado
            // 
            optImportado.AutoSize = true;
            optImportado.Location = new Point(249, 93);
            optImportado.Name = "optImportado";
            optImportado.Size = new Size(81, 19);
            optImportado.TabIndex = 11;
            optImportado.TabStop = true;
            optImportado.Text = "Importado";
            optImportado.UseVisualStyleBackColor = true;
            // 
            // optNacional
            // 
            optNacional.AutoSize = true;
            optNacional.Location = new Point(249, 68);
            optNacional.Name = "optNacional";
            optNacional.Size = new Size(72, 19);
            optNacional.TabIndex = 10;
            optNacional.TabStop = true;
            optNacional.Text = "Nacional";
            optNacional.UseVisualStyleBackColor = true;
            // 
            // lstMarca2
            // 
            lstMarca2.FormattingEnabled = true;
            lstMarca2.Items.AddRange(new object[] { "P", "F", "R" });
            lstMarca2.Location = new Point(249, 24);
            lstMarca2.Name = "lstMarca2";
            lstMarca2.Size = new Size(81, 23);
            lstMarca2.TabIndex = 9;
            // 
            // lblOrigen2
            // 
            lblOrigen2.AutoSize = true;
            lblOrigen2.Location = new Point(16, 72);
            lblOrigen2.Name = "lblOrigen2";
            lblOrigen2.Size = new Size(43, 15);
            lblOrigen2.TabIndex = 1;
            lblOrigen2.Text = "Origen";
            // 
            // lblMarca2
            // 
            lblMarca2.AutoSize = true;
            lblMarca2.Location = new Point(16, 35);
            lblMarca2.Name = "lblMarca2";
            lblMarca2.Size = new Size(40, 15);
            lblMarca2.TabIndex = 0;
            lblMarca2.Text = "Marca";
            // 
            // cmdSalir
            // 
            cmdSalir.Location = new Point(447, 102);
            cmdSalir.Name = "cmdSalir";
            cmdSalir.Size = new Size(97, 32);
            cmdSalir.TabIndex = 7;
            cmdSalir.Text = "Salir";
            cmdSalir.UseVisualStyleBackColor = true;
            cmdSalir.Click += cmdSalir_Click;
            // 
            // cmdRegistrar
            // 
            cmdRegistrar.Location = new Point(447, 30);
            cmdRegistrar.Name = "cmdRegistrar";
            cmdRegistrar.Size = new Size(97, 34);
            cmdRegistrar.TabIndex = 6;
            cmdRegistrar.Text = "Registrar";
            cmdRegistrar.UseVisualStyleBackColor = true;
            cmdRegistrar.Click += cmdRegistrar_Click_1;
            // 
            // grpRegistro
            // 
            grpRegistro.Controls.Add(numPrecio);
            grpRegistro.Controls.Add(lblSigno);
            grpRegistro.Controls.Add(lblPrecio);
            grpRegistro.Controls.Add(txtNumeroRepuesto);
            grpRegistro.Controls.Add(lstOrigen1);
            grpRegistro.Controls.Add(lstMarca1);
            grpRegistro.Controls.Add(txtDescripcion);
            grpRegistro.Controls.Add(lblDescripcion);
            grpRegistro.Controls.Add(lblNumeroRepuesto);
            grpRegistro.Controls.Add(lblOrigen1);
            grpRegistro.Controls.Add(lblMarca1);
            grpRegistro.Location = new Point(12, 12);
            grpRegistro.Name = "grpRegistro";
            grpRegistro.Size = new Size(414, 231);
            grpRegistro.TabIndex = 5;
            grpRegistro.TabStop = false;
            grpRegistro.Text = "Registro";
            // 
            // numPrecio
            // 
            numPrecio.Location = new Point(165, 182);
            numPrecio.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numPrecio.Name = "numPrecio";
            numPrecio.Size = new Size(85, 23);
            numPrecio.TabIndex = 14;
            // 
            // lblSigno
            // 
            lblSigno.AutoSize = true;
            lblSigno.Location = new Point(146, 184);
            lblSigno.Name = "lblSigno";
            lblSigno.Size = new Size(13, 15);
            lblSigno.TabIndex = 13;
            lblSigno.Text = "$";
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(16, 184);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(40, 15);
            lblPrecio.TabIndex = 11;
            lblPrecio.Text = "Precio";
            // 
            // txtNumeroRepuesto
            // 
            txtNumeroRepuesto.Location = new Point(165, 107);
            txtNumeroRepuesto.MaxLength = 6;
            txtNumeroRepuesto.Name = "txtNumeroRepuesto";
            txtNumeroRepuesto.Size = new Size(85, 23);
            txtNumeroRepuesto.TabIndex = 10;
            txtNumeroRepuesto.KeyPress += txtNumeroRepuesto_KeyPress_1;
            // 
            // lstOrigen1
            // 
            lstOrigen1.FormattingEnabled = true;
            lstOrigen1.Items.AddRange(new object[] { "N", "I" });
            lstOrigen1.Location = new Point(165, 70);
            lstOrigen1.Name = "lstOrigen1";
            lstOrigen1.Size = new Size(85, 23);
            lstOrigen1.TabIndex = 9;
            // 
            // lstMarca1
            // 
            lstMarca1.FormattingEnabled = true;
            lstMarca1.Items.AddRange(new object[] { "P", "F", "R" });
            lstMarca1.Location = new Point(165, 34);
            lstMarca1.Name = "lstMarca1";
            lstMarca1.Size = new Size(85, 23);
            lstMarca1.TabIndex = 8;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(165, 144);
            txtDescripcion.MaxLength = 50;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(220, 23);
            txtDescripcion.TabIndex = 7;
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new Point(16, 147);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(69, 15);
            lblDescripcion.TabIndex = 3;
            lblDescripcion.Text = "Descripción";
            // 
            // lblNumeroRepuesto
            // 
            lblNumeroRepuesto.AutoSize = true;
            lblNumeroRepuesto.Location = new Point(16, 110);
            lblNumeroRepuesto.Name = "lblNumeroRepuesto";
            lblNumeroRepuesto.Size = new Size(119, 15);
            lblNumeroRepuesto.TabIndex = 2;
            lblNumeroRepuesto.Text = "Número de Repuesto";
            // 
            // lblOrigen1
            // 
            lblOrigen1.AutoSize = true;
            lblOrigen1.Location = new Point(16, 73);
            lblOrigen1.Name = "lblOrigen1";
            lblOrigen1.Size = new Size(43, 15);
            lblOrigen1.TabIndex = 1;
            lblOrigen1.Text = "Origen";
            // 
            // lblMarca1
            // 
            lblMarca1.AutoSize = true;
            lblMarca1.Location = new Point(16, 37);
            lblMarca1.Name = "lblMarca1";
            lblMarca1.Size = new Size(40, 15);
            lblMarca1.TabIndex = 0;
            lblMarca1.Text = "Marca";
            // 
            // frmRepuestos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(568, 521);
            Controls.Add(cmdConsultar);
            Controls.Add(grpConsulta);
            Controls.Add(cmdSalir);
            Controls.Add(cmdRegistrar);
            Controls.Add(grpRegistro);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "frmRepuestos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Repuestos de Autos";
            Load += frmRepuestos_Load;
            grpConsulta.ResumeLayout(false);
            grpConsulta.PerformLayout();
            grpRegistro.ResumeLayout(false);
            grpRegistro.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numPrecio).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button cmdConsultar;
        private GroupBox grpConsulta;
        private Label lblOrigen2;
        private Label lblMarca2;
        private Button cmdSalir;
        private Button cmdRegistrar;
        private GroupBox grpRegistro;
        private TextBox txtDescripcion;
        private Label lblDescripcion;
        private Label lblNumeroRepuesto;
        private Label lblOrigen1;
        private Label lblMarca1;
        private ComboBox lstOrigen1;
        private ComboBox lstMarca1;
        private TextBox txtNumeroRepuesto;
        private Label lblPrecio;
        private Label lblSigno;
        private ComboBox lstMarca2;
        private RadioButton optImportado;
        private RadioButton optNacional;
        private ListBox lbConsulta;
        private NumericUpDown numPrecio;
    }
}
