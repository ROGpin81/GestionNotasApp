namespace GestionNotasApp
{
    public class Matricula : ICalculoNota
    {
        public Alumno Alumno { get; set; } = new Alumno();
        public Asignatura Asignatura { get; set; } = new Asignatura();
        public List<double> NotasParciales { get; set; } = new List<double>(capacity: 3);

        // Implementación de la interfaz
        public double CalcularNotaFinal()
        {
            return NotasParciales.Sum();
        }

        // Sobrecarga: Se escriben las 3 notas parciales
        public double CalcularNotaFinal(double n1, double n2, double n3)
        {
            return n1 + n2 + n3;
        }

        // Validaciones
        public void ValidarNotas(double n1, double n2, double n3)
        {
            if (n1 < 0 || n2 < 0 || n3 < 0)
                throw new ArgumentException("Las notas no pueden ser negativas.");

            if (n1 > 30 || n2 > 30)
                throw new ArgumentException("Las notas de parciales 1 y 2 no pueden exceder 30.");

            if ((n1 + n2) > 30)
                throw new ArgumentException("La suma de n1 y n2 no puede ser mayor a 30.");

            if (n3 > 40)
                throw new ArgumentException("La nota del tercer parcial (n3) no puede ser mayor a 40.");

            if (n3 < 0 || n3 > 40)
                throw new ArgumentException("La nota del tercer parcial debe estar entre 0 y 40 inclusive.");
        }

        // Mensaje según rango de nota final
        public string ObtenerMensajeNota(double notaFinal)
        {
            if (notaFinal < 0) return "Nota inválida";
            if (notaFinal <= 59) return "Reprobado";
            if (notaFinal <= 79) return "Bueno";
            if (notaFinal <= 89) return "Muy Bueno";
            if (notaFinal <= 100) return "Sobresaliente";
            return "Nota fuera de rango";
        }
    }
}
