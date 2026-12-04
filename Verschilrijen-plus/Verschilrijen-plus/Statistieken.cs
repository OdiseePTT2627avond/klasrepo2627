using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Verschilrijen
{
    public class Statistieken(RijboomGenerator generator)
    {
        private List<Rijboom> Rijbomen { get; set; } = generator.Rijbomen;

        public int AantalRijbomen() { return 0; }  // TODO return het aantal rijbomen in de dictionary
        public int AantalCyclischeRijbomen() { return 0; } // TODO return het aantal cyclische rijbomen in de dictionary
        public int AantalNulRijbomen() { return 0; } // TODO return het aantal nul rijbomen in de dictionary


        public int GemiddeldeDiepte => 0; // TODO return de gemiddelde diepte van alle rijbomen in de dictionary


    }


}


