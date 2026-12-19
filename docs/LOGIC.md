# Hur RandoQuest bygger och kontrollerar en omgång

## Samma modell i spelet och i lösaren

Atlas skapar en riktad graf. En nod representerar en utomhuskarta i ett visst lager eller ett rum inomhus. Varje dörr anger mål, koordinater, typ och ett krav. Ett fynd har en egen identitet, ett rum, en position, ett lokalt krav och ett fält för det föremål som placeras där.

| Exempel | Betydelse |
| --- | --- |
| `s5`, `e5` | Lyktäng på dagen respektive i ekot |
| `c5.1` | Andra rummet i Humlebo |
| `d0.C` | Klockrotens första sigillrum |
| `d0.C/Sigill` | Belöningen efter att rummet klarats |
| `@d0.C` | Ett permanent framsteg i spelstatus |
| `d10.I` | Slutbossens rum |

Utomhuskartorna ligger i ett rutnät med fyra kolumner och tre rader. Vägar har separata krav per lager. Klockan förbinder de två versionerna av en region. Snabbresor går enbart till redan aktiverade fyrar. Vanliga gångvägar räcker för att nå kartans markörer. Verktyg kan öppna genvägar på kartan. Förflyttning mellan två rum går alltid genom en kontrollerad dörr.

## Krav

Varje term anger ett namn och ett minsta antal. En ensam term kräver en förekomst. Alla grupper med plustecken måste uppfyllas. Inom en grupp räcker ett alternativ avskilt med snedstreck. Det finns inga nästlade parenteser.

| Uttryck | Tolkning |
| --- | --- |
| `-` | Fri passage |
| `fist` | Stenhandskarna har hittats |
| `hook/tide` | Kedjan eller stövlarna |
| `fire+wind/hook` | Glödstaven och antingen vindmanteln eller kedjan |
| `key2:2` | Båda lokala nycklarna till Vågsvalget |
| `@d2.I` | Djupton är besegrad |
| `boss:8` | Minst åtta ordinarie väktare besegrade |
| `shard:14` | Minst fjorton gryningsskärvor |

Nycklar, verktyg och rumstillstånd är permanenta. Förmågorna låses upp när verktyget tillkommer. Strider kräver inga ändliga resurser. Basvapnen räcker mot alla väktare. Verktyg ger fördelar och kan korta sköldfaserna. Ett köp kostar fem koppar. Koppar kan samlas på nytt i startområdet när fiender återkommer. Lösaren antar att spelaren kan tjäna in kostnaden. Den planerar varken myntsaldo, skada eller antal försök.

## Byggordning

1. Läs innehållsfilerna och bygg kartgrafen. Spelet beräknar ett startvärde med FNV-1a på seedets UTF-8-byteföljd och använder sedan SplitMix64 och Fisher–Yates-blandning. Separata strömmar används för tempel, grottor, startutrustning, nycklar och belöningar.
2. Vid blandade ingångar kopplas tio tempel om med en permutation. Grottorna får egna permutationer inom dag respektive eko. En dörr ut återvänder till den faktiska ingången. Sista fyren ligger kvar på sin ordinarie plats.
3. Placera två nycklar per tempel. Den första finns i A, B eller C. Den andra finns bland A–E på en annan plats. Utan nyckelblandning används B och E. Med fasta bossbelöningar reserveras tio av de 24 skärvorna till de första tio bossarna.
4. Ta bort eventuellt startverktyg från verktygslistan. Blanda återstående verktyg och tre himlanycklar. Inför varje placering beräknas vilka platser som redan är nåbara med startutrustning och tidigare placerade fynd. Lägg föremålet på en ledig sådan plats. Nya områden och tillgängliga bossbelöningar ges högre sannolikhet.
5. Fördela kvarvarande skärvor utanför finaltemplet. Fördela sedan uppgraderingar, läkande föremål och koppar. Ett avstängt föremålsval använder en fast ström. De andra inställningarna kan fortfarande påverka tillgängliga platser. Stäng av samtliga blandningar för samma fasta placeringar oavsett seed.
6. Verifiera den färdiga grafen från start med tom fyndhistorik. Spelet godtar en omgång när slutbossen, samtliga 193 kartor och alla 280 fynd går att nå. Om ett innehållsfel gör detta omöjligt rapporterar generatorn det berörda seedet och de återstående rummen.

Samma normaliserade seed, inställningar, spelversion och innehåll ger samma värld. Terrängen och själva pusselritningarna är stabila mellan omgångar. Ändringar i grafen eller föremålslistan kan ändra placeringarna. Behåll versionen som skapade sparfilen om du redigerar innehållet.

## Hur en sfär beräknas

En breddenförstsökning från Lyktäng följer samtliga dörrar vars krav uppfylls av det aktuella inventariet. För varje nåbart rum samlas ännu olösta rumshändelser och tillgängliga, oprövade fynd i två listor. Hela sfären bedöms med samma inventarium. Först därefter läggs händelser och belöningar till. En nyckel i en sfär får alltså öppna sin dörr tidigast i nästa sfär.

Sökningen stannar när inget nytt tillkommer. Varje lyckad iteration förbrukar minst ett tidigare obehandlat fynd eller en rumshändelse. Spoilerloggen visar en möjlig ordning. Spelaren kan plocka upp saker i annan ordning eller hoppa över valfria fynd. Tipsfunktionen kör samma analys med spelarens faktiska inventarium, avklarade rum och redan tagna belöningar.

## Tempel och final

Ritningarna anger vilka rum som gränsar till varandra. Vågräta och lodräta grannar får dörrar. Varje tempel har egen ritning, fiendegrupp, färg, minne, boss och uppsättning mekaniker.

| Rum | Funktion |
| --- | --- |
| A | Entré och återväg |
| B, E | Strider med lokala belöningar |
| C | Första sigillet |
| D | Förbindelser bakom första nyckeln |
| F | Andra sigillet med temats utrustningskrav |
| G | Två nycklar, C och F samt huvudkravet. Här finns tredje sigillet |
| H | Strid bakom tredje sigillet |
| I | Boss efter H |
| J, K | Sidokammare med särskilda verktygskrav och extra pussel |

Finalporten kräver tio besegrade väktare, tre Celestial Keys, valt antal skärvor samt glödstav, lins, prisma och lykta. Finalen har ytterligare två lokala nycklar och en egen väktare. Slutscenen låser tiden. Fortsätt från samma sparplats för att leta efter kvarvarande fynd.

## Vad testerna visar

* **Seeds** bygger två separata omgångar per testseed och jämför hela spoilerloggarna. Inställningarna varierar mellan testerna. Hälften av de första tusen får blandade ingångar. Samtliga tre svårigheter och alla 25 möjliga skärvkrav ingår.
* **Paths** använder fyllnadssökning på kollisionsrutnätet och kontrollerar att dörrar, fynd, pusselmål och startpositioner inomhus är åtkomliga. Kartan har en garanterad gångväg även utan terrängverktyg.
* **Integration** testar bland annat dubbla belöningar, alternativa krav, strid, förflyttning, terrängförändringar, checkpoints, en skadad sparfil, båda ljudkanalerna och ett konstruerat cirkelberoende där klockan enbart kan hittas i ekot.
* **Pilot** använder rörelse, sikte, hugg, föremål och interaktioner via samma inmatningsmodell som en spelare. Den läser kartor och pusseldata för att planera. Den tilldelar inga föremål, ändrar ingen hälsa och sätter inga framstegsflaggor. Tre omgångar körs hela vägen till slutscen och kontrollerad sparfil i huvudtestet.
* **SDL** startar den publicerade körfilen på både Windows och Linux i GitHub Actions. Virtuella drivrutiner gör det möjligt att kontrollera spelstart, ljudenhet, bildinnehåll och 120 renderade bildrutor utan fysisk skärm. Fysiska handkontroller, ljudkvalitet och mänsklig svårighetsgrad behöver bedömas separat.

## Redigera innehållet

Tabellerna i Content är UTF-8 med lodstreck mellan fälten. Översta raden beskriver ordningen. Håll ID:n stabila och bevara radordningen i tabeller som refereras med nummer.

| Fil | Innehåll |
| --- | --- |
| regions.txt, sites.txt, landforms.txt | Biomer, paletter, dialog, markörer och terrängformer |
| roads.txt | Vägkrav för dag och eko |
| dungeons.txt | Entréer, ritningar, sigillmekaniker, minnen och fiender |
| promises.txt | Uppdragsvillkor och ledtrådar |
| items.txt, foes.txt | Namn, kategorier, färger, stridsvärden och svagheter |
| music.txt | Tempo, grundton, bas och melodislinga |

Nya typer av verktyg, fiendebeteenden eller pussel kräver motsvarande C#-kod. Om du lägger till rum eller fynd, uppdatera antalskontrollerna i Tests och kör hela testsviten.
