// Importa la librería básica del sistema
using System;

// Namespace de la aplicación
namespace ConsoleAppAssignment
{
    // Clase creada para realizar operaciones matemáticas
    class MathOperations
    {
        // Método void que recibe dos enteros como parámetros
        public void PerformMath(int firstNumber, int secondNumber)
        {
            // Realiza una operación matemática al primer número
            int result = firstNumber * 2;

            // Muestra el resultado de la operación matemática
            Console.WriteLine("Result after multiplying first number by 2: " + result);

            // Muestra el segundo número en pantalla
            Console.WriteLine("Second number: " + secondNumber);
        }
    }

    // Clase principal del programa
    class Program
    {
        // Método Main donde inicia la aplicación
        static void Main(string[] args)
        {
            // Instancia de la clase MathOperations
            MathOperations mathObject = new MathOperations();

            // Llamada al método pasando dos números normalmente
            mathObject.PerformMath(10, 5);

            // Llamada al método usando parámetros por nombre
            mathObject.PerformMath(firstNumber: 20, secondNumber: 8);

            // Mantiene la consola abierta hasta que el usuario presione una tecla
            Console.ReadKey();
        }
    }
}