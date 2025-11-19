using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

class Program
{
    static void Main()
    {
        int numProcesos = 2;  // Número de pistas/procesos
        int numCanicas = 3;   // Número de canicas por pista

        // Lista para almacenar resultados globales
        List<CanicaInfo> resultadosGlobales = new List<CanicaInfo>();
        List<Process> procesos = new List<Process>();

        for (int i = 1; i <= numProcesos; i++)
        {
            Process p = new Process();
            p.StartInfo.FileName = @"C:\Users\afuen\source\repos\CarreraCanicas\CarreraHijo\bin\Debug\net8.0\CarreraHijo.exe"; // Nombre del ejecutable hijo
            p.StartInfo.Arguments = $"{numCanicas} {i}"; // argumentos: canicas y pista
            p.StartInfo.UseShellExecute = false;     // necesario para redirigir salida
            p.StartInfo.RedirectStandardOutput = true;

            p.Start();
            procesos.Add(p);
        }

        // Esperamos a que todos los procesos terminen
        foreach (var p in procesos)
        {
            string output = p.StandardOutput.ReadToEnd(); // leemos resultados
            p.WaitForExit();

            // Parseamos cada línea de salida
            string[] lineas = output.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var linea in lineas)
            {
                var partes = linea.Split(',');
                resultadosGlobales.Add(new CanicaInfo
                {
                    Pista = int.Parse(partes[0]),
                    Id = int.Parse(partes[1]),
                    Tiempo = long.Parse(partes[2])
                });
            }
        }

        // Generamos clasificación final global ordenada por tiempo
        Console.WriteLine("=== Clasificación Final Global ===");
        int posicion = 1;
        foreach (var r in resultadosGlobales.OrderBy(c => c.Tiempo))
        {
            Console.WriteLine($"Posición {posicion}: Pista {r.Pista}, Canica {r.Id}, Tiempo {r.Tiempo} ms");
            posicion++;
        }
    }
}
