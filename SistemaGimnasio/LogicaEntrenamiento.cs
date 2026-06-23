using System;

namespace SistemaGimnasio
{
    public class LogicaEntrenamiento
    {
        // VERSIÓN 1: Método básico, solo recibe los minutos.
        public string RegistrarSesion(int minutos)
        {
            return $"Has completado un entrenamiento de acondicionamiento de {minutos} minutos. ¡Buen trabajo!";
        }

        // VERSIÓN 2 (SOBRECARGA): Recibe minutos y la disciplina específica.
        public string RegistrarSesion(int minutos, string tipoRutina)
        {
            // Ejemplo: tipoRutina puede ser "Levantamiento de pesas", "Boxeo", "Sparring", etc.
            return $"Has completado {minutos} minutos enfocados en tu rutina de {tipoRutina}. ¡Excelente progreso!";
        }

        // VERSIÓN 3 (SOBRECARGA EXTENDIDA): Incluye minutos, rutina y evalúa el peso para dar un estatus.
        public string RegistrarSesion(int minutos, string tipoRutina, double pesoActual)
        {
            // Lógica condicional usando los parámetros enviados
            string categoriaPeso = pesoActual < 76.2 ? "Peso Medio" : "Peso Semipesado / Pesado";

            return $"Sesión de {tipoRutina} de {minutos} min guardada. Categoría actual del atleta: {categoriaPeso}.";
        }
    }
}
