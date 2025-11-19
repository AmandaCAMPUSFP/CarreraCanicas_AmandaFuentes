using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Clase para almacenar la información de cada canica
public class CanicaInfo
{
    public int Id { get; set; }       // Identificador de la canica
    public long Tiempo { get; set; }  // Tiempo de la canica en ms
    public int Pista { get; set; }    // Número de pista (proceso hijo)
}

