using Registro.Entidades;
using Registro.Logica;

namespace Registro.WindowsForms
{
    public partial class Form1 : Form
    {
        ParticipanteServicio servicio = new ParticipanteServicio();
        public Form1()
        {
            InitializeComponent();

            CargarCursos();

            CargarInscritos();
        }
        private void CargarCursos()
        {
            List<clssCurso> cursosList = servicio.ListAllCourses();

            cmbCurso.DataSource = cursosList;
            cmbCurso.DisplayMember = "Nombre";
            cmbCurso.ValueMember = "Id";
            cmbCurso.SelectedIndex = -1;
        }
        private void CargarInscritos()
        {
            List<clssInscripcion> inscripcionesList =
                servicio.ListAllInscritos();

            dgvInscritos.DataSource = inscripcionesList
                .Select(i => new
                {
                    ID = i.Participante.Id,
                    Nombre = i.Participante.Nombre,
                    Apellido = i.Participante.Apellido,
                    Edad = i.Participante.Edad,
                    Curso = i.Curso.Nombre
                })
                .ToList();

            dgvInscritos.ClearSelection();
        }
        private void LimpiarCampos()
        {
            txtId.Clear();
            txtNombre.Clear();
            txtApellido.Clear();

            numEdad.Value = 0;
            cmbCurso.SelectedIndex = -1;

            dgvInscritos.ClearSelection();

            txtNombre.Focus();
        }
        private void lblEmpresa_Click(object sender, EventArgs e)
        {

        }

        private void lblEslogan_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblApellido_Click(object sender, EventArgs e)
        {

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                string nombre = txtNombre.Text;
                string apellido = txtApellido.Text;
                int edad = (int)numEdad.Value;

                if (cmbCurso.SelectedIndex == -1)
                {
                    MessageBox.Show("Seleccione un curso.");
                    return;
                }

                int cursoId = Convert.ToInt32(cmbCurso.SelectedValue);

                servicio.AddNewEstudiante(
                    nombre, apellido, edad, cursoId);

                MessageBox.Show("Estudiante agregado exitosamente.");

                CargarInscritos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvInscritos_CellClick(object sender,
    DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvInscritos.Rows[e.RowIndex];

                txtId.Text = fila.Cells["ID"].Value?.ToString() ?? "";
                txtNombre.Text = fila.Cells["Nombre"].Value?.ToString() ?? "";
                txtApellido.Text = fila.Cells["Apellido"].Value?.ToString() ?? "";

                numEdad.Value = Convert.ToInt32(
                    fila.Cells["Edad"].Value ?? 0);

                cmbCurso.Text = fila.Cells["Curso"].Value?.ToString() ?? "";
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtId.Text == "")
                {
                    MessageBox.Show("Seleccione un estudiante.");
                    return;
                }

                if (cmbCurso.SelectedIndex == -1)
                {
                    MessageBox.Show("Seleccione un curso.");
                    return;
                }

                int id = Convert.ToInt32(txtId.Text);
                string nombre = txtNombre.Text;
                string apellido = txtApellido.Text;
                int edad = (int)numEdad.Value;
                int cursoId = Convert.ToInt32(cmbCurso.SelectedValue);

                servicio.EditCInsritos(
                    id, nombre, apellido, edad, cursoId);

                MessageBox.Show("Estudiante editado exitosamente.");

                CargarInscritos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtId.Text == "")
                {
                    MessageBox.Show("Seleccione un estudiante.");
                    return;
                }

                int id = Convert.ToInt32(txtId.Text);

                DialogResult respuesta = MessageBox.Show(
                    "¿Desea eliminar este estudiante?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (respuesta == DialogResult.Yes)
                {
                    servicio.DeleteInscritos(id);

                    MessageBox.Show("Estudiante eliminado exitosamente.");

                    CargarInscritos();
                    LimpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                string busqueda = txtBuscar.Text.Trim();

                if (string.IsNullOrWhiteSpace(busqueda))
                {
                    MessageBox.Show("Ingrese un ID o nombre.");
                    return;
                }

                List<clssInscripcion> inscripcionesList;

                // Buscar por ID
                if (int.TryParse(busqueda, out int id))
                {
                    inscripcionesList = servicio.BuscarInscripcion(id);
                }
                // Buscar por Nombre
                else
                {
                    inscripcionesList = servicio.BuscarInscripcion(busqueda);
                }

                dgvInscritos.DataSource = inscripcionesList
                    .Select(i => new
                    {
                        ID = i.Participante.Id,
                        Nombre = i.Participante.Nombre,
                        Apellido = i.Participante.Apellido,
                        Edad = i.Participante.Edad,
                        Curso = i.Curso.Nombre
                    })
                    .ToList();

                LimpiarCampos();

                if (inscripcionesList.Count == 0)
                {
                    MessageBox.Show("No se encontraron estudiantes.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            try
            {
                CargarInscritos();

                txtBuscar.Clear();

                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void picLogo_Click(object sender, EventArgs e)
        {

        }
    }
}
