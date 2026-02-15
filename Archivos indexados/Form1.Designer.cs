namespace Archivos_indexados
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            toolStrip1 = new ToolStrip();
            btnNuevo = new ToolStripButton();
            btnAbrir = new ToolStripButton();
            btnGuardar = new ToolStripButton();
            btnRenombrar = new ToolStripButton();
            toolStripSeparator1 = new ToolStripSeparator();
            btnAgregar = new ToolStripButton();
            btnModificar = new ToolStripButton();
            btnEliminar = new ToolStripButton();
            toolStripSeparator2 = new ToolStripSeparator();
            btnBuscar = new ToolStripButton();
            lblArchivo = new ToolStripLabel();
            splitContainer1 = new SplitContainer();
            groupBox1 = new GroupBox();
            dgvIndice = new DataGridView();
            ColClave = new DataGridViewTextBoxColumn();
            ColPosicion = new DataGridViewTextBoxColumn();
            splitContainer2 = new SplitContainer();
            groupBox2 = new GroupBox();
            dgvDatos = new DataGridView();
            ColId = new DataGridViewTextBoxColumn();
            ColNombre = new DataGridViewTextBoxColumn();
            ColApellido = new DataGridViewTextBoxColumn();
            ColEdad = new DataGridViewTextBoxColumn();
            ColCiudad = new DataGridViewTextBoxColumn();
            ColActivo = new DataGridViewTextBoxColumn();
            groupBox3 = new GroupBox();
            btnCancelar = new Button();
            btnAceptar = new Button();
            chkActivo = new CheckBox();
            txtCiudad = new TextBox();
            label5 = new Label();
            txtEdad = new TextBox();
            label4 = new Label();
            txtApellido = new TextBox();
            label3 = new Label();
            txtNombre = new TextBox();
            label2 = new Label();
            txtId = new TextBox();
            label1 = new Label();
            toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvIndice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).BeginInit();
            splitContainer2.Panel1.SuspendLayout();
            splitContainer2.Panel2.SuspendLayout();
            splitContainer2.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).BeginInit();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Items.AddRange(new ToolStripItem[] { btnNuevo, btnAbrir, btnGuardar, btnRenombrar, toolStripSeparator1, btnAgregar, btnModificar, btnEliminar, toolStripSeparator2, btnBuscar, lblArchivo });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(1371, 27);
            toolStrip1.TabIndex = 0;
            // 
            // btnNuevo
            // 
            btnNuevo.Image = (Image)resources.GetObject("btnNuevo.Image");
            btnNuevo.ImageTransparentColor = Color.Magenta;
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(76, 24);
            btnNuevo.Text = "Nuevo";
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnAbrir
            // 
            btnAbrir.Image = (Image)resources.GetObject("btnAbrir.Image");
            btnAbrir.ImageTransparentColor = Color.Magenta;
            btnAbrir.Name = "btnAbrir";
            btnAbrir.Size = new Size(66, 24);
            btnAbrir.Text = "Abrir";
            btnAbrir.Click += btnAbrir_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Image = (Image)resources.GetObject("btnGuardar.Image");
            btnGuardar.ImageTransparentColor = Color.Magenta;
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(86, 24);
            btnGuardar.Text = "Guardar";
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnRenombrar
            // 
            btnRenombrar.Image = (Image)resources.GetObject("btnRenombrar.Image");
            btnRenombrar.ImageTransparentColor = Color.Magenta;
            btnRenombrar.Name = "btnRenombrar";
            btnRenombrar.Size = new Size(107, 24);
            btnRenombrar.Text = "Renombrar";
            btnRenombrar.Click += btnRenombrar_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 27);
            // 
            // btnAgregar
            // 
            btnAgregar.Image = (Image)resources.GetObject("btnAgregar.Image");
            btnAgregar.ImageTransparentColor = Color.Magenta;
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(87, 24);
            btnAgregar.Text = "Agregar";
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnModificar
            // 
            btnModificar.Image = (Image)resources.GetObject("btnModificar.Image");
            btnModificar.ImageTransparentColor = Color.Magenta;
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(97, 24);
            btnModificar.Text = "Modificar";
            btnModificar.Click += btnModificar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Image = (Image)resources.GetObject("btnEliminar.Image");
            btnEliminar.ImageTransparentColor = Color.Magenta;
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(87, 24);
            btnEliminar.Text = "Eliminar";
            btnEliminar.Click += btnEliminar_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(6, 27);
            // 
            // btnBuscar
            // 
            btnBuscar.Image = (Image)resources.GetObject("btnBuscar.Image");
            btnBuscar.ImageTransparentColor = Color.Magenta;
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(76, 24);
            btnBuscar.Text = "Buscar";
            btnBuscar.Click += btnBuscar_Click;
            // 
            // lblArchivo
            // 
            lblArchivo.Alignment = ToolStripItemAlignment.Right;
            lblArchivo.Name = "lblArchivo";
            lblArchivo.Size = new Size(133, 24);
            lblArchivo.Text = "Sin archivo abierto";
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 27);
            splitContainer1.Margin = new Padding(3, 4, 3, 4);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(groupBox1);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(splitContainer2);
            splitContainer1.Size = new Size(1371, 840);
            splitContainer1.SplitterDistance = 342;
            splitContainer1.SplitterWidth = 5;
            splitContainer1.TabIndex = 1;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dgvIndice);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Margin = new Padding(3, 4, 3, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(11, 13, 11, 13);
            groupBox1.Size = new Size(342, 840);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Índice (Clave → Posición)";
            // 
            // dgvIndice
            // 
            dgvIndice.AllowUserToAddRows = false;
            dgvIndice.AllowUserToDeleteRows = false;
            dgvIndice.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvIndice.Columns.AddRange(new DataGridViewColumn[] { ColClave, ColPosicion });
            dgvIndice.Dock = DockStyle.Fill;
            dgvIndice.Location = new Point(11, 33);
            dgvIndice.Margin = new Padding(3, 4, 3, 4);
            dgvIndice.Name = "dgvIndice";
            dgvIndice.ReadOnly = true;
            dgvIndice.RowHeadersWidth = 51;
            dgvIndice.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvIndice.Size = new Size(320, 794);
            dgvIndice.TabIndex = 0;
            // 
            // ColClave
            // 
            ColClave.HeaderText = "Clave (ID)";
            ColClave.MinimumWidth = 6;
            ColClave.Name = "ColClave";
            ColClave.ReadOnly = true;
            ColClave.Width = 125;
            // 
            // ColPosicion
            // 
            ColPosicion.HeaderText = "Posición";
            ColPosicion.MinimumWidth = 6;
            ColPosicion.Name = "ColPosicion";
            ColPosicion.ReadOnly = true;
            ColPosicion.Width = 125;
            // 
            // splitContainer2
            // 
            splitContainer2.Dock = DockStyle.Fill;
            splitContainer2.Location = new Point(0, 0);
            splitContainer2.Margin = new Padding(3, 4, 3, 4);
            splitContainer2.Name = "splitContainer2";
            splitContainer2.Orientation = Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            splitContainer2.Panel1.Controls.Add(groupBox2);
            // 
            // splitContainer2.Panel2
            // 
            splitContainer2.Panel2.Controls.Add(groupBox3);
            splitContainer2.Size = new Size(1024, 840);
            splitContainer2.SplitterDistance = 537;
            splitContainer2.SplitterWidth = 5;
            splitContainer2.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvDatos);
            groupBox2.Dock = DockStyle.Fill;
            groupBox2.Location = new Point(0, 0);
            groupBox2.Margin = new Padding(3, 4, 3, 4);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(11, 13, 11, 13);
            groupBox2.Size = new Size(1024, 537);
            groupBox2.TabIndex = 0;
            groupBox2.TabStop = false;
            groupBox2.Text = "Registros de Datos";
            // 
            // dgvDatos
            // 
            dgvDatos.AllowUserToAddRows = false;
            dgvDatos.AllowUserToDeleteRows = false;
            dgvDatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDatos.Columns.AddRange(new DataGridViewColumn[] { ColId, ColNombre, ColApellido, ColEdad, ColCiudad, ColActivo });
            dgvDatos.Dock = DockStyle.Fill;
            dgvDatos.Location = new Point(11, 33);
            dgvDatos.Margin = new Padding(3, 4, 3, 4);
            dgvDatos.Name = "dgvDatos";
            dgvDatos.ReadOnly = true;
            dgvDatos.RowHeadersWidth = 51;
            dgvDatos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDatos.Size = new Size(1002, 491);
            dgvDatos.TabIndex = 0;
            dgvDatos.SelectionChanged += dgvDatos_SelectionChanged;
            // 
            // ColId
            // 
            ColId.HeaderText = "ID";
            ColId.MinimumWidth = 6;
            ColId.Name = "ColId";
            ColId.ReadOnly = true;
            ColId.Width = 125;
            // 
            // ColNombre
            // 
            ColNombre.HeaderText = "Nombre";
            ColNombre.MinimumWidth = 6;
            ColNombre.Name = "ColNombre";
            ColNombre.ReadOnly = true;
            ColNombre.Width = 150;
            // 
            // ColApellido
            // 
            ColApellido.HeaderText = "Apellido";
            ColApellido.MinimumWidth = 6;
            ColApellido.Name = "ColApellido";
            ColApellido.ReadOnly = true;
            ColApellido.Width = 150;
            // 
            // ColEdad
            // 
            ColEdad.HeaderText = "Edad";
            ColEdad.MinimumWidth = 6;
            ColEdad.Name = "ColEdad";
            ColEdad.ReadOnly = true;
            ColEdad.Width = 125;
            // 
            // ColCiudad
            // 
            ColCiudad.HeaderText = "Ciudad";
            ColCiudad.MinimumWidth = 6;
            ColCiudad.Name = "ColCiudad";
            ColCiudad.ReadOnly = true;
            ColCiudad.Width = 150;
            // 
            // ColActivo
            // 
            ColActivo.HeaderText = "Activo";
            ColActivo.MinimumWidth = 6;
            ColActivo.Name = "ColActivo";
            ColActivo.ReadOnly = true;
            ColActivo.Width = 125;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(btnCancelar);
            groupBox3.Controls.Add(btnAceptar);
            groupBox3.Controls.Add(chkActivo);
            groupBox3.Controls.Add(txtCiudad);
            groupBox3.Controls.Add(label5);
            groupBox3.Controls.Add(txtEdad);
            groupBox3.Controls.Add(label4);
            groupBox3.Controls.Add(txtApellido);
            groupBox3.Controls.Add(label3);
            groupBox3.Controls.Add(txtNombre);
            groupBox3.Controls.Add(label2);
            groupBox3.Controls.Add(txtId);
            groupBox3.Controls.Add(label1);
            groupBox3.Dock = DockStyle.Fill;
            groupBox3.Location = new Point(0, 0);
            groupBox3.Margin = new Padding(3, 4, 3, 4);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(11, 13, 11, 13);
            groupBox3.Size = new Size(1024, 298);
            groupBox3.TabIndex = 0;
            groupBox3.TabStop = false;
            groupBox3.Text = "Edición de Registro";
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(594, 227);
            btnCancelar.Margin = new Padding(3, 4, 3, 4);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(114, 40);
            btnCancelar.TabIndex = 12;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(457, 227);
            btnAceptar.Margin = new Padding(3, 4, 3, 4);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(114, 40);
            btnAceptar.TabIndex = 11;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // chkActivo
            // 
            chkActivo.AutoSize = true;
            chkActivo.Location = new Point(594, 173);
            chkActivo.Margin = new Padding(3, 4, 3, 4);
            chkActivo.Name = "chkActivo";
            chkActivo.Size = new Size(73, 24);
            chkActivo.TabIndex = 10;
            chkActivo.Text = "Activo";
            chkActivo.UseVisualStyleBackColor = true;
            // 
            // txtCiudad
            // 
            txtCiudad.Location = new Point(594, 120);
            txtCiudad.Margin = new Padding(3, 4, 3, 4);
            txtCiudad.Name = "txtCiudad";
            txtCiudad.Size = new Size(285, 27);
            txtCiudad.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(594, 93);
            label5.Name = "label5";
            label5.Size = new Size(59, 20);
            label5.TabIndex = 8;
            label5.Text = "Ciudad:";
            // 
            // txtEdad
            // 
            txtEdad.Location = new Point(594, 53);
            txtEdad.Margin = new Padding(3, 4, 3, 4);
            txtEdad.Name = "txtEdad";
            txtEdad.Size = new Size(114, 27);
            txtEdad.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(594, 27);
            label4.Name = "label4";
            label4.Size = new Size(46, 20);
            label4.TabIndex = 6;
            label4.Text = "Edad:";
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(114, 173);
            txtApellido.Margin = new Padding(3, 4, 3, 4);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(399, 27);
            txtApellido.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(23, 177);
            label3.Name = "label3";
            label3.Size = new Size(69, 20);
            label3.TabIndex = 4;
            label3.Text = "Apellido:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(114, 107);
            txtNombre.Margin = new Padding(3, 4, 3, 4);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(399, 27);
            txtNombre.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(23, 111);
            label2.Name = "label2";
            label2.Size = new Size(67, 20);
            label2.TabIndex = 2;
            label2.Text = "Nombre:";
            // 
            // txtId
            // 
            txtId.Location = new Point(114, 40);
            txtId.Margin = new Padding(3, 4, 3, 4);
            txtId.Name = "txtId";
            txtId.Size = new Size(171, 27);
            txtId.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(23, 44);
            label1.Name = "label1";
            label1.Size = new Size(77, 20);
            label1.TabIndex = 0;
            label1.Text = "ID (Clave):";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1371, 867);
            Controls.Add(splitContainer1);
            Controls.Add(toolStrip1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Archivo Secuencial Indexado";
            Load += Form1_Load;
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvIndice).EndInit();
            splitContainer2.Panel1.ResumeLayout(false);
            splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer2).EndInit();
            splitContainer2.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDatos).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStrip toolStrip1;
        private ToolStripButton btnNuevo;
        private ToolStripButton btnAbrir;
        private ToolStripButton btnGuardar;
        private ToolStripButton btnRenombrar;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripButton btnAgregar;
        private ToolStripButton btnModificar;
        private ToolStripButton btnEliminar;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripButton btnBuscar;
        private ToolStripLabel lblArchivo;
        private SplitContainer splitContainer1;
        private GroupBox groupBox1;
        private DataGridView dgvIndice;
        private DataGridViewTextBoxColumn ColClave;
        private DataGridViewTextBoxColumn ColPosicion;
        private SplitContainer splitContainer2;
        private GroupBox groupBox2;
        private DataGridView dgvDatos;
        private GroupBox groupBox3;
        private Label label1;
        private TextBox txtId;
        private TextBox txtApellido;
        private Label label3;
        private TextBox txtNombre;
        private Label label2;
        private CheckBox chkActivo;
        private TextBox txtCiudad;
        private Label label5;
        private TextBox txtEdad;
        private Label label4;
        private Button btnCancelar;
        private Button btnAceptar;
        private DataGridViewTextBoxColumn ColId;
        private DataGridViewTextBoxColumn ColNombre;
        private DataGridViewTextBoxColumn ColApellido;
        private DataGridViewTextBoxColumn ColEdad;
        private DataGridViewTextBoxColumn ColCiudad;
        private DataGridViewTextBoxColumn ColActivo;
    }
}
