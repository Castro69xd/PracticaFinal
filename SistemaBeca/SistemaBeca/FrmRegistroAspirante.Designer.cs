namespace SistemaBeca
{
    partial class FrmRegistroAspirante
    {
        private System.ComponentModel.IContainer components = null;

        // ---- Menú y barras ----
        private System.Windows.Forms.MenuStrip menuPrincipal;
        private System.Windows.Forms.ToolStripMenuItem menuArchivo;
        private System.Windows.Forms.ToolStripMenuItem menuEdicion;
        private System.Windows.Forms.ToolStripMenuItem menuRegistros;
        private System.Windows.Forms.ToolStripMenuItem menuReportes;
        private System.Windows.Forms.ToolStripMenuItem menuAyuda;
        private System.Windows.Forms.ToolStripMenuItem menuSalir;

        private System.Windows.Forms.ToolStrip toolBar;
        private System.Windows.Forms.ToolStripButton tbNuevo;
        private System.Windows.Forms.ToolStripButton tbGuardar;

        private System.Windows.Forms.StatusStrip statusBar;
        private System.Windows.Forms.ToolStripStatusLabel lblEstadoConexion;
        private System.Windows.Forms.ToolStripStatusLabel lblUsuario;

        // ---- GroupBox: Datos personales ----
        private System.Windows.Forms.GroupBox grpDatosPersonales;
        private System.Windows.Forms.Label lblDui;
        private System.Windows.Forms.TextBox txtDui;
        private System.Windows.Forms.Label lblNombres;
        private System.Windows.Forms.TextBox txtNombres;
        private System.Windows.Forms.Label lblApellidos;
        private System.Windows.Forms.TextBox txtApellidos;
        private System.Windows.Forms.Label lblNacimiento;
        private System.Windows.Forms.DateTimePicker dtpNacimiento;
        private System.Windows.Forms.Label lblSexo;
        private System.Windows.Forms.RadioButton rbFemenino;
        private System.Windows.Forms.RadioButton rbMasculino;

        // ---- GroupBox: Contacto ----
        private System.Windows.Forms.GroupBox grpContacto;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.MaskedTextBox txtTelefono;
        private System.Windows.Forms.Label lblCorreo;
        private System.Windows.Forms.TextBox txtCorreo;

        // ---- GroupBox: Datos académicos y económicos ----
        private System.Windows.Forms.GroupBox grpAcademico;
        private System.Windows.Forms.Label lblInstitucion;
        private System.Windows.Forms.TextBox txtInstitucion;
        private System.Windows.Forms.Label lblPromedio;
        private System.Windows.Forms.NumericUpDown txtPromedio;
        private System.Windows.Forms.Label lblIngreso;
        private System.Windows.Forms.NumericUpDown txtIngreso;
        private System.Windows.Forms.Label lblTipoBeca;
        private System.Windows.Forms.ComboBox cmbTipoBeca;

        // ---- Botones (estilo por defecto de WinForms, sin personalizar) ----
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnGuardar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            // ===================== MENÚ =====================
            this.menuPrincipal = new System.Windows.Forms.MenuStrip();
            this.menuArchivo = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSalir = new System.Windows.Forms.ToolStripMenuItem();
            this.menuEdicion = new System.Windows.Forms.ToolStripMenuItem();
            this.menuRegistros = new System.Windows.Forms.ToolStripMenuItem();
            this.menuReportes = new System.Windows.Forms.ToolStripMenuItem();
            this.menuAyuda = new System.Windows.Forms.ToolStripMenuItem();

            this.menuArchivo.Text = "&Archivo";
            this.menuSalir.Text = "&Salir";
            this.menuSalir.Click += (s, e) => this.Close();
            this.menuArchivo.DropDownItems.Add(this.menuSalir);

            this.menuEdicion.Text = "&Edición";
            this.menuRegistros.Text = "&Registros";
            this.menuReportes.Text = "&Reportes";
            this.menuAyuda.Text = "Ay&uda";

            this.menuPrincipal.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuArchivo, this.menuEdicion, this.menuRegistros, this.menuReportes, this.menuAyuda
            });
            this.menuPrincipal.Dock = System.Windows.Forms.DockStyle.Top;

            // ===================== TOOLBAR =====================
            this.toolBar = new System.Windows.Forms.ToolStrip();
            this.tbNuevo = new System.Windows.Forms.ToolStripButton { Text = "Nuevo" };
            this.tbGuardar = new System.Windows.Forms.ToolStripButton { Text = "Guardar" };
            this.tbNuevo.Click += (s, e) => this.btnLimpiar_Click(s, e);
            this.tbGuardar.Click += (s, e) => this.btnGuardar_Click(s, e);
            this.toolBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.tbNuevo, this.tbGuardar
            });
            this.toolBar.Dock = System.Windows.Forms.DockStyle.Top;

            // ===================== STATUS BAR =====================
            this.statusBar = new System.Windows.Forms.StatusStrip();
            this.lblEstadoConexion = new System.Windows.Forms.ToolStripStatusLabel("Conectado a: SisBecas_DB");
            this.lblUsuario = new System.Windows.Forms.ToolStripStatusLabel("Listo") { Spring = true, TextAlign = System.Drawing.ContentAlignment.MiddleRight };
            this.statusBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.lblEstadoConexion, this.lblUsuario
            });
            this.statusBar.Dock = System.Windows.Forms.DockStyle.Bottom;

            // ===================== GRUPO: DATOS PERSONALES =====================
            this.grpDatosPersonales = new System.Windows.Forms.GroupBox {
                Text = "Datos personales", Location = new System.Drawing.Point(15, 65), Size = new System.Drawing.Size(430, 190)
            };

            this.lblDui = new System.Windows.Forms.Label { Text = "DUI *:", Location = new System.Drawing.Point(15, 30), AutoSize = true };
            this.txtDui = new System.Windows.Forms.TextBox { Location = new System.Drawing.Point(140, 27), Width = 120, MaxLength = 10 };

            this.lblNombres = new System.Windows.Forms.Label { Text = "Nombres *:", Location = new System.Drawing.Point(15, 62), AutoSize = true };
            this.txtNombres = new System.Windows.Forms.TextBox { Location = new System.Drawing.Point(140, 59), Width = 260, MaxLength = 60 };

            this.lblApellidos = new System.Windows.Forms.Label { Text = "Apellidos *:", Location = new System.Drawing.Point(15, 94), AutoSize = true };
            this.txtApellidos = new System.Windows.Forms.TextBox { Location = new System.Drawing.Point(140, 91), Width = 260, MaxLength = 60 };

            this.lblNacimiento = new System.Windows.Forms.Label { Text = "F. nacim. *:", Location = new System.Drawing.Point(15, 126), AutoSize = true };
            this.dtpNacimiento = new System.Windows.Forms.DateTimePicker {
                Location = new System.Drawing.Point(140, 122), Width = 130, Format = System.Windows.Forms.DateTimePickerFormat.Short
            };

            this.lblSexo = new System.Windows.Forms.Label { Text = "Sexo *:", Location = new System.Drawing.Point(15, 158), AutoSize = true };
            this.rbFemenino = new System.Windows.Forms.RadioButton { Text = "Femenino", Location = new System.Drawing.Point(140, 156), AutoSize = true, Checked = true };
            this.rbMasculino = new System.Windows.Forms.RadioButton { Text = "Masculino", Location = new System.Drawing.Point(240, 156), AutoSize = true };

            this.grpDatosPersonales.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblDui, this.txtDui, this.lblNombres, this.txtNombres,
                this.lblApellidos, this.txtApellidos, this.lblNacimiento, this.dtpNacimiento,
                this.lblSexo, this.rbFemenino, this.rbMasculino
            });

            // ===================== GRUPO: CONTACTO =====================
            this.grpContacto = new System.Windows.Forms.GroupBox {
                Text = "Contacto", Location = new System.Drawing.Point(15, 265), Size = new System.Drawing.Size(430, 80)
            };

            this.lblTelefono = new System.Windows.Forms.Label { Text = "Teléfono *:", Location = new System.Drawing.Point(15, 30), AutoSize = true };
            this.txtTelefono = new System.Windows.Forms.MaskedTextBox { Location = new System.Drawing.Point(140, 27), Width = 100, Mask = "0000-0000" };

            this.lblCorreo = new System.Windows.Forms.Label { Text = "Correo:", Location = new System.Drawing.Point(15, 60), AutoSize = true };
            this.txtCorreo = new System.Windows.Forms.TextBox { Location = new System.Drawing.Point(140, 56), Width = 260, MaxLength = 80 };

            this.grpContacto.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTelefono, this.txtTelefono, this.lblCorreo, this.txtCorreo
            });

            // ===================== GRUPO: ACADÉMICO Y ECONÓMICO =====================
            this.grpAcademico = new System.Windows.Forms.GroupBox {
                Text = "Datos académicos y económicos", Location = new System.Drawing.Point(15, 355), Size = new System.Drawing.Size(430, 160)
            };

            this.lblInstitucion = new System.Windows.Forms.Label { Text = "Institución *:", Location = new System.Drawing.Point(15, 30), AutoSize = true };
            this.txtInstitucion = new System.Windows.Forms.TextBox { Location = new System.Drawing.Point(140, 27), Width = 260, MaxLength = 100 };

            this.lblPromedio = new System.Windows.Forms.Label { Text = "Promedio *:", Location = new System.Drawing.Point(15, 62), AutoSize = true };
            this.txtPromedio = new System.Windows.Forms.NumericUpDown {
                Location = new System.Drawing.Point(140, 59), Width = 80,
                DecimalPlaces = 2, Minimum = 6.00M, Maximum = 10.00M, Value = 6.00M, Increment = 0.01M
            };

            this.lblIngreso = new System.Windows.Forms.Label { Text = "Ingreso fam. *:", Location = new System.Drawing.Point(15, 94), AutoSize = true };
            this.txtIngreso = new System.Windows.Forms.NumericUpDown {
                Location = new System.Drawing.Point(140, 91), Width = 100,
                DecimalPlaces = 2, Minimum = 0, Maximum = 9999.99M, Increment = 5.00M
            };

            this.lblTipoBeca = new System.Windows.Forms.Label { Text = "Tipo de beca *:", Location = new System.Drawing.Point(15, 126), AutoSize = true };
            this.cmbTipoBeca = new System.Windows.Forms.ComboBox {
                Location = new System.Drawing.Point(140, 122), Width = 260,
                DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            };

            this.grpAcademico.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblInstitucion, this.txtInstitucion, this.lblPromedio, this.txtPromedio,
                this.lblIngreso, this.txtIngreso, this.lblTipoBeca, this.cmbTipoBeca
            });

            // ===================== BOTONES (estilo por defecto) =====================
            this.btnLimpiar = new System.Windows.Forms.Button {
                Text = "Limpiar", Location = new System.Drawing.Point(15, 530), Size = new System.Drawing.Size(100, 32)
            };
            this.btnCancelar = new System.Windows.Forms.Button {
                Text = "Cancelar", Location = new System.Drawing.Point(230, 530), Size = new System.Drawing.Size(100, 32)
            };
            this.btnGuardar = new System.Windows.Forms.Button {
                Text = "Guardar", Location = new System.Drawing.Point(345, 530), Size = new System.Drawing.Size(100, 32)
            };

            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);

            // ===================== FORM =====================
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(462, 600);
            this.Text = "SistemaBeca — Registro de Aspirantes";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            this.Controls.Add(this.grpDatosPersonales);
            this.Controls.Add(this.grpContacto);
            this.Controls.Add(this.grpAcademico);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.toolBar);
            this.Controls.Add(this.statusBar);
            this.Controls.Add(this.menuPrincipal);
            this.MainMenuStrip = this.menuPrincipal;

            this.Load += new System.EventHandler(this.FrmRegistroAspirante_Load);
        }
    }
}
