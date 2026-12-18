using System.Text.RegularExpressions;

namespace registro_de_calificaciones
{
    public partial class Form1 : Form
    {
        // Contadores y acumuladores
        int estudiantes = 0;
        int aprobados = 0;
        int reprobados = 0;

        decimal sumaPromedios = 0;
        decimal promedioMayor = 0;

        decimal promedioActual = 0;

        public Form1()
        {
            InitializeComponent();
        }

        // VALIDAR LOS CAMPOS
        private bool ValidarCampos()
        {
            bool valido = true;

            errorProvider1.Clear();

            // Validar matrícula
            if (string.IsNullOrWhiteSpace(txtMatricula.Text))
            {
                errorProvider1.SetError(txtMatricula,
                    "La matrícula está vacía");
                valido = false;
            }

            // Validar nombre
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                !NombreValido().IsMatch(txtNombre.Text.Trim()))
            {
                errorProvider1.SetError(txtNombre,
                    "Ingrese un nombre válido");
                valido = false;
            }

            // Validar notas
            TextBox[] notas =
            {
                txtNota1, txtNota2, txtNota3
            };

            foreach (TextBox nota in notas)
            {
                decimal valor;

                if (!decimal.TryParse(nota.Text, out valor) ||
                    valor < 0 || valor > 100)
                {
                    errorProvider1.SetError(nota,
                        "Ingrese un número entre 0 y 100");

                    valido = false;
                }
            }

            return valido;
        }

        // BOTÓN REGISTRAR
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
            {
                MessageBox.Show(
                    "Hay campos inválidos.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            decimal nota1 = decimal.Parse(txtNota1.Text);
            decimal nota2 = decimal.Parse(txtNota2.Text);
            decimal nota3 = decimal.Parse(txtNota3.Text);

            // Calcular promedio
            promedioActual = (nota1 + nota2 + nota3) / 3;

            // Determinar estado
            string estado;

            if (promedioActual >= 70)
            {
                estado = "Aprobado";
                aprobados++;
            }
            else
            {
                estado = "Reprobado";
                reprobados++;

                MessageBox.Show(
                    "El estudiante tiene un promedio menor de 70.",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            // Actualizar contadores
            estudiantes++;

            sumaPromedios += promedioActual;

            if (estudiantes == 1 ||
                promedioActual > promedioMayor)
            {
                promedioMayor = promedioActual;
            }

            // Mostrar resultados
            lblPromedio.Text =
                "Promedio: " + promedioActual.ToString("F2");

            lblEstado.Text =
                "Estado: " + estado;

            // Actualizar resumen
            ActualizarContadores();

            // Desactivar registrar
            btnRegistrar.Enabled = false;
        }

        // ACTUALIZAR CONTADORES
        private void ActualizarContadores()
        {
            lblAprobados.Text =
                "Aprobados: " + aprobados;

            lblReprobados.Text =
                "Reprobados: " + reprobados;

            decimal promedioCurso = 0;

            if (estudiantes > 0)
            {
                promedioCurso = sumaPromedios / estudiantes;
            }

            lblPromedioCurso.Text =
                "Promedio del curso: " +
                promedioCurso.ToString("F2");

            lblMayor.Text =
                "Mayor: " + promedioMayor.ToString("F2");
        }

        // BOTÓN NUEVO
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            txtMatricula.Clear();
            txtNombre.Clear();
            txtNota1.Clear();
            txtNota2.Clear();
            txtNota3.Clear();

            lblPromedio.Text = "Promedio:";
            lblEstado.Text = "Estado:";

            errorProvider1.Clear();

            btnRegistrar.Enabled = true;

            txtMatricula.Focus();
        }

        // BOTÓN RESUMEN
        private void btnResumen_Click(object sender, EventArgs e)
        {
            if (estudiantes == 0)
            {
                MessageBox.Show(
                    "No hay estudiantes registrados.",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            decimal promedioCurso =
                sumaPromedios / estudiantes;

            MessageBox.Show(
                "RESUMEN DEL CURSO\n\n" +
                "Estudiantes: " + estudiantes + "\n" +
                "Aprobados: " + aprobados + "\n" +
                "Reprobados: " + reprobados + "\n" +
                "Promedio del curso: " +
                promedioCurso.ToString("F2") + "\n" +
                "Promedio mayor: " +
                promedioMayor.ToString("F2"),

                "Información",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // BOTÓN SALIR
        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro que desea salir?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        [GeneratedRegex(@"^[\p{L}\s]+$")]
        private static partial Regex NombreValido();

        private void lblEstado_Click(object sender, EventArgs e)
        {

        }

        private void lblPromedio_Click(object sender, EventArgs e)
        {

        }

        private void lblReprobados_Click(object sender, EventArgs e)
        {

        }

        private void lblPromedioCurso_Click(object sender, EventArgs e)
        {

        }

        private void lblMayor_Click(object sender, EventArgs e)
        {

        }

        private void lblAprobados_Click(object sender, EventArgs e)
        {
