# Övning 4 – Smarta hemmet

## Mina reflektioner

Lägg `Reflektioner.md` i roten av ditt Git-repo och fyll i filen medan du arbetar. Skriv kort med egna ord. Använd gärna ett exempel från din kod.

- Ersätt _Mitt svar_ med din text. I tabellerna fyller du i de tomma rutorna.
- Vid ett experiment skriver du din gissning innan du testar. Behåll gissningen även om resultatet blev ett annat.
- Har du redan svarat i en kodkommentar? Hänvisa till fil och metod här så räcker det.
- Gör del 1–10, del 15 och de avslutande frågorna. Del 11–14 är frivilliga.

## Del 1 – Bygg problemet först

**Vad är skillnaden mellan `device is Washer` och `(Washer)device`?** Vad händer om du försöker casta ett kylskåp till en tvättmaskin via en variabel av typen `object`?

device is Washer testar om objektet faktiskt är en Washer medans (Washer) castar direkt till Washer utan att bry sig om det är ens möjligt.  Om vi castar utan att kolla först så får vi ett InvalidCastException.

**Varför fungerar `washer.StartWash()` när `device.StartWash()` inte gör det?** Hur många tvättmaskiner finns det i exemplet? Jämför med `device is Washer washer`.

För att vi har då sagt att washer faktiskt är en Washer medans device utan cast bara är ett object som inte har metoderna. Washer ärver från object inte åt andra hållet så den har inte åtkomst till metod. En tvättmaskin i exemplet.


**Innan du går vidare** – vilka två metoder tror du att du behöver ändra för att lägga till en kaffebryggare?

RunMorningRoutine och ReportAllEnergy, de har inte if-satser som stödjer nya klasser.

## Del 2 – Lägg till en ny apparat

| Vad ändrade jag? | Vad såg jag i morgonrutinen? | Vad såg jag i energirapporten? |
| --- | --- | --- |
| Lade bara till kaffebryggaren i listan | Samma som tidigare, ingen kaffebryggare|Samma som tidigare, ingen kaffebryggare |
| Uppdaterade även morgonrutinen |Kaffebryggaren las till. |Samma som tidigare, ingen kaffebryggare |
| Uppdaterade även rapporten |Kaffebryggaren las till. | Kaffebryggaren las till.|

**Räckte det att byta namn på metoderna?** Vad trodde du? Vad sa kompilatorn om den gemensamma loopen och varför?

object does not contain a definition for TurnOn/off and no accessible extension method. Det räcker inte då objectet fortfarande inte vet vad för typ ärvda klasser har.

- [X] Jag har återställt den fungerande loopen och gjort en commit i Git som jag kan gå tillbaka till i del 7.

## Del 3 – Refaktorera till polymorfism

**Vad hör hemma i `Appliance`?** Ge ett exempel på något som alla apparater har gemensamt och något som hör till en viss apparat.

Brand, alla apparater ska ha ett märke. Ett exempel på något som bara Kaffebryggaren ska ha är CupsPerBrew.

**Vad hände när du försökte ändra `IsOn` direkt i `Main`?** Hur kan du ändra apparatens tillstånd via dess metoder?

Set accessor is inaccessible. Den är protected, vilket betyder att bara metoder inom klassen får ändra eller i andra klasser som ärver av Appliance.

## Del 4 – Låt apparaterna ärva från Appliance

**Vad gör `base(brand, room)` i konstruktorn?** Vad gör `base.TurnOn()` i startmetoden?

base(brand,room) kallar konstruktorn ifrån appliance för att sätta brand och room. Den kallar metoden i Appliance och ändrar värdet på IsOn till true.

| Test med en ny tvättmaskin | Min gissning före testet | Vad skrevs ut? | Värdet på `IsOn` efter start |
| --- | --- | --- | --- |
| Med `base.TurnOn()` | Att bool IsOn skrivs ut som true.| washer starts a washing program. true  | true |
| Utan `base.TurnOn()` |Att bool IsOn skrivs ut som false. |washer starts a washing program. false | false |

**Hur förklarar du resultatet?** Vilken metod kunde du ta bort från en subklass och ändå anropa? Var fanns koden som kördes?

TurnOff existerar i basklassen Appliance, vi ärver den och kan därför anropa den. Resultatet förklaras genom att vi aldrig kallar på metoden som styr IsOn när vi tar bort base.TurnOn() så den kommer fortsätta vara false.

## Del 5 – Använd en polymorf lista

### Innan du läser förklaringen

**Vilken typ valde du för listan?** Vad hände när du försökte lägga till en sträng?

Jag valde att den gemensamma typen Appliance då alla ärver från den och kan anses vara av typ Appliance. Fick Error: Argument 1: cannot convert from 'string' to 'SmartHome.Classes.Appliance' då vår lista är typsäker nu mot Appliance.


**Varför går `device.TurnOn()` att kompilera nu?** Jämför med del 2.

För nu har vi en klass (Appliance) som känner till funktionen TurnOn() och därför även de klasser som ärver från den. Den kommer välja den mest specifika implementationen som existerar för klasserna.

**Vilken kod kördes när du följde anropet?**

| Objekt i loopen | Metoden jag hamnade i eller utskriften jag såg |
| --- | --- |
| Tvättmaskinen |TurnOn inom klassen Washer, TurnOff inom Appliance |
| Robotdammsugaren | TurnOn och Off inom RobotVacuum då jag overridar båda. |

**Vad avgjorde vilken metod som kördes?** Vilken kod kunde du ta bort ur morgonrutinen och rapporten?

Det som avgör vilken metod som körs är om det finns en mer specifik implementation än basklassens. Finns det en override så väljer koden att köra den. Jag kunde ta bort alla conditional statements.

### Experiment med basklassen

| Test | Min gissning | Vad hände och varför? |
| --- | --- | --- |
| A. Tvättmaskinens egen energimetod är bortkommenterad | den kommer visa 0.0 då det är värdet i Appliance. | Visar 0.0, den använder basmetoden i Appliance. |
| B. Jag försöker skapa en `Appliance` direkt | Det kommer fungera men bara bas metoder. | Korrekt gissning då det är av typ Appliance |
| Jag upprepar B när klassen är abstrakt och konstruktorn fortfarande är publik | Kan inte skapa en instans av abstract klass. | Korrekt gissning då man ej kan instantiera abstrakta typer. |
| Jag gör energimetoden abstrakt medan den saknas i `Washer` | Den kommer klaga på att den inte är implementerad då abstrakta metoder är ett krav. | 'Washer' does not implement inherited abstract member 'Appliance.GetDailyEnergyUsage()' Abstrakta metoder kräver en implementation. |

**Vilken skillnad gjorde konstruktorns åtkomst?** Jämför `public`, `protected` och `private` för en abstrakt basklass. Vad hände vid anropet från subklassen?

public och protected fungerar, dock så fungerar inte private då subklasserna kallar på Appliance konstruktorn och private kan endast kommas åt inom klassen. De kan inte använda sig av den då den är private.

**När passar `virtual` respektive `abstract`?** Använd `GetInfo()` och `GetDailyEnergyUsage()` som exempel. När skulle du upptäcka en bortglömd energimetod i de två varianterna?

Virtual passar när man har en grund implementation även om den inte är klass specifik för subklasser, Abstract tvingar en att skapa en konkret implementation. GetInfo() kan ge ut generisk info som t.ex. vilket märke och vart den är, då är virtual bra.

GetDailyEnergyUsage() ger ingen vettig information när den är generisk då alla apparater drar olika ström, den bör vara abstract.

Man märker den abstracta metoden direkt då den inte kompilerar utan, virtual kommer använda bas implementationen och då får man hålla koll på t.ex. siffrorna, svårare att upptäcka.

## Del 6 – Skapa en SmartHomeController

**Vad visade statusrapporterna före start, efter start och efter stopp?** Hur kontrollerade du att summan för de fem apparaterna stämde?

Det visade att alla apparater var avstängda samt deras positioner. Efter start så var alla satta till true. Efter stop så är alla satta till false igen. Jag kontrollräknade mot de förväntade värdena. Kan även ses genom debugging och se vilka metoder 
som den hoppar in i.

**Varför returnerar `GetTotalDailyEnergyUsage()` ett tal?** Ge ett exempel på hur du kan använda resultatet till något annat än en utskrift.

El kan vara dyrt, då kanske man vill sätta en begränsning på hushållets energiförbrukning och då stänga av enheter för att hålla sig under gränsen. 
Det kan även användas för att beräkna totalförbrukningen under en vecka/månad/år.


## Del 7 – Lägg till en ny apparat

**Innan jag börjar** – vilken apparat väljer jag och vilka delar av den befintliga koden tror jag behöver ändras?

GamingConsole. Jag kommer behöva lägga till enheten i main. Utöver det så kommer inget annan del av programmet påverkas då vi baserar den på Appliance och kan använda oss av generiska metoder om vi väljer det. 

**Efter testet** – jämför med din commit från del 2.

| Fråga | Kaffebryggaren i del 2 | Min nya apparat i del 7 |
| --- | --- | --- |
| Vilka befintliga metoder behövde jag ändra utöver att lägga till objektet i `Main`? | Run och print, behövde if-satser för att hantera kaffebryggaren. | Endast 1 rad i main för att lägga till apparaten. |
| Var i koden behövde jag känna till den konkreta apparattypen? | I program filens metoder. |Endast när den skapades i main och inom själva klassen. |

**Vilken lösning skulle du föredra om du fick tio nya apparattyper nästa vecka?** Motivera med ett exempel ur din kod.

Jag skulle föredra att använda arv eller interface så man kan göra det generiskt utan att behöva ändra program metoder för att anpassa nya klasser. Vi behöver till exempel inte skriva om existerande kod för att kunna lägga till något.
På detta sätt så behöver vi inte modifiera SmartHomeController när vi lägger till en enhet, den fungerar redan för alla enheter av typ Appliance och dess subklasser.

## Del 8 – Alla apparater kan inte göra allt

**Vad skulle det innebära för kylskåpet om `Schedule()` låg i `Appliance`?** Varför valde vi ett interface?

Den skulle kunna kallas på en instans av kylskåpet trots att det inte är logiskt. Vi kan overrida den med en tom implementation men det är inte ett bra val då den ej borde ha metoden överhuvudtaget. 

Vi använder ett interface för att dölja implementationsdetaljer och ändå kunna ha kvar fördelen med polymorphism. 
Men den stora anledningen är att man inte kan ärva från två klasser, men man kan implementera flera interfaces.


**Vad betyder `null` för `NextRun`?** Jämför att anropa `Schedule(...)` med att försöka tilldela `NextRun` ett värde direkt i `Main`. Vilken kontroll vill du att alla bokningar ska gå igenom?

För null så betyder det att det inte finns någon schemalagt start. Schedule metoden har varifieringslogik implementerad så det är den vi vill använda för att se till att användaren skickar in vettiga värden. 
Tilldelning direkt går ej på grund av private set vilket är att föredra i detta fall, då vi måste verifiera tiden.

## Del 9 – Hur schemalägger du rätt apparater?

**Vad förväntade du dig av `device.Schedule(time)`?** Varför gav det ett annat resultat än `device.TurnOn()`?

Jag förväntar mig att det inte kompilerar då Appliance ej känner till Schedule, det gör endast klasserna och ISchedulable. Det behövs t.ex. ISchedulable.

**Hur löste du uppgiften?** Förklara vad du kontrollerar, varför kontrollen behövs och hur du såg att bara avsedda apparater fick en tid.

Som nämnt ovan så krävs det att klasserna implementerar ISchedulable så jag kontrollerar på liknande sätt som vi gjorde i if-satserna i del 2 genom att göra *if(device is ISchedulable dev)*, på det sättet så är de garanterade
att ha en schedule metod implementerad. Detta krävs då Appliance ej känner till Schedulable så vi behöver interfacet, alternativet är att undersöka för varje klass individuellt. 

### Ett objekt, fyra referenser

Fyll i hela kolumnen **Min gissning** med ja eller nej innan du provar någon av raderna. Testa sedan en rad i taget.

| Rad | Kod | Min gissning | Kompilerar? | Varför? |
| --- | --- | --- | --- | --- |
| 1 | `washer.TurnOn();` | Ja| Ja | Den kallar en metod direkt på klassen. |
| 2 | `appliance.TurnOn();` | Ja |Ja | Appliance känner till metoden. |
| 3 | `schedulable.TurnOn();` | Nej | Nej | ISchedulable har ingen kännedom om TurnOn. |
| 4 | `obj.TurnOn();` | Nej | Nej | Samma anledning som ovan. |
| 5 | `washer.Schedule(time);` | Ja | Ja | Kallar en metod i klassen, inget konstigt. |
| 6 | `appliance.Schedule(time);` |Nej |Nej | Återigen, Appliance känner inte till metoden då den inte implementerar interfacet. |
| 7 | `schedulable.Schedule(time);` | Ja | Ja | Vårat interface känner till Schedule då washer implementerar interfacet, och den existerar i interfacet. |
| 8 | `Console.WriteLine(appliance.CapacityKg);` | Nej |Nej | Klasser högre upp i arvkedjan känner inte till detaljer av de som ärver av basklassen. |
| 9 | `Console.WriteLine(obj.GetType().Name);` | Ja | Ja | CLR sparar information om typen för varje object. |

**Hur många tvättmaskiner skapade du?** Vad visade de två sista kontrollerna av `washer.IsOn` och `washer.NextRun == time`? Hur förklarar du det?

Jag skapade en washer men vi har flera referenser till den instansen. Vi kallar på instansen genom flera olika klasser och interface men det är fortfarande samma objekt, vi tolkar det bara på olika sätt beroende på vad för information
vi är intresserade av. Så om vi ändrar på samma objekt så är det självklart att IsOn och NextRun kommer att uppdateras oavsett genom vilken referens vi kallar på instansen genom.

Washer scheduled for: 2026-12-28 19:46:40

True

## Del 10 – Labb med virtual och override

Sätt tillbaka `virtual` efter test A. Sätt tillbaka `override` när du har provat båda anropen i test B.

| Test | Min gissning | Fel, varning eller utskrift | Min förklaring |
| --- | --- | --- | --- |
| A. Ta bort `virtual` från basklassens `TurnOn()` | Kompilerar ej då vi har kvar override. |'Washer.TurnOn()': cannot override inherited member 'Appliance.TurnOn()' because it is not marked virtual, abstract, or override | Vi har kvar override i våra klasser som ärver av basklassen och därför kompilerar det ej. |
| B. Ta bort `override` i `Washer` och anropa via `Appliance` | Den kommer troligtvis använda basklassens TurnOn. |Skriver bara ut True. | Eftersom vi kallar på base-metoden och den inte är skrivs över med override i subklassen so kommer den använda bas-implementationen då den endast kopplar TurnOn i washer med washer object inte Appliance.|
| B. Behåll ändringen i `Washer` men anropa via `Washer` | Fungerar och använder Washer TurnOn |LG washer starts a washing program. True | Nu kallar vi metoden i Washer direkt med Washer klassen och kommer därför inte använda bas-klassens TurnOn. |

**Vad avgör vilka anrop kompilatorn tillåter?** Vad avgör vilken implementation som körs när en virtuell metod har skrivits över?

_Mitt svar_

## Del 11 – Labb med new (frivillig)

| Test | Min gissning | Vilken metod körde `lamp1`? | Vilken metod körde `lamp2`? |
| --- | --- | --- | --- |
| `new` i metoddeklarationen | | | |
| `override` i metoddeklarationen | | | |

**Vad är skillnaden mellan att dölja och att skriva över en metod?**

_Mitt svar_

## Del 12 – Labb med sealed (frivillig)

**Vad hindrade `sealed override` dig från att göra i `PizzaOven`?** Vad fungerade fortfarande? Ge ett exempel på när du skulle vilja låsa en implementation.

_Mitt svar_

## Del 13 – Filtrera med ett interface (frivillig)

**Vad har objekten i den filtrerade listan gemensamt?** Varför kan du läsa `NextRun` utan att göra en ny typkontroll?

_Mitt svar_

## Del 14 – Sök efter en apparat (frivillig)

**Vilka kontroller behövdes?** Vad hände när du sökte efter LG, Electrolux och ett märke som saknades?

_Mitt svar_

## Del 15 – Slututmaning

**Innan jag börjar** – vad tror jag att jag kan återanvända och vad behöver jag skriva själv?

_Mitt svar_

**Efter testet** – fyll i vad ditt program faktiskt visade.

| Kontroll | Mitt resultat |
| --- | --- |
| Luftkonditioneringens måltemperatur i rapporten före och efter ändringen | |
| Start och stopp för hela hemmet | |
| Total förbrukning i kWh per dygn | |
| Vilka apparater fick en tid och vilka hoppades över? | |

**1. Vilka beslut behövde du fatta själv?** Ge ett exempel.

_Mitt svar_

**2. Hur kunde luftkonditioneringen fungera ihop med den befintliga koden?**

_Mitt svar_

**3. Vilka objektorienterade principer använde du?** Visa var de syns i din kod.

_Mitt svar_

## Avslutande frågor

Du kan hänvisa till ett tidigare svar om du redan har förklarat samma sak.

**1. Vad är skillnaden mellan arv och polymorfism i din lösning?**

_Mitt svar_

**2. Hur kan du använda polymorfism utan att skapa en egen gemensam basklass?**

_Mitt svar_

**3. Varför passar en abstrakt klass för `Appliance` och ett interface för `ISchedulable`?**

_Mitt svar_

**4. Hur kan en controller hantera en apparattyp som ännu inte fanns när du skrev den?**

_Mitt svar_

**5. Vilken kod skulle du behöva ändra för att lägga till tio nya apparattyper i morgon?**

_Mitt svar_

## Inför inlämningen

- [ ] Jag har återställt experimenten och kontrollerat att programmet bygger och körs.
- [ ] Jag har testat den färdiga lösningen med alla sju apparaterna.
- [ ] Jag har besvarat de obligatoriska delarna och de avslutande frågorna.
- [ ] Jag har pushat projektfilen, källkoden och `Reflektioner.md` till mitt Git-repo och kontrollerat att filerna finns där.

