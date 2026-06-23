using System;
using System.Windows.Forms;

namespace SistemaGimnasio
{
    public partial class Form1 : Form
    {
        // Instancia global del atleta para que ambos botones puedan acceder a ella
        private Atleta atletaActual;

        public Form1()
        {
            InitializeComponent();
            // Selecciona la primera opción del menú desplegable por defecto
            cmbRutina.SelectedIndex = 0;
        }

        private void btnRegistrarAtleta_Click(object sender, EventArgs e)
        {
            try
            {
                // Validación básica y captura de datos de las cajas de texto
                string nombre = txtNombre.Text;
                double peso = Convert.ToDouble(txtPeso.Text);

                // Instanciación: Se llama al método CONSTRUCTOR de la clase Atleta
                atletaActual = new Atleta(nombre, peso);

                // Muestra el mensaje en la etiqueta amarilla de la interfaz
                lblResultado.Text = $"Atleta {atletaActual.Nombre} creado correctamente.";
            }
            catch (Exception)
            {
                MessageBox.Show("Asegúrate de ingresar un nombre y un peso válido en formato numérico.", "Error de captura", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegistrarSesion_Click(object sender, EventArgs e)
        {
            // Verificamos si ya se creó un objeto atleta antes de registrar la sesión
            if (atletaActual == null)
            {
                MessageBox.Show("Primero debes crear un atleta.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int minutos = Convert.ToInt32(txtMinutos.Text);
                string rutina = cmbRutina.SelectedItem.ToString();

                // Instanciación de la clase lógica
                LogicaEntrenamiento motor = new LogicaEntrenamiento();
                string reporte;

                // USO DE SOBRECARGA: 
                // Al pasarle 3 parámetros (int, string, double), el programa buscará
                // y utilizará automáticamente la versión extendida de RegistrarSesion().
                reporte = motor.RegistrarSesion(minutos, rutina, atletaActual.PesoKg);

                // Llamada al método con retorno de la clase Atleta
                double calorias = atletaActual.CalcularCaloriasQuemadas(minutos, "Alta");

                // Mostramos el resultado final (el reporte + las calorías) en la etiqueta inferior
                lblResultado.Text = $"{reporte}\nCalorías aproximadas quemadas: {calorias:F2} kcal.";
            }
            catch (Exception)
            {
                MessageBox.Show("Asegúrate de ingresar los minutos en formato numérico entero (ej. 45).", "Error de captura", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}