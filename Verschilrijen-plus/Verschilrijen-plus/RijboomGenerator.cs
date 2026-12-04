using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Verschilrijen
{
    public class RijboomGenerator(int MaxElementWaarde)
    {
        private readonly int _maxElementWaarde = MaxElementWaarde; // dit is de hoogste waarde die een element in een rij kan hebben

        public List<Rijboom> Rijbomen { get; } = new(); // de lijst van alle gegenereerde rijbomen

        /// <summary>
        /// Start het genereren van alle mogelijke rijen met elementen tussen 0 en MaxElementWaarde
        /// </summary>
        public void MaakStartRijen()
        {
            for(int i = 0; i <= _maxElementWaarde; i++)
            {
                for(int j = 0; j <= _maxElementWaarde; j++)
                {
                    for(int k = 0; k <= _maxElementWaarde; k++)
                    {
                        Rij r = new Rij(i, j, k);  // elke rij bevat 3 elementen
                        // TODO Maak hier een nieuwe rijboom met startrij r. Voeg deze toe aan de lijst.
                    }
                }
            }
        }

        /// <summary>
        /// Reken alle gekende rijbomen uit
        /// </summary>
        public void BerekenKindrijen()
        {
            foreach(var rb in Rijbomen)
            {

                // TODO bereken kinderen voor elke rijboom in de dictionary Rijbomen
            }

        }

    }
}
