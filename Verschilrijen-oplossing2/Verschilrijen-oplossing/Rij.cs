namespace Verschilrijen
{
    /// <summary>
    /// Stelt een verschilrij voor voor req 1->6 en heeft dus een onbekend aantal elementen.
    /// Zie ook het andere Oplossing project.
    /// </summary>
    public class Rij//(params int[] getallen)
    {
        private readonly int[] elements;//= getallen; //Req06

        /*public Rij(int[] getallen) //Req06
        {
            elements = getallen;
        }*/
        public Rij(params int[] getallen) //Req06
        {
            elements = getallen;
        }

        /// <summary>
        /// Test of alle elementen 0 zijn
        /// </summary>
        /// <returns>true als alle elementen 0 zijn</returns>
        public bool IsNul()
        {
            
            //return element0 == 0; //implementatie na test GivenNulRij_nulRij_ReturnsTrue
            //return element0 == 0 && element1 == 0 && element2 == 0;  //implementatie na test GivenRij001_nulRij_ReturnsFalse
            //return element0 == 0 && element1 == 0 && element2 == 0 && element3 == 0;  //implementatie na test GivenNulRij4_isNul_ReturnsTrue
            return elements.All(e => e == 0); //Req06
        }

        /// <summary>
        /// Stelt de getallen voor als een string
        /// </summary>
        /// <returns>de getallen op volgorde omgeven door {} gescheiden door een komma</returns>
        public override string ToString()
        {
            /*string str = "{" +
                    element0 + ","
                    + element1 + ","
                    + element2;
            if (aantalElementen > 3) str += "," + element3;
            return str + '}';*/
            return "{"+string.Join(",", elements)+"}"; //Req06
        }

        /// <summary>
        /// Test dat 2 Rijen identiek zijn => elk overeenkomstig element is identiek.
        /// Nota: het is zelden een goed idee om code te maken om testen gemakkelijker te maken. In dit geval kan je toString gebruiken om gelijkheid te testen. 
        /// Voor requirements 14 en 15 te implementeren willen we wellicht toch een Equals hulpmethode maken. Software engineering is een kunst, geen exacte wetenschap...
        /// </summary>
        public override bool Equals(object? o)
        {
            if (this == o) return true;
            if (o == null || GetType() != o.GetType()) return false;
            Rij rij = (Rij)o;
            if (elements.Length != rij.elements.Length) return false;
            for (int i = 0; i < elements.Length; i++)  
            {
                if (elements[i] != rij.elements[i]) return false;
            }
            return true;
        }


        /// <summary>
        /// Berekent het kind van de verschilrij.
        /// </summary>
        /// <returns>Rij de kindrij</returns>
        public Rij BerekenKindRij()
        {
            int[] kind = new int[elements.Length];
            for (int i = 0; i < elements.Length; i++)
            {
                kind[i] = Math.Abs(elements[i] - elements[(i+ elements.Length - 1)%elements.Length]);
            }
            return new Rij(kind);
            //if (aantalElementen == 3) return new Rij(Math.Abs(element0 - element2), Math.Abs(element1 - element0), Math.Abs(element2 - element1));
            //else return new Rij(Math.Abs(element0 - element3), Math.Abs(element1 - element0), Math.Abs(element2 - element1), Math.Abs(element3 - element2));
        }
    }
}
