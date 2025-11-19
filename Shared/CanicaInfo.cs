using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    // Clase que representa la información de cada canica en la carrera
    // Se usa tanto en el proceso hijo como en el padre
    public class CanicaInfo
    {
        public int Id { get; set; }       // Identificador de la canica
        public long Tiempo { get; set; }  // Tiempo que tardó la canica (ms)
        public int Pista { get; set; }    // Número de pista (proceso hijo)

    }
}
