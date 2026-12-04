# Rijbomen generator
## Overzicht
We willen alle mogelijke rijbomen onderzoeken en hebben hiervoor een generator van de startrijen nodig. De generator maakt alle mogelijke startrijen aan en van deze startrijen berekenen we alle kindrijen.
Daarna onderzoeken we de geproduceerde rijbomen. We beperken ons tot startrijen van 3 elementen, waarbij elk element een waarde heeft tussen 0 en een opgegeven maximum waarde.
Bijvoorbeeld: Alle mogelijke startrijen met elementen =< 0 (0 is de opgegeven maximum waarde):
```
	0 0 0
Aantal startrijen: 1
Aantal rijbomen: 1 waarvan 1 nul rijboom en 0 cyclische rijbomen.
```

Alle mogelijke startrijen met elementen =< 1 (1 is de opgegeven maximum waarde):
```
	0 0 0
	0 0 1
	0 1 0
	0 1 1
	1 0 0
	1 0 1
	1 1 0
	1 1 1
Aantal startrijen: 8.  
Van de 8 rijbomen die berekent worden uit deze startrijen, zijn er 2 nul rijbomen en 6 cyclische rijbomen.
```

Met een opgegeven maximum waarde 2 zullen we (2+1)^3 = 27 startrijen hebben en dus 27 rijbomen.
Er is reeds een codeskeleton aanwezig met een lege generator en een lege statistieken klasse. Bekijk ook program.cs om te zien hoe de generator en statistieken gebruikt kunnen worden.

## requirements
Voor de generator:  
req020 De generator kan alle startrijen genereren met 3 elementen waarvan elk element een waarde heeft tussen 0 en een opgegeven maximum waarde.  
req021 De generator berekent van elke startrij de bijbehorende rijboom (met alle kindrijen).  
req022 De generator bewaart de rijbomen.  

Voor de statistieken:  
req030 Men kan van een gegenereerde rijboomverzameling het aantal rijbomen bepalen.  
req031 Men kan van een gegenereerde rijboomverzameling het aantal nul rijbomen bepalen.  
req032 Men kan van een gegenereerde rijboomverzameling het aantal cyclische rijbomen bepalen.  
req033 Men kan van een gegenereerde rijboomverzameling de gemiddelde diepte van de rijbomen bepalen.  

## Opgave
Dit is te maken met 2 leden in je groep en 1 gh repo voor jullie groep. Elk lid maakt een eigen lokaal repo. 
Gebruik de TDD werkwijze: eerst de unit tests maken die falen, daarna de implementatie maken die de tests laat slagen.

Werk samen met behulp van branches en pull requests.
* Lid 1 maakt de unit tests voor req020, req021 en req 022.  
* Lid 2 maakt de unit tests voor req030, req031, req032  
* Lid 2 maakt de implementatie voor req020, req021 en req 022.
* Lid 1 maakt de implementatie voor req030, req031, req032.

Na elk onderdeel uit de opgavelijst maak je een pull request van je branch naar de main branch van de gezamenlijke repo. Het andere lid bekijkt de code, geeft feedback of accepteert de PR. Er zijn dus in totaal 4 branches, 4 pull requests.
Zorg ervoor dat de code compileert en slaagt voor alle tests na elke PR.
