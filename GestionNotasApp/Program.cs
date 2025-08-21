using GestionNotasApp;
using System;

internal class Program
{
    private static void Main()
    {
        // Datos iniciales
        var alumno = new Alumno
        {
            Nombre = "Roger Pineda",
            NumeroCuenta = "20231234",
            Email = "roger.pineda@unitec.edu"
        };

        var asignatura = new Asignatura
        {
            NombreAsignatura = "Programación II",
            NombreDocente = "Ing. Roger Gurdian",
            Horario = "Lu-Mi-Vi 6:00pm - 7:30pm"
        };

        var matricula = new Matricula
        {
            Alumno = alumno,
            Asignatura = asignatura
        };

        try
        {
            // Entrada de notas
            Console.WriteLine("=== Registro de Notas: Programación II ===\n");
            Console.Write("Ingrese nota del Parcial 1 (0-30): ");
            double n1 = double.Parse(Console.ReadLine() ?? string.Empty);

            Console.Write("Ingrese nota del Parcial 2 (0-30): ");
            double n2 = double.Parse(Console.ReadLine() ?? string.Empty);

            Console.Write("Ingrese nota del Parcial 3 (0-40): ");
            double n3 = double.Parse(Console.ReadLine() ?? string.Empty);

            // Validación con throw
            matricula.ValidarNotas(n1, n2, n3);

            // Guardar en la lista de la matrícula
            matricula.NotasParciales.Clear();
            matricula.NotasParciales.AddRange(new[] { n1, n2, n3 });

            // Calculos de notas finales de dos maneras
            double notaFinalInterfaz = matricula.CalcularNotaFinal();             // Metodo Interfaz
            double notaFinalSobrecarga = matricula.CalcularNotaFinal(n1, n2, n3); // Metodo Sobrecargado

            string mensaje1 = matricula.ObtenerMensajeNota(notaFinalInterfaz);
            string mensaje2 = matricula.ObtenerMensajeNota(notaFinalSobrecarga);

            // 6) Salida
            Console.WriteLine("\n=== Resumen de Matrícula ===");
            Console.WriteLine($"Alumno: {alumno.Nombre} | Cuenta: {alumno.NumeroCuenta} | Email: {alumno.Email}");
            Console.WriteLine($"Asignatura: {asignatura.NombreAsignatura} | Docente: {asignatura.NombreDocente} | Horario: {asignatura.Horario}");
            Console.WriteLine($"\nNotas ingresadas: P1={n1}, P2={n2}, P3={n3}");

            Console.WriteLine("\n--- Cálculo (Método de la interfaz) ---");
            Console.WriteLine($"Nota final: {notaFinalInterfaz}");
            Console.WriteLine($"Desempeño: {mensaje1}");

            Console.WriteLine("\n--- Cálculo (Método sobrecargado) ---");
            Console.WriteLine($"Nota final: {notaFinalSobrecarga}");
            Console.WriteLine($"Desempeño: {mensaje2}");
        }
        catch (FormatException)
        {
            Console.WriteLine("\nError: Formato inválido. Debe ingresar números (use punto decimal si es necesario).");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"\nError de validación: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nOcurrió un error inesperado: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("\nFin del programa. Presione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}

