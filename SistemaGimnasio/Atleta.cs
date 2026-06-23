using System;
using System.Windows.Forms;

namespace SistemaGimnasio
{
    public class Atleta
    {
        // Variables de ámbito de clase
        public string Nombre;
        public double PesoKg;

        // 1. MÉTODO CONSTRUCTOR: Inicializa el objeto con los datos requeridos desde el inicio
        public Atleta(string nombre, double pesoKg)
        {
            this.Nombre = nombre;
            this.PesoKg = pesoKg;
            MessageBox.Show($"Atleta {this.Nombre} registrado en el sistema con {this.PesoKg} kg.", "Registro Exitoso");
        }

        // 2. MÉTODO CON RETORNO Y PARÁMETROS: Calcula las calorías quemadas
        public double CalcularCaloriasQuemadas(int minutosEntrenamiento, string intensidad)
        {
            // Asignamos un multiplicador dependiendo de la intensidad del entrenamiento
            double factorIntensidad = (intensidad == "Alta") ? 12.5 : 7.0;

            // Retorna el resultado del cálculo matemático (double)
            return minutosEntrenamiento * factorIntensidad * (PesoKg / 70.0);
        }

        // 3. MÉTODO DESTRUCTOR: Ilustra el ciclo de vida del objeto y la recolección de basura
        ~Atleta()
        {
            // Se ejecuta en la consola interna cuando el sistema libera el objeto de la memoria
            Console.WriteLine($"La sesión del atleta '{Nombre}' ha finalizado. Recursos liberados.");
        }
    }
}