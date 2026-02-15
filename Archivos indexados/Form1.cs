namespace Archivos_indexados
{
    public partial class Form1 : Form
    {
        private ArchivoSecuencialIndexado archivo = new ArchivoSecuencialIndexado();
        private bool modoEdicion = false;
        private int idEdicion = -1;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LimpiarFormulario();
            HabilitarEdicion(false);
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Archivo Indexado (*.dat)|*.dat";
                sfd.Title = "Crear Nuevo Archivo Secuencial Indexado";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string rutaBase = Path.Combine(
                            Path.GetDirectoryName(sfd.FileName) ?? "",
                            Path.GetFileNameWithoutExtension(sfd.FileName)
                        );

                        archivo.CrearNuevo(rutaBase);
                        lblArchivo.Text = $"Archivo: {Path.GetFileName(rutaBase)}";
                        ActualizarVistas();
                        MessageBox.Show("Archivo creado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al crear archivo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnAbrir_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Archivo de Datos (*.dat)|*.dat";
                ofd.Title = "Abrir Archivo Secuencial Indexado";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string rutaBase = Path.Combine(
                            Path.GetDirectoryName(ofd.FileName) ?? "",
                            Path.GetFileNameWithoutExtension(ofd.FileName)
                        );

                        archivo.Abrir(rutaBase);
                        lblArchivo.Text = $"Archivo: {Path.GetFileName(rutaBase)}";
                        ActualizarVistas();
                        MessageBox.Show("Archivo abierto exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al abrir archivo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                archivo.Guardar();
                ActualizarVistas();
                MessageBox.Show("Archivo guardado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar archivo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRenombrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(archivo.RutaArchivo))
            {
                MessageBox.Show("No hay ningún archivo abierto para renombrar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string nombreActual = Path.GetFileNameWithoutExtension(archivo.RutaArchivo);
            string directorio = Path.GetDirectoryName(archivo.RutaArchivo) ?? "";

            string nuevoNombre = Microsoft.VisualBasic.Interaction.InputBox(
                "Ingrese el nuevo nombre para el archivo (sin extensión):",
                "Renombrar Archivo",
                nombreActual
            );

            if (string.IsNullOrWhiteSpace(nuevoNombre) || nuevoNombre == nombreActual)
            {
                return;
            }

            try
            {
                string rutaActualDatos = archivo.RutaArchivo;
                string rutaActualIndice = Path.Combine(directorio, nombreActual + ".idx");
                
                string nuevaRutaDatos = Path.Combine(directorio, nuevoNombre + ".dat");
                string nuevaRutaIndice = Path.Combine(directorio, nuevoNombre + ".idx");

                if (File.Exists(nuevaRutaDatos) || File.Exists(nuevaRutaIndice))
                {
                    MessageBox.Show("Ya existe un archivo con ese nombre.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                archivo.Guardar();

                if (File.Exists(rutaActualDatos))
                {
                    File.Move(rutaActualDatos, nuevaRutaDatos);
                }

                if (File.Exists(rutaActualIndice))
                {
                    File.Move(rutaActualIndice, nuevaRutaIndice);
                }

                string nuevaRutaBase = Path.Combine(directorio, nuevoNombre);
                archivo.Abrir(nuevaRutaBase);
                lblArchivo.Text = $"Archivo: {nuevoNombre}";
                ActualizarVistas();

                MessageBox.Show("Archivo renombrado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al renombrar archivo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            modoEdicion = false;
            LimpiarFormulario();
            HabilitarEdicion(true);
            txtId.Focus();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgvDatos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un registro para modificar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            modoEdicion = true;
            idEdicion = Convert.ToInt32(dgvDatos.SelectedRows[0].Cells[0].Value);
            
            var registro = archivo.Buscar(idEdicion);
            if (registro != null)
            {
                txtId.Text = registro.Id.ToString();
                txtNombre.Text = registro.Nombre;
                txtApellido.Text = registro.Apellido;
                txtEdad.Text = registro.Edad.ToString();
                txtCiudad.Text = registro.Ciudad;
                chkActivo.Checked = registro.Activo;
                
                txtId.Enabled = false;
                HabilitarEdicion(true);
                txtNombre.Focus();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvDatos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un registro para eliminar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int id = Convert.ToInt32(dgvDatos.SelectedRows[0].Cells[0].Value);
            
            DialogResult result = MessageBox.Show(
                $"¿Está seguro de eliminar el registro con ID {id}?",
                "Confirmar Eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    archivo.Eliminar(id);
                    ActualizarVistas();
                    MessageBox.Show("Registro eliminado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar registro: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string busqueda = Microsoft.VisualBasic.Interaction.InputBox(
                "Ingrese el ID a buscar:",
                "Buscar Registro",
                ""
            );

            if (!string.IsNullOrWhiteSpace(busqueda) && int.TryParse(busqueda, out int id))
            {
                var registro = archivo.Buscar(id);
                if (registro != null)
                {
                    foreach (DataGridViewRow row in dgvDatos.Rows)
                    {
                        if (Convert.ToInt32(row.Cells[0].Value) == id)
                        {
                            row.Selected = true;
                            dgvDatos.FirstDisplayedScrollingRowIndex = row.Index;
                            break;
                        }
                    }
                    MessageBox.Show($"Registro encontrado:\n\nID: {registro.Id}\nNombre: {registro.Nombre}\nApellido: {registro.Apellido}\nEdad: {registro.Edad}\nCiudad: {registro.Ciudad}\nActivo: {(registro.Activo ? "Sí" : "No")}", 
                        "Registro Encontrado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"No se encontró ningún registro con ID {id}.", "No Encontrado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (!ValidarFormulario())
                return;

            try
            {
                var registro = new Registro
                {
                    Id = int.Parse(txtId.Text),
                    Nombre = txtNombre.Text.Trim(),
                    Apellido = txtApellido.Text.Trim(),
                    Edad = int.Parse(txtEdad.Text),
                    Ciudad = txtCiudad.Text.Trim(),
                    Activo = chkActivo.Checked
                };

                if (modoEdicion)
                {
                    archivo.Modificar(idEdicion, registro);
                    MessageBox.Show("Registro modificado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    archivo.Insertar(registro);
                    MessageBox.Show("Registro agregado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                ActualizarVistas();
                HabilitarEdicion(false);
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            HabilitarEdicion(false);
            LimpiarFormulario();
        }

        private void dgvDatos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDatos.SelectedRows.Count > 0 && !txtNombre.Enabled)
            {
                int id = Convert.ToInt32(dgvDatos.SelectedRows[0].Cells[0].Value);
                
                foreach (DataGridViewRow row in dgvIndice.Rows)
                {
                    if (Convert.ToInt32(row.Cells[0].Value) == id)
                    {
                        row.Selected = true;
                        dgvIndice.FirstDisplayedScrollingRowIndex = row.Index;
                        break;
                    }
                }
            }
        }

        private void ActualizarVistas()
        {
            dgvIndice.Rows.Clear();
            dgvDatos.Rows.Clear();

            foreach (var indice in archivo.Indices.OrderBy(i => i.Clave))
            {
                dgvIndice.Rows.Add(indice.Clave, indice.Posicion);
            }

            foreach (var registro in archivo.Registros.OrderBy(r => r.Id))
            {
                dgvDatos.Rows.Add(
                    registro.Id,
                    registro.Nombre,
                    registro.Apellido,
                    registro.Edad,
                    registro.Ciudad,
                    registro.Activo ? "Sí" : "No"
                );
            }
        }

        private bool ValidarFormulario()
        {
            if (string.IsNullOrWhiteSpace(txtId.Text) || !int.TryParse(txtId.Text, out _))
            {
                MessageBox.Show("Ingrese un ID válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtId.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Ingrese un nombre.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtApellido.Text))
            {
                MessageBox.Show("Ingrese un apellido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtApellido.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEdad.Text) || !int.TryParse(txtEdad.Text, out _))
            {
                MessageBox.Show("Ingrese una edad válida.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEdad.Focus();
                return false;
            }

            return true;
        }

        private void LimpiarFormulario()
        {
            txtId.Clear();
            txtNombre.Clear();
            txtApellido.Clear();
            txtEdad.Clear();
            txtCiudad.Clear();
            chkActivo.Checked = true;
            txtId.Enabled = true;
        }

        private void HabilitarEdicion(bool habilitar)
        {
            txtId.Enabled = habilitar;
            txtNombre.Enabled = habilitar;
            txtApellido.Enabled = habilitar;
            txtEdad.Enabled = habilitar;
            txtCiudad.Enabled = habilitar;
            chkActivo.Enabled = habilitar;
            btnAceptar.Enabled = habilitar;
            btnCancelar.Enabled = habilitar;
        }
    }
}
