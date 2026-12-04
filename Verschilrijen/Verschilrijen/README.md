# Verschilrijen
Een verschilrij is een rij van positieve natuurlijke getallen. Uit een verschilrij kan men een kindverschilrij berekenen, de oorspronkelijke rij noemen we de ouderverschilrij.
Een **kindverschilrij** berekent men door het verschil te nemen van 2 opeenvolgende getallen van de verschilrij volgens onderstaand voorbeeld.   
Bijvoorbeeld:
````
Verschilrij:      3    1    6
Kindverschilrij: 6-3  3-1  6-1   (berekening)
Kindverschilrij:  3    2    5   (resultaat)
````
Het tweede element van de kinderverschilrij bereken je door het verschil te nemen van het eerste (=3) en tweede element (=1) van de ouderverschilrij. Het eerste element van de kinderverschilrij bereken je door het verschil te nemen van het derde (=6) en eerste element (=3) van de ouderverschilrij. 
Merk op dat elke berekening **geen getallen kleiner dan 0** mag opleveren. Dus het is 6-3 (of |3-6|) en niet 3-6. De volgende rijen worden dan:
````
  3    2    5  
  2    1    3     (5-3  3-2  5-2)
  1    1    2
  1    0    1     (identiek)
  0    1    1
  1    1    0
  1    0    1     (identiek)
````
De opeenvolging van verschilrijen waarbij elke rij de kindrij van de vorige rij is, noemen we een **verschilrijboom (of rijboom)**. De **diepte van een rijboom** is het aantal gekende verschilrijen in de rijboom.  

Zoals je ziet zullen de getallen op de kindrij kleiner of gelijk zijn dan hun ouderrij. Het is het ook mogelijk dat sommige kinderen van een verschilrij identiek zijn. In dat geval spreekt men van een **cyclische rijboom** omdat 2 of meerdere rijen terugkomen. In het voorgaande voorbeeld is de rijboom cyclisch omdat '1 0 1' er 2 maal in voorkomt.  

Hieronder is een ander soort rijboom:
````
4 2 4 2
2 2 2 2
0 0 0 0
````
De laatste rij bevat enkel 0 getallen en noemt daarom een **nulrij**. Een rijboom met een nulrij is niet cyclisch per definitie. Als een kindrij enkel 0 getallen bevat kan bereken je geen kindrijen meer.

## Opgave
Voor de volgende requirements maak je de nodige unit tests. Bedenk dat niet voor alle methods unit tests nodig zijn. Denk aan SRP!  
Volg de SE loop werkwijze en maak per requirement in de juiste volgorde:
1. Toekennen verantwoordelijkheid aan een klasse/methode (die misschien nog niet bestaat)
2. documentatie + codeskelet
3. de nodige unit test(s)
4. de implementatie
5. Evalueer je code en refactor indien nodig

Maak eerst requirements 1, 2, 4 en 10.  
Commit hierna je werk en noem de commit "SIMPELE RIJ" en ga pas daarna verder.  
Maak dan requirement 5, 6, 11-15  
Commit opnieuw je werk. Meer commits mag natuurlijk ook.  
Maak enkel wat strikt genomen nodig is en niets extra.

Req01 Een verschilrij bevat altijd 3 positief gehele getallen.  
Req02 Men kan detecteren of een verschilrij een nulrij is.  
Req03 Een verschilrij moet altijd 3 of  4 getallen bevatten. Meer dan 4 getallen worden niet bewaard.  
Req04 De getallen van een verschilrij kunnen weergegeven worden in 1 string.  
Req05 Men kan een kindrij bereken van een verschilrij.  
Req06 Een verschilrij kan meer of minder dan 4 getallen bevatten.

Req10 Een rijboom bewaart de gekende verschilrijen die een kind- of ouderrij zijn van elkaar.  
Req11 Men kan de diepte van een rijboom opvragen.  
Req12 Elke rij in de boom kan weergegeven worden als een stringvoorstelling (toString())  
Req13 We kunnen een opgegeven aantal kindrijen berekenen van een rijboom  
Req14 De kindrijen van een rijboom berekenen stopt indien er een nulrij geproduceerd wordt.  
Req15 De kindrijen van een rijboom berekenen stopt indien de rijboom cyclisch zou worden. Een rijboom mag dus niet cyclisch zijn. 


