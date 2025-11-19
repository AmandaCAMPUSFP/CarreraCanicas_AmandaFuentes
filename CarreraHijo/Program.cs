using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;

class Program
{
    static void Main(string[] args)
    {
        // Recibimos parámetros: número de canicas y número de pista
        int numCanicas = int.Parse(args[0]); // cantidad de hilos/canicas
        int pista = int.Parse(args[1]);      // número de pista/proceso

        // Lista para almacenar resultados de cada canica
        List<CanicaInfo> resultados = new List<CanicaInfo>();
        // Lista de hilos
        List<Thread> hilos = new List<Thread>();

        // Creamos los hilos (una canica = un hilo)
        for (int i = 0; i < numCanicas; i++)
        {
            int id = i + 1; // Identificador de la canica
            Thread hilo = new Thread(() =>
            {
                // Medimos tiempo de la canica
                Stopwatch sw = Stopwatch.StartNew();

                // Simulamos la carrera por "ticks"
                for (int tick = 0; tick < 100; tick++)
                {
                    // Cada tick representa trabajo ligero y Sleep
                    Thread.Sleep(10);
                }

                sw.Stop();

                // Bloqueo para evitar race conditions al agregar resultados
                lock (resultados)
                {
                    resultados.Add(new CanicaInfo
                    {
                        Id = id,
                        Tiempo = sw.ElapsedMilliseconds,
                        Pista = pista
                    });
                }
            });

            hilos.Add(hilo);  // agregamos hilo a la lista
            hilo.Start();     // arrancamos el hilo
        }

        // Esperamos a que todos los hilos terminen
        foreach (var hilo in hilos)
            hilo.Join();

        // Mostramos resultados ordenados por tiempo (de menor a mayor)
        foreach (var r in resultados.OrderBy(c => c.Tiempo))
            Console.WriteLine($"{r.Pista},{r.Id},{r.Tiempo}");
    }
}
