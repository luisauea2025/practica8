using System;
using System.Collections.Generic;

namespace SistemaParqueUEA
{
    // Clase que representa al Visitante (Programación Orientada a Objetos)
    public class Visitante
    {
        public string Nombre { get; set; }
        public int NumeroAsiento { get; set; }

        public Visitante(string nombre, int asiento)
        {
            Nombre = nombre;
            NumeroAsiento = asiento;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Estructura seleccionada: COLA (FIFO) para asegurar el orden correcto
            Queue<Visitante> colaAtraccion = new Queue<Visitante>();
            const int totalAsientos = 30;

            Console.WriteLine("--- REGISTRO DE VISITANTES (ASIGNACIÓN) ---");

            // Simulación de la asignación de 30 asientos en orden de llegada
            for (int i = 1; i <= totalAsientos; i++)
            {
                Visitante nuevo = new Visitante($"Visitante {i}", i);
                colaAtraccion.Enqueue(nuevo);
                Console.WriteLine($"Registrado: {nuevo.Nombre} - Asiento asignado: {i}");
            }

            // Reportería: Visualización de los elementos de la estructura
            Console.WriteLine("\n--- REPORTE DE ABORDAJE FINAL ---");
            while (colaAtraccion.Count > 0)
            {
                Visitante atendido = colaAtraccion.Dequeue();
                Console.WriteLine($"Subiendo a la atracción: {atendido.Nombre} -> Asiento: {atendido.NumeroAsiento}");
            }

            Console.WriteLine("\nProceso exitoso. Todos los asientos han sido vendidos.");
        }
    }
}