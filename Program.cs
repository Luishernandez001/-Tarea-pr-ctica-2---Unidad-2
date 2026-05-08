using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;

namespace TareaGenericosDelegadosExcepciones
{
    // Delegado genérico para operaciones matemáticas
    public delegate T OperacionMatematica<T>(T a, T b) where T : INumber<T>;

    // Clase genérica que maneja una lista de números
    public class CalculadoraGenerica<T> where T : INumber<T>, IParsable<T>
    {
        private List<T> numeros = new List<T>();

        // Agregar número a la lista
        public void AgregarNumero(T numero)
        {
            numeros.Add(numero);
        }

        // Mostrar números
        public void MostrarNumeros()
        {
            if (numeros.Count == 0)
            {
                Console.WriteLine("La lista está vacía.");
                return;
            }

            Console.WriteLine("Números en la lista:");
            for (int i = 0; i < numeros.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {numeros[i]}");
            }
        }

        // Método para ejecutar una operación secuencial en la lista
        public T EjecutarOperacion(OperacionMatematica<T> operacion)
        {
            if (numeros.Count < 2)
            {
                throw new InvalidOperationException("Debe haber al menos dos números en la lista para realizar esta operación.");
            }

            T resultado = numeros[0];

            for (int i = 1; i < numeros.Count; i++)
            {
                resultado = operacion(resultado, numeros[i]);
            }

            return resultado;
        }

        // Operaciones matemáticas
        public T Sumar(T a, T b) => a + b;

        public T Restar(T a, T b) => a - b;

        public T Multiplicar(T a, T b) => a * b;

        public T Dividir(T a, T b)
        {
            if (b == T.Zero)
            {
                throw new DivideByZeroException("No se puede dividir entre cero.");
            }

            return a / b;
        }

        // Método para convertir texto a T
        public T ConvertirEntrada(string entrada)
        {
            if (string.IsNullOrWhiteSpace(entrada))
            {
                throw new FormatException("La entrada está vacía.");
            }

            if (T.TryParse(entrada, CultureInfo.InvariantCulture, out T? valor))
            {
                return valor;
            }

            throw new FormatException("El valor ingresado no tiene un formato numérico válido.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==============================================");
            Console.WriteLine("   APLICACIÓN DE GENÉRICOS, DELEGADOS Y");
            Console.WriteLine("         CONTROL DE EXCEPCIONES");
            Console.WriteLine("==============================================");
            Console.WriteLine();

            bool salir = false;

            while (!salir)
            {
                Console.WriteLine("Seleccione el tipo de dato que desea usar:");
                Console.WriteLine("1. int");
                Console.WriteLine("2. double");
                Console.WriteLine("3. decimal");
                Console.WriteLine("4. Salir");
                Console.Write("Opción: ");

                string? opcionTipo = Console.ReadLine();

                switch (opcionTipo)
                {
                    case "1":
                        EjecutarAplicacion<int>();
                        break;
                    case "2":
                        EjecutarAplicacion<double>();
                        break;
                    case "3":
                        EjecutarAplicacion<decimal>();
                        break;
                    case "4":
                        salir = true;
                        Console.WriteLine("Saliendo del programa...");
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Intente de nuevo.");
                        break;
                }

                Console.WriteLine();
            }
        }

        static void EjecutarAplicacion<T>() where T : INumber<T>, IParsable<T>
        {
            CalculadoraGenerica<T> calculadora = new CalculadoraGenerica<T>();
            bool volver = false;

            while (!volver)
            {
                Console.WriteLine();
                Console.WriteLine("------------- MENÚ PRINCIPAL -------------");
                Console.WriteLine("1. Agregar número");
                Console.WriteLine("2. Mostrar números");
                Console.WriteLine("3. Sumar");
                Console.WriteLine("4. Restar");
                Console.WriteLine("5. Multiplicar");
                Console.WriteLine("6. Dividir");
                Console.WriteLine("7. Volver al menú de tipos");
                Console.Write("Seleccione una opción: ");

                string? opcion = Console.ReadLine();

                try
                {
                    switch (opcion)
                    {
                        case "1":
                            Console.Write("Ingrese un número: ");
                            string? entrada = Console.ReadLine();

                            T numero = calculadora.ConvertirEntrada(entrada!);
                            calculadora.AgregarNumero(numero);

                            Console.WriteLine("Número agregado correctamente.");
                            break;

                        case "2":
                            calculadora.MostrarNumeros();
                            break;

                        case "3":
                            T suma = calculadora.EjecutarOperacion(calculadora.Sumar);
                            Console.WriteLine($"Resultado de la suma: {suma}");
                            break;

                        case "4":
                            T resta = calculadora.EjecutarOperacion(calculadora.Restar);
                            Console.WriteLine($"Resultado de la resta: {resta}");
                            break;

                        case "5":
                            T multiplicacion = calculadora.EjecutarOperacion(calculadora.Multiplicar);
                            Console.WriteLine($"Resultado de la multiplicación: {multiplicacion}");
                            break;

                        case "6":
                            T division = calculadora.EjecutarOperacion(calculadora.Dividir);
                            Console.WriteLine($"Resultado de la división: {division}");
                            break;

                        case "7":
                            volver = true;
                            break;

                        default:
                            Console.WriteLine("Opción no válida.");
                            break;
                    }
                }
                catch (FormatException ex)
                {
                    Console.WriteLine($"Error de formato: {ex.Message}");
                }
                catch (DivideByZeroException ex)
                {
                    Console.WriteLine($"Error matemático: {ex.Message}");
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine($"Error de operación: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ocurrió un error inesperado: {ex.Message}");
                }
            }
        }
    }
}
