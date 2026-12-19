# RandoQuest

**De tio fyrarna** är ett actionäventyr i pixelgrafik för Windows och Linux. Du spelar Mira, fyrvaktarens dotter. För sjutton år sedan stannade havet på himlen över Lyktäng. I dag hör du din fars röst från en fyr som aldrig har tänts.

[Hämta spelet](https://github.com/Dolente1337/RandoQuest/releases/latest) · [Byggningar och tester](https://github.com/Dolente1337/RandoQuest/actions/workflows/build.yml) · [Progressionslogik](docs/LOGIC.md)

![Startskärmen med fyren vid havet](docs/title.png) ![Mira på torget i Lyktäng](docs/village.png)

## Kom igång

| Plattform | Start |
| --- | --- |
| Windows x64 | Packa upp hela `RandoQuest-win-x64.zip` och kör `RandoQuest.exe` i mappen RandoQuest. |
| Linux x64 | Installera SDL2 om det saknas. Kör `tar -xzf RandoQuest-linux-x64.tar.gz` och sedan `./RandoQuest/RandoQuest`. På Debian och Ubuntu heter paketet `libsdl2-2.0-0`. |

Båda paketen innehåller .NET. Spelet går att spela offline. Behåll mappen Content bredvid körfilen.

1. Välj en tom sparplats med vänster eller höger och tryck Enter på **Standardkampanj**.
2. Välj **Börja resan**. Standardseedet är `LYKTA`, med normal svårighetsgrad och 14 obligatoriska skärvor.
3. Tala med Ylva väster om fyren. Öppna den lokala kartan med **M**. Gula markeringar visar var du kan hitta föremål. Det röda templet i nordost är Klockroten i standardkampanjen.
4. Använd **E** nära skyltar och portar för att resa. En låst port visar vad du saknar. **H** ger en ledtråd utifrån din nuvarande utrustning. I ett pusselrum återställer H pusslet.
5. Befria de tio fyrarna. Ta också gåvan vid varje altare. Sista fyren ligger i Himmelspiren. Du kan fortsätta leta efter saknade fynd efter slutscenen.

## Kontroller

| Handling | Tangentbord | Handkontroll med Xbox-layout |
| --- | --- | --- |
| Gå och sikta | WASD eller piltangenter | Vänster spak eller styrkors |
| Hugga, håll för upprepade hugg | Mellanslag, Z eller J | X |
| Undanmanöver | Shift eller L | B |
| Öppna, prata, använda port | E eller Enter | A |
| Använd aktivt föremål | X eller K | Y |
| Byt aktivt föremål | Q eller C | LB eller RB |
| Väska, välj med pilar och E | Tab eller I | Tryck vänster spak |
| Använd växtsalva | R | RT |
| Karta | M | View |
| Växla lokal karta och världskarta | Tab eller X på kartan | Y |
| Ledtråd eller återställ pussel | H | Tryck höger spak |
| Paus, ljud, spara och spoilerlogg | Esc | Menu |
| Snabbspara | F5 | LT |
| Växla helskärm | F11 | Tangentbord |

Pilar och verktyg laddas om automatiskt. Svärdet träffar i en båge. En röd varningslinje visar vart en fiende tänker rusa. När en boss omges av turkosa gnistor kan du korta sköldfasen genom att använda dess svaghet. Tryck H i bossrummet för ett tips.

Vila med E vid en fyr för att läka, fylla på salva och aktivera en återkomstpunkt. Med Skymningsklockan byter du samtidigt mellan dag och eko. Öppna världskartan, välj en aktiverad fyr och tryck E för att resa direkt. Q och C växlar kartlager. **Till fyren** i pausmenyn fungerar även inuti ett tempel.

## Skapa och dela en omgång

Välj **Nytt seed**. Välj raden **Seed** och tryck Enter, skriv högst 24 tecken med A–Z, siffror och bindestreck eller klistra in med Ctrl+V. Bekräfta med Enter. **Slumpa seed** ger ett nytt förslag.

| Inställning | Effekt |
| --- | --- |
| Svårighet | Lugn, normal eller svår. Påverkar fiendernas hastighet, bossarnas liv och skada mot spelaren. |
| Blanda föremål | Slumpar fördelningen av verktyg, uppgraderingar, skärvor och andra fynd. |
| Blanda nycklar | Flyttar de två lokala nycklarna inom varje tempel. De förbrukas aldrig. |
| Bossbelöningar | Gåvan vid altaret kan vara ett viktigt verktyg. Med valet av får du alltid en skärva. |
| Blanda ingångar | Blandar de tio första templen och grottorna inom respektive lager. Finalen ligger kvar i Himmelspiren. |
| Slumpa startkit | Ger ett extra verktyg och en uppgradering. Mira har alltid svärd och båge. |
| Skärvor | Välj mellan 0 och 24 obligatoriska gryningsskärvor. |
| Tidtagning | Visar aktiv speltid i HUD. Menyer och dialoger pausar klockan. Tiden fryser efter slutbossen. |

I pausmenyn finns **Kopiera seed**. Dela även alla inställningar och spelversionen. Välj **Skriv spoilerlogg** för att spara alla platser, inställningar och möjliga progressionssteg. Sökvägen kopieras till urklipp.

![Klockrotens plattor](docs/d0.C.png) ![Ljussmeden i Spegelgjuteriet](docs/d9.I.png)

## Världen

Det finns 12 regioner med olika terräng och vägar i dag och eko. Templen har sammanlagt 121 rum, inklusive 11 bossarenor. De 24 grottorna består av två rum var. Tillsammans med utomhuskartorna ger det 193 kartor och 280 fyndplatser. I ekot kan du hjälpa tolv invånare att avsluta något de lämnade efter sig.

| Tempel | Särdrag | Väktare |
| --- | --- | --- |
| Klockroten | Trampplattor, bågskytte och ljusväxlar | Rotmodern |
| Bronsgruvan | Flytta sten och spräng sprickor | Koppargeten |
| Vågsvalget | Sikta och spring mellan plattor | Djupton |
| Mörkerspinnet | Minns en väg och avslöja den med linsen | Nattvävaren |
| Solfällan | Släck lågor med Rimnålen | Torksol |
| Porslinsfortet | Skjut ett tungt block runt ett hörn | Kalkväktaren |
| Galeonen | Passera sigill med manteln | Virvelvinge |
| Benkören | Spela klockorna i rätt ordning | Den ihåliga |
| Vinterträdgården | Väck frön och rötter | Rimjätten |
| Spegelgjuteriet | Rikta prismor mot mitten | Ljussmeden |
| Sista fyren | Kombinera minne, eld och ljus | Lotsen utan namn |

## Spara och fortsätta

Tre sparplatser lagras lokalt, normalt i `%LOCALAPPDATA%\RandoQuest` på Windows eller `~/.local/share/RandoQuest` på Linux. Automatiska sparningar sker vid bland annat rumsbyte, fynd, klarade rum och avslut. En separat .bak-fil bevarar föregående sparning. Spelet sparar position, utrustning, liv, ändrad terräng, framsteg, fyrar och tid. När du laddar eller byter rum börjar pågående strider och olösta pussel om. Färdiglösta rum förblir klara.

## Bygg från källkod

Använd .NET 8 SDK. På Linux behövs även systemets SDL2-bibliotek. På Windows x64 finns SDL2 med i projektet.

```sh
git clone https://github.com/Dolente1337/RandoQuest.git
cd RandoQuest
dotnet build -c Release
dotnet run -c Release
```

Skapa självständiga paket för båda plattformarna med följande kommandon.

```sh
dotnet publish -c Release -r win-x64 --self-contained true -p:DebugType=None -o ../rq-win
dotnet publish -c Release -r linux-x64 --self-contained true -p:DebugType=None -o ../rq-linux
```

## Verifiering

Kör kommandona i projektmappen.

```sh
dotnet run -c Release -- --test 1000
dotnet run -c Release -- --playthrough LYKTA
dotnet run -c Release -- --playthrough SKYMNING shuffle
dotnet run -c Release -- --spoiler LYKTA
dotnet run -c Release -- --smoke
```

Det första kommandot testar bland annat rörelse, strid, verktyg, sparfiler, ljudmixning, kollisionskartor och en avsiktlig låsning. Det kör tre automatiska genomspelningar och genererar 1 000 seeds två gånger vardera. Testet av säkerhetskopian skriver avsiktligt en trasig fil i en tillfällig katalog. `--smoke` kör SDL i 120 bildrutor och skriver `smoke.ppm`. För en skärmlös körning sätts miljövariablerna `SDL_VIDEODRIVER` och `SDL_AUDIODRIVER` till `dummy`. `--spoiler` använder standardinställningarna och skriver `spoiler.txt`.

Testspelaren följer kartan med vanliga spelkommandon och känner till pussellösningarna. Den mäter inte hur lång tid det tar en människa att upptäcka dem. Uppskattning av speltid och finjustering av svårighetsgrad kräver speltester med människor.

## Teknik och resurser

Spelet är skrivet i C# med en fast simulering på 60 uppdateringar per sekund och en bildyta på 432 × 270 pixlar. SDL2 sköter fönster, inmatning, ljudutmatning och presentation. Spelgrafik, sprites, bokstäver och effekter ritas i koden. Nio musikstycken spelas från melodier i textformat med en egen synt. Berättelse, kartor, fiender, uppdrag och föremål kan redigeras i Content. Se [teknisk dokumentation](docs/LOGIC.md) och [beroenden och licenser](DEPENDENCIES.txt).
