# Notatki projektowe

## Zasady pracy
- Nie usuwamy starych skryptów, scen ani mechanik.
- Najpierw sprawdzamy, czy da się wykorzystać istniejące skrypty. Jeśli nie, tworzymy nowe obok starych.

## Do zrobienia: nowe sterowanie postacią
Status (2026-12-26): WASD, mysz, bron pod 1/2/3, celowanie, strzelanie i sprint (Shift) sa zrobione. C (kucanie) tez, Spacja jeszcze NIE.

Skrypty: `Assets/Scripts/ThirdPerson/DirectPlayerController.cs` i `Assets/Scripts/Character/CharacterCoreDirectControl.cs`.
Powrot do starego sterowania w scenie: wylacz `DirectControl`, wlacz komponenty `MovementHandler` i `AttackHandler`.

Dotychczas postać chodziła po NavMeshu tam, gdzie kliknęło się myszką. W nowej wersji gry sterowanie będzie bezpośrednie:

| Klawisz | Akcja |
| --- | --- |
| W A S D | chodzenie |
| Myszka | obracanie |
| Shift | sprint |
| B | widok bazy z góry (Command center), działa z każdego miejsca. Zamyka B, Esc, E albo F |
| C | kucanie (wcisnij, zeby kucnac albo wstac; sprint tez wstaje) |
| N | menu postaci (też Tab) |
| Spacja | skok |

Lista jest otwarta ("itd."), kolejne akcje ustalimy później.

Stare sterowanie (kliknięcie myszką + NavMesh) zostaje w projekcie.

### Istniejące skrypty do sprawdzenia przed pisaniem nowych
- `Assets/StarterAssets/ThirdPersonController/Scripts/ThirdPersonController.cs`
- `Assets/StarterAssets/InputSystem/StarterAssetsInputs.cs`
- `Assets/Scripts/ThirdPerson/ThirdPersonShooterController.cs`
- `Assets/Scripts/GameInput.cs`
- `Assets/Scripts/MovementHandler.cs` (obecne sterowanie kliknięciem)

---

# Plan gry (rozmowa z 2026-12-23)
Status: tylko plan, jeszcze NIE programujemy. Start dopiero, gdy Rafał powie.

**W jednym zdaniu:** prowadzisz garstkę ocalałych i z jednego domu robisz osadę, wysyłając ludzi po rzeczy, z których mogą nie wrócić.

## Ustalone
- **Serce gry:** społeczność ludzi w świecie post-apo, do 10 osób.
- **Baza:** miejsce, gdzie mieszkają. Zasoby się zużywają, więc trzeba chodzić na raidy.
- **Raidy automatyczne:** idą w tle z upływem czasu, w stylu Fallout Shelter.
- **Raidy z udziałem gracza:** w niektórych można walczyć samemu.
- **Raidy wyjątkowe:** bardziej rozbudowane, np. znalezione auto trafia do bazy albo karabin z rozbitego czołgu staje w bazie.
- **Prace:** każdy w bazie ma swoje zajęcie.
- **Charaktery i relacje** między ludźmi.
- **Wrogowie:** zombie i bandyci.
- **Przegrana:** dopiero gdy zginą wszyscy. Po śmierci swojej postaci gracz przejmuje kogoś innego z ekipy.
- **Cel:** odbudowa osady. Fabuła dojdzie później.
- **Mapa okolicy** z różnymi miejscami: puste, z łupami, potencjalne bazy itd.
- **Posterunki** obok głównej bazy, a główna baza czasem się zmienia (przeprowadzka).
- **Dwa widoki bazy:** chodzenie na WASD oraz widok z góry do budowania i zarządzania.

## Propozycje Claude'a (do potwierdzenia lub zmiany)
**Raid w tle**
- Wybór miejsca, 1-3 osób i sprzętu. Trwa 3-8 minut, tylko gdy gra jest włączona.
- Wiadomości przez radio i decyzja: wracać czy iść dalej.
- Wezwanie o pomoc: gracz może tam pojechać i zagrać to na WASD. To łączy zarządzanie ze strzelaniem.
- Raid własny musi się opłacać bardziej niż automatyczny.

**Zasoby na start:** jedzenie, leki, naboje, materiały. Paliwo dopiero razem z autem.

**Prace:** strażnik, kucharz, medyk, mechanik, zwiadowca.

**Charaktery:** każdy ma jedną zaletę i jedną wadę, które widać w grze. Najwyżej 6 cech na start. Relacje: przyjaźń i niechęć.

**Zombie a bandyci:** zombie ściąga hałas i atakują tłumem. Bandytów ściąga bogata baza, chcą zapasów i można się z nimi dogadać. Strzelanina ściąga zombie.

**Etapy osady:** kryjówka (3-4 osoby), obóz (5-6), osada (7-8), twierdza (10). Awans to wydarzenie, np. agregat z wyjątkowego raidu daje prąd.

**Mapa:** odkrywa ją zwiadowca, miejsca zmieniają się z czasem, auto otwiera dalsze. Większość miejsc to tylko punkty dla raidów w tle, na start 2-3 grywalne sceny.

**Posterunki i przeprowadzka**
- Posterunek: 1-2 osoby na stałe, daje jedną rzecz, najwyżej 2-3 naraz, można go stracić.
- Przeprowadzka: duże wydarzenie, 2-3 razy na grę. Nie da się zabrać wszystkiego, a stara baza zostaje posterunkiem.

**Widoki:** czas płynie w obu, z góry wolniej. O ważnych sprawach ludzi gracz dowiaduje się, chodząc po bazie.

**Miejsce na fabułę:** radio z dziwnym sygnałem, etapy osady, przeszłość nowych ludzi.

## Koncepcja z rozmowy z GPT (2026-12-29)
Status: pomysły na później, jeszcze NIE programujemy. Całość: `koncepcja_gry_survival.md`.

**Ustalone przez Rafała**
- Zombie zostają (w pliku koncepcji ich nie ma).
- Raidy zostają.
- Na razie do 10 osób, później może więcej.

**Pomysły z koncepcji**
- Najważniejsze są ludzie i przywiązanie do nich, a nie wielkość mapy, realizm grafiki czy liczba przedmiotów.
- Historie powstają same: z charakterów, decyzji gracza i wydarzeń. Bez długiej, liniowej fabuły.
- Początek: kilkanaście dni po upadku cywilizacji, troje ocalałych w opuszczonym domu, mało jedzenia i wody, podstawowe narzędzia, uszkodzony samochód.
- Każdy ma umiejętności, osobowość, potrzeby, wspomnienia, stan psychiczny i relacje. Ludzie kłócą się, przyjaźnią, odmawiają pracy, mogą odejść. Śmierć jest na zawsze.
- Trudne decyzje moralne (jak w This War of Mine).
- Później: miasteczko z 20-40 budynkami, 2-3 niezależne frakcje, handel, produkcja żywności, zajmowanie istniejących domów na bazy.
- Czego nie robić na początku: multiplayer, ogromny świat, budowanie wszystkiego od zera, zaawansowane niszczenie otoczenia.

**Propozycje Claude'a (do potwierdzenia lub zmiany)**
- Mała pierwsza wersja: jeden dom, 4 osoby, ok. 10 dni gry. Kolejno: 1. jedzenie się zużywa, głód ma skutki, kuchnia, 2. każdy ma jedną zaletę, jedną wadę i kogoś, kogo lubi albo nie znosi, 3. raid w tle, 4. noc losuje wydarzenie.
- Sprawdzian: czy po 10 dniach szkoda, że ktoś zginął. Dopiero potem miasteczko, handel i frakcje.
- Zamiast wielu budynków 2-3 dopracowane miejsca, reszta jako punkty na mapie raidów.
- Co wyróżnia grę: walka wręcz przy rzadkiej broni palnej oraz niepewne noce, których nie da się przespać.
- Naprawa samochodu jako pierwszy duży cel.

## Generator bohaterów (2026-12-29)
Cel: gra sama składa ludzi z części. Styl wybrany przez Rafała: ubranie kanciaste jak dom, twarz, dłonie i włosy gładkie. Najpierw wygląd, imiona, historie i umiejętności później.

**Zrobione (mężczyzna)**
- Scena `CharacterCreator`: strzałki przy częściach i kolorach, Random, Crowd of 12, 16 animacji.
- Create: wpisujesz imię i powstaje plik `ScriptableObjects/HeroLooks/<imię>.asset` (`HeroLookSO`: imię, zestaw części, wygląd). Wybrana w Saved postać pod tym samym imieniem jest poprawiana, cudzego imienia nie nadpisze. Claude dodaje te postacie do sceny gry.
- Palce skrócone o 1/4 i pogrubione przy eksporcie (`kitrigm.py`, `kitrigf.py`, blok "palce").
- 10 twarzy, 14 fryzur i łysy, 6 opcji zarostu (gładko, zarost, krótka i długa broda, wąsy, kozia bródka), kolory skóry, włosów, oczu, kurtki, chusty, spodni i butów.
- 15 kurtek, 10 par spodni, 10 par butów. Wysokie buty (`isTall`) używają drugiej siatki spodni z wpuszczonymi nogawkami (`tuckedMesh`).
- Części i kolory są w `HeroParts_Male`, składa je `HeroBody`. Kolory to paleta 64x64 na postać, układ wierszy musi zostać.
- Modele robi skrypt `D:\UNITY\_low_work\kit.py` (Blender), eksport `kitrig.py`. Ubrania: `kit2.py` i `kitrig2.py`, plik `HeroKit_MaleClothes.fbx`.
- Głowy mężczyzn są nowe (druga wersja, robione tak jak kobiety): `facem.py` (jeden wiersz liczb w `FACES` na twarz), `hairm.py` (fryzury), `beardm.py` (zarost osobno do każdej twarzy), składa je `kitm.py`, a `kitrigm.py` robi `HeroKit_Male.fbx`. Stara wersja leży w `_low_work\v7m`. `kit.py` dalej daje ciało, dłonie i pierwsze ubrania.
- Mężczyźni, do poprawy: krótka fryzura (Crew cut) w jasnych kolorach wygląda trochę jak łuski, irokez od przodu jak warkoczyk, duże loki jak bąbelki.

- Ubrania nie rozciągają się przy ruchu (2026-12-30): `_low_work\wagi.py` pilnuje, żeby rękaw trzymał się tylko ręki, tułów tułowia, a nogawka swojej nogi. Eksport wszystkich trzech plików naraz: `bash wagi.sh`.

**Zrobione (kobieta, `HeroParts_Female`)**
- 10 twarzy, 18 fryzur i łysa, 23 góry, 15 dołów, 13 par butów. 15 gór, 10 spodni i 10 butów jest wspólnych z mężczyzną, reszta tylko dla niej.
- Ten sam szkielet i animacje. Wspólne ubrania skrypt sam dopasowuje do jej sylwetki.
- Skrypty: `kit3.py` (jej ubrania), `kitf.py` (twarze, fryzury, dopasowanie), `kitrigf.py` (eksport `HeroKit_Female.fbx`).
- Twarze kobiet, trzecia wersja (wzór: zdjęcia Rafała w `D:\UNITY\WomenCharExamples`): prawdziwa rzeźba głowy, duże oczy, mały nos, miękkie światło. Robi je `facef.py` (jeden wiersz liczb w `FACES` na twarz), włosy z osobnych pasm robi `hairf.py`. Poprzednie wersje: `_low_work\v3` i `v4`.
- W `HeroParts_Female`: `shadeTint` to malowany cień i makijaż oczu, `browShade` to ciemność brwi.
- Każdy nowy wygląd najpierw ocenia osobny agent, dopiero potem ogląda Rafał.
- Do poprawy: krótkie fryzury (Buzz cut, Mohawk, Afro) są słabsze od reszty, wiele fryzur ma podobną grzywkę.
- Kamera kreatora używa drugiego renderera (`Mobile_Renderer`, dopisany w `PC_RPAsset`), bo cienie SSAO z bliska wyglądały na twarzy jak brud.

**Wpięte do gry (2026-12-29)**
- Conor, Paul i Miranda z kreatora są w `StartingBase`. Każde ma pusty plecak i te same statystyki (życie 300, chód 2, bieg 4.5). Gra zaczyna się nowym Conorem (`CharacterConor2`), stary Conor został w projekcie i na liście.
- Nie ma osobnego prefabu na postać. Wszyscy bohaterowie z kreatora używają wspólnego `CharacterHero` (gra) i `mesh_hero_stage` (menu), a wygląd bierze się z pola `hero` w `CharacterSO`. Dzięki temu gra może kiedyś sama tworzyć ludzi w trakcie zabawy: wystarczy utworzyć `HeroLookSO` i `CharacterSO` w pamięci i dać je `CommunityManager`.
- `HeroBody.Dress` ubiera postać i łączy części w jeden model. Modele HeroKit muszą mieć włączone Read/Write.
- Poprawienie postaci w kreatorze zmienia ją też w grze, tylko portret (`Assets/Photos/<imię>_portrait.png`) trzeba zrobić od nowa.
- Na starcie w bazie są tylko Conor, Paul i Miranda (`CommunityManager`, `maxOtherCharacters` 2). Dina, SWAT i reszta zostali na liście.
- Chwyt broni białej: warstwa animatora `MeleeGrip` (same palce prawej dłoni, klip `Melee Grip`) zaciska dłoń, a położenie broni ustawia obiekt `WeaponPositionInHand` w prefabie siekiery i noża, tak jak w broni palnej.
- Wyrzucanie: G wyrzuca to, co jest w ręce, a w ekwipunku (I) założona broń ma po najechaniu przycisk Drop. Naboje w magazynku zostają w broni.
- Broń w `StartingBase`: tylko nóż na blacie w kuchni (`Supplies/House/Knife`) i siekiera w pieńku na podwórku (`Supplies/Axe`). Testowa broń jest wyłączona, nie skasowana: `Test Weapons` (przed graczem) i `TestWeapons` (kałach i naboje w domu). Do testów wystarczy je włączyć w scenie.

**Do zrobienia**
- Losowi ludzie tworzeni przez grę: losowy wygląd i imię, portret robiony w grze, zapis.

## Zombie z części (pomysł Rafała, 2026-12-31)

- Scena `CharacterCreator`, wiersz Gender: Zombie male i Zombie female. Dodatkowe wiersze: Wound, Arms (brak dłoni, obgryziona ręka), Blood, Dirt. Create zapisuje zombie do `ScriptableObjects/ZombieLooks`.
- Zasada: gra sama nie losuje zombie. Rafał buduje te, które mu się podobają, Claude sprawdza je i robi z nich prefaby. Stare modele zombie zostają w projekcie.
- Styl: lżejsze od ludzi (średnio ok. 16,5 tys. trójkątów), straszne, nie dziecinne: szara skóra, kości, krew, rany, braki w ciele.
- Części: `3Dmodels/Characters/ZombieKit`, listy i kolory: `ScriptableObjects/Characters/ZombieParts_Male` i `ZombieParts_Female`. Skrypty Blendera: `BlenderSources/zombies` (`kitz.py` robi cały zestaw).
- Prefaby `Prefab/Zombies/Zombie1`-`Zombie6` (z `ZombieLooks`, warianty prefabu `Zombie`: skrypty i liczby dziedziczą). Siatki, kolory i materiał: `3Dmodels/Characters/ZombieKit/Built`. Głowa z włosami jest osobną częścią (`Head`), gotowa do odcinania.
- Zmiana wyglądu w `ZombieLooks` nie zmienia prefabu sama: prefab trzeba zrobić od nowa (`BlenderSources/zombies/make_zombie_prefabs.cs.txt`).
- `AbandonedStore`: wszystkie 16 zombie to nowe prefaby. W `StartingBase` nie ma już zombie (decyzja Rafała, 2026-12-31; testowe usunięte).
- Następne kroki: odcinanie głowy (tylko cios zabijający: miecz często, siekiera rzadko, nóż nigdy), potem miecz jako przedmiot.

## Eksploracja i umiejętności (2026-12-31)

- Otwiera się po powrocie ze sklepu. Command center albo N, zakładka **Raids**: kogo wysłać, kto jest w terenie i od ilu godzin, ostatnie powroty.
- Idzie tylko osoba wypoczęta, ze zdrowiem od 50%, i nie ta, którą się gra. W bazie zawsze ktoś zostaje. W drodze do wyjścia i z powrotem zombie jej nie widzą.
- Powrót: najpóźniej po 8 h i do 23:00, początkujący wyrusza do 17:00. Exploration 4: do 16 h, Exploration 7: do 24 h. Nikt nie wraca między 23:00 a 6:00, więc kto wyjdzie rano z poziomem 4, wróci wieczorem, a nocuje ten, kto wyjdzie po 14:00.
- Sama zawraca przy zdrowiu poniżej 35% albo z pełnym plecakiem. Nikt tam nie ginie.
- Contact: 75% szans, przy szumie kolejna próba po 0,5 h gry. „Come back" to około godzina drogi.
- Surowce same trafiają do zapasów, broń (rzadka) zostaje w plecaku tej osoby. O północy w terenie je się to, co się znalazło.
- Wszystkie liczby: `Resources/ExplorationSettings`. Przebieg liczy `ExplorationSimulation` bez sceny, więc wyprawy trwają też, gdy gracz jest w sklepie. Dane: `GameSave.Exploration` (w zapisie). Rozmowy: `ExplorationTalk`.
- `ExplorationManager` jest tylko w bazie. Po zapamiętaniu sceny trzeba go zamknąć (`Close`), inaczej stara scena przyjmie kogoś, kto zaraz zniknie.
- Gdy gracz zginie, a wszyscy inni są w terenie, czas mija do pierwszego powrotu i gracz przejmuje tę osobę.
- Umiejętności (`SkillType`): Building, Exploration, Fighting, Shooting, Agility. Bonus 3% na poziom (`SkillEffects`): obrażenia bronią białą, celność i szybkość celowania, tańszy sprint.
- Doświadczenie (`CharacterExperience`): 8 za zabicie, 1 za 2 sekundy sprintu, 6 do Fighting za wyleczenie ciężkich ran (raz na dobę). Exploration: 4 za godzinę i 3 za znalezisko.
- Historia daje poziom na start także w nowych umiejętnościach (`StoryWriter.GetStartSkill`).
- Nowy stan AI `Walk` (`CharacterAi.CommandWalk`): idź w to miejsce i nic innego nie rób.

## Zmęczenie i menu postaci (2026-12-31)

- Po co: żeby opłacało się zmieniać, kim się gra. Liczą się godziny gry bez snu, więc długość dnia i nocy można zmieniać bez poprawek.
- Progi: 18 h Tired (kondycja najwyżej 75%), 30 h Very tired (50%, wolniej wraca), 42 h Exhausted (30%, bez sprintu, ciemniejsze brzegi ekranu). Nikt od tego nie umiera. Ostatnia żywa osoba zatrzymuje się na Tired.
- Kary głodu i zmęczenia się nie dodają, liczy się większa. Na pasku kondycji głód jest brązowy, zmęczenie szaroniebieskie.
- Wszystkie liczby: `Resources/FatigueSettings`. Zmęczenie jednej osoby: `CharacterFatigue`.
- Odpoczynek: godzina snu zabiera 6 h zmęczenia, bez łóżka połowę. Zmęczona osoba, którą gracz nie gra, sama idzie spać także w dzień i wstaje wypoczęta (`CommunitySleep`, UpdateNap). Przez to zmęczony wartownik po nocy odsypia zawsze, Nap Chance działa tylko u wypoczętych.
- Very tired i Exhausted idą na wartę tylko wtedy, gdy nie ma nikogo innego.
- Podczas wyprawy ludzie w bazie śpią „w tle", gra liczy to po powrocie (`savedAtHours` w zapisie).
- Menu postaci (N): imię, zdrowie, energia, stan (`PersonCondition`), historia, umiejętności, ile godzin na nogach i ile dni w grupie. Pokazuje tylko to, co działa w grze. Stare wiersze Loyalty i Morale oraz stare kafelki umiejętności są w scenie wyłączone, na później.
- Historie składa `StoryWriter` z trzech list (praca, wydarzenie, charakter), raz na osobę, i trafiają do zapisu. Zawód budowlany daje na start Building 2 albo 3. Stare zapisy dostają nową historię, a poziom zostaje.
- Nowa umiejętność w `SkillType` sama pojawi się w menu.
- W starych scenach testowych (np. `TestingTown`) menu postaci ma dalej stary, zmyślony panel.

## Jedzenie i głód (zasada Rafała, 2026-12-29)
**Zasada (ustalone)**
- Ludzie nie jedzą z plecaka. Jedzenie wkłada się do bazy i baza je trzyma.
- O północy (24:00) każdy zjada z bazy 1 jednostkę. Posiłek leczy i daje dobry nastrój.
- Zapas nie spada poniżej 0. Gdy brakuje, spada maksymalne zdrowie i kondycja: 1. dzień -15%, 2. dzień -35%, 3. dzień -70%, 4. dzień -90%, 5. dzień śmierć.
- Na początku gry głównym celem jest szukanie jedzenia.

**Zrobione**
- `CommunityMeals` (obiekt `FirstBase` w `StartingBase`): kary, leczenie i liczba porcji są w inspektorze. `CharacterHunger` trzyma głód jednej osoby.
- Posiłek leczy 30% zdrowia i kasuje cały głód (wybór Claude'a). Gdy jedzenia starczy tylko dla części, najpierw jedzą najbardziej głodni (wybór Claude'a).
- Powiadomienia: kto zjadł, ile zostało, kto głoduje, kto umarł. Na paskach zdrowia i kondycji brązowa część to to, co zabrał głód.
- Jedna puszka = 1 posiłek (`resourceUnits` w `CannedFood`, wcześniej 5). W bazie na start leży 9 puszek, czyli 3 dni dla 3 osób (ustalone przez Rafała 2026-12-30).

**Do zrobienia**
- Nastrój: w grze nie ma go jeszcze wcale, posiłek na razie tylko leczy.
- Pierwszy raid, na który gracz idzie sam, potem raid w tle.

## Mapa na ścianie i raidy (pomysł Rafała, 2026-12-29)
Status (2026-12-30): mapa i wyprawa do sklepu w obie strony działają, opis niżej w „Wyprawa do sklepu". Automatyczna eksploracja też działa, opis w „Eksploracja i umiejętności".

**Ustalone**
- Na automatycznej eksploracji się nie ginie (na wyprawie, którą gra gracz, tak). Osoba może wrócić ranna, bez łupu, a nawet bez swojej broni, ale zawsze żywa.
- Podczas wyprawy czas w bazie płynie normalnie. Droga też trwa kilka godzin gry.
- Na wyprawę idzie na razie jedna osoba.

**Zrobione**
- Tablica nad stolikiem w salonie: E otwiera mapę. Klik w punkt, wybór osoby, Send. E, F albo Esc zamyka. Skrypty: `Assets/Scripts/Expedition`.
- Nowy punkt: Create > ScriptableObjects > Map Location (wzór: `ScriptableObjects/MapLocations/AbandonedGoodsStore`), potem dopisać go w `ExpeditionMapUI`, pole Locations. Kreskowana linia od bazy jest wyłączona (decyzja Rafała), włącza ją pole Show Lines.
- Mapa pokazuje dużą okolicę, żeby zmieściło się wiele punktów. Narysowane miejsca pod przyszłe punkty: miasteczko ze szpitalem i kościołem, dwie wioski, stacja kolejowa, tartak, kamieniołom, obóz wojskowy, domek nad jeziorem, farmy.

**Pomysł Rafała**
- Mapa na ścianie obok centrum dowodzenia. Na początku zaznaczona jest tylko nasza baza, od niej idą kreskowane linie do punktów (na start 2, np. opuszczony sklep).
- Eksploracja: wysyłamy kogoś, a on działa sam, jak w Fallout Shelter. Trwa 2-3 godziny gry (do ustalenia), wraca z łupem, czasem ranny.
- Wyprawa do punktu: klikamy miejsce, wybieramy, kto idzie, i gramy. Krótka scenka wyjścia z bazy i wejścia do nowego miejsca, w tym czasie ładuje się scena.
- Później może być kilka różnych map.
- Na później: na eksploracji można się z kimś zaprzyjaźnić.

**Propozycje Claude'a (do potwierdzenia)**
- Eksploracja odkrywa nowe punkty na mapie, a do punktów gracz idzie sam.
- (Stare liczby. Od 2026-12-31 godzina gry to 75 sekund w dzień i 35 w nocy, 8 godzin eksploracji w dzień to 10 minut.) 1 godzina gry to 25 sekund, więc eksploracja 6-8 godzin (2,5-3,5 minuty) zamiast 2-3 godzin (ok. minuty).
- Baza zostaje w pamięci, a miejsce wyprawy doczytuje się obok niej, żeby nic nie przepadło bez systemu zapisu.
- Kolejność: 1. mapa i eksploracja, 2. wyprawa do sklepu bez scenki, 3. scenki.

## Opuszczony sklep (scena `Scenes/AbandonedStore`, 2026-12-29)
Status: gotowa i podłączona do mapy.

**Ustalone z Rafałem**
- Duży sklep przy drodze, półki prawie puste, w środku nie ma prądu ani świec. W nocy nic nie widać.
- Latarki na razie nie ma, później będzie cennym znaleziskiem.
- Worek konserw (`BagOfCannedFood`) = 10 jedzenia (wcześniej 30). W magazynie leżą 4. Postać ma 2 duże miejsca, więc wyniesie najwyżej 2 worki naraz.
- Dwoje drzwi jest zamkniętych: tylne (skrót na zaplecze) i do magazynu. Da się je tylko rozrąbać siekierą, a hałas ściąga zombie.

**Jak to działa**
- Drzwi: prefaby `Prefab/AbandonedStore/AS_DoorBack` i `AS_DoorWarehouse`. W `InteractableActionDemolish` doszły pola Required Weapon (puste = dowolna broń biała), Locked Prompt i Noise Radius (drzwi 18 m, meble 0). Drzwi pękają po 5 ciosach.
- Ciemność (decyzja Rafała 2026-12-30): sala jest w dzień jasna, a pokoje prawie bez okien są ciemne same z siebie, także gdy patrzy się na nie z zewnątrz. Kamera nigdy nie zmienia jasności. Robi to `InteriorDarkness` (obiekt `World/Interior darkness`): lista pokoi i Light, czyli ile światła dociera (biuro 0.6, toaleta 0.36, korytarz 0.26, magazyn 0.08). Efekt widać dopiero po Play.
- Ściany i podłogi sklepu są do tego pocięte na pokoje (`Prefab/AbandonedStore/AS_StoreRooms.asset`). Po zmianie modelu sklepu w Blenderze trzeba je pociąć od nowa skryptem `BlenderSources/split_store_rooms.cs.txt`.
- Zombie: 2 na parkingu, 1 na podwórku, 3 w sali (obiekt `Zombies`). Łup: obiekt `Loot`.
- Modele: `BlenderSources/abandoned_store.py`, kolory wspólne z bazą. Scena powstała ze skryptu, ale teraz poprawia się ją normalnie w edytorze.
- W tej scenie wyłączone są menu bazy i postaci, posiłki, sen i warta.

### Sejf w biurze managera (2026-12-30, zbudowany)

- PIN = urodziny córki managera, Emmy (dzień i miesiąc, np. 14.07 = 1407). Losowany w każdej nowej grze, zapisywany z grą.
- Wskazówki (teksty po angielsku, żadna nie mówi wprost, że to kod): zgnieciona kartka przy koszu w biurze, zdjęcie Emmy na biurku, jej rysunek z tortem na zapleczu, kalendarz na ścianie obok kas z 6 zakreślonymi datami i samymi inicjałami. Szukać daty z literą E.
- Dla klimatu, bez związku z kodem: lista zakupów na kasie, kartka w toalecie, kartka o nadgodzinach na zapleczu.
- 3 błędne próby = alarm przez 12 s, słychać go na 40 m, zombie biegną. W tym czasie klawiatura nie działa. Niepełny kod nie liczy się jako próba.
- W środku Glock i 2 staki naboi 9 mm (po 40). Zapis pamięta kod, zużyte próby, otwarcie i to, co zabrano. Alarm po wczytaniu nie trwa dalej.
- Gra nie zatrzymuje się przy czytaniu. Zamyka E, F albo Esc, a gdy ktoś zrani postać, zamyka się samo.
- Skrypty: `Scripts/Store`. Ustawienia alarmu na `World/Safe and clues/AS_Safe` (skrypt `Safe`). Nowa kartka: skopiować jedną z `World/Safe and clues` i zmienić tekst w `ReadableNote`.
- Modele: `BlenderSources/store_safe.py`. Pismo ręczne: Patrick Hand (darmowa licencja OFL).

### Detale w sklepie (2026-12-30)

- Dokładniejsze modele wszystkich mebli i rzeczy (komputer, biurko, kasy, regały, auta itd.) oraz nowe: automat z napojami, dystrybutor wody, szafki, stojak na gazety, wózek ręczny, mop, uschnięta roślina.
- Drobiazgi na ścianach, podłodze i suficie (tabliczki, plakaty, kafelki, jarzeniówki, zegar) są w `World/Details/AS_StoreDetails`, osobny obiekt na każde pomieszczenie. Lampy celowo nie świecą.
- Modele: `BlenderSources/store_details.py`. Uruchamiać zawsze PO `abandoned_store.py`, bo ten nadpisuje rzeczy prostszą wersją.

### Auto z klaksonem i śpiące zombie (2026-12-30, zbudowane)

- Niebieskie auto na parkingu (`World/Horn car/AS_HornCar`). Drzwi: E otwiera i pokazuje kierownicę z bliska, a z kamieniem w plecaku E kładzie go na klaksonie. Bagażnik: E otwiera, drugie E podłącza akumulator. Kolejność dowolna.
- Kamień + akumulator = klakson przez 40 s, słychać go w całej scenie. Wszyscy zombie (także śpiący) biegną do auta, stają dookoła i je biją. Człowieka zauważają wtedy dopiero z 4 m. Potem kamień przepada, akumulator zostaje podłączony, więc wystarczy następny kamień.
- Przy drodze leży 5 kamieni (`Stone`, `InventoryItems/Misc`, prefab `Pick_Stone`).
- Zombie zamknięty w magazynie nie wyjdzie, dopóki ktoś nie rozbije drzwi. Stoi przy nich i wali.
- 16 zombie, z tego 8 śpi: 6 w sali, 1 na zapleczu, 1 w magazynie. Budzi ich hałas (słyszą z 75% zwykłej odległości) albo ktoś, kto bez kucania podejdzie na 2,2 m. Wstają 2 do 4 s. Jeden cios bronią białą w śpiącego zabija.
- Nowy śpiący: dowolny zombie w scenie, `ZombieAi` > Starts Asleep i Sleep Pose (0, 1, 2).
- Skrypty: `Store/HornCar`, `HornCarPart`, `HornCarUI`, `SoundLure` (przynęta do użycia też gdzie indziej), `Zombie/ZombieAiSleep`, `ZombieAiLure`. Model: `BlenderSources/horn_car.py`. Animacje: Not So Scary Zombie Pack, wstawanie w `Animations/Mixamo/Zombie`.
- Zapis pamięta drzwi, bagażnik, akumulator, kamień, resztę trąbienia i kto śpi.

### Pomysły na rozbudowę sklepu (2026-12-30, jeszcze nie zbudowane)

**Pomysł Claude'a: jedzenie w magazynie, do którego trzeba się dostać** (Rafał: zapamiętać na później)
- Wejście: główne drzwi zawalone. Wybicie szyby (szybko, głośno) albo cicho od tyłu.
- Sklep: resztki na półkach, część zombie śpi i budzi się od hałasu.
- Magazyn: klucz (cicho) albo siekiera (głośno). W środku mocniejszy zombie, np. Rzeźnik.
- Ucieczka: po podniesieniu pierwszego worka przewraca się regał, huk ściąga zombie z zewnątrz.
- Wybór: tylko 2 duże rzeczy naraz, a leżą jedzenie, leki, paliwo i rzadka broń. Reszta zostaje na następny raz.

**Druga lista pomysłów Claude'a** (Rafał: zapisać; jeszcze nie wybrane)
1. Przeszukiwanie szuflad, szafek, kas i aut przez E: trwa chwilę, czasem coś jest.
2. Śpiące zombie między regałami: skradasz się albo je budzisz. (zrobione)
3. Hałas pod nogami: szkło i puszki chrupią w biegu, zombie to słyszą.
4. Klucz do magazynu (cicha droga zamiast siekiery), np. przy zombie w stroju pracownika.
5. Rzeźnik w magazynie pilnuje worków z jedzeniem.
6. Alarm auta: włączasz specjalnie i odciągasz zombie na parking. (zrobione)
7. Ktoś żywy zamknięty w toalecie: może dołączy do bazy, może okradnie.
8. Automat z napojami: głośne rozbicie, w środku picie.
Claude polecał zacząć od 1, 2 i 3.

## Torby z surowcami i wyrzucanie rzeczy (2026-12-30)

- W świecie leży zwykła rzecz (worek jedzenia, kanistry itd.), po wzięciu gracz ma torbę, a po Drop na ziemi leży otwarta torba sportowa z widoczną zawartością. Gotowych toreb nie rozkładamy po mapie.
- Przedmioty w `ScriptableObjects/InventoryItems/Resoruce`: `BagOfCannedFood`, `BagOfFuel`, `BagOfWood`, `BagOfScrap`, `BagOfMedicine`, `BagOfAmmo`. Każda: 1 duże miejsce, 10 sztuk surowca.
- Nowe torby nie są jeszcze nigdzie do zdobycia. Żeby coś ją dawało: `InteractableActionPickUpItem` z tym przedmiotem i zwykłym modelem.
- Model po wyrzuceniu: pole Drop Prefab w przedmiocie (puste = stara papierowa torebka). Puszki, deski, scrap i 4 rodzaje naboi mają własne małe modele.
- Prefaby `Prefab/ResourceBags`. Modele i ikonki: `BlenderSources/resource_bags.py`.

## Misje (2026-12-30)

- Panel w lewym górnym rogu (`Prefab/UI/MissionTrackerUI`), widać go tylko w czasie gry. Obiekt `Missions` w `StartingBase`, skrypty `Scripts/Missions`. Listę misji ustawia `MissionManager.Awake`.
- Misja 1 `Repair the house` (uproszczona na życzenie Rafała): dom na poziom 1 i jedna sypialnia, razem 42 drewna i 24 złomu. Nie trzeba zbierać wszystkiego ani wszystkiego rozbijać, tylko pokój na sypialnię musi być oczyszczony z mebli.
- Zapis pamięta numer etapu z literą `m` (np. `m1`). Sam numer to stary zapis z dwoma etapami misji 1, przelicza go `MissionManager.LoadState`. Licznik zebranych rzeczy (`SceneMaterials`) został w projekcie, ale nic go teraz nie używa.
- Do końca misji 1 można budować tylko dom i sypialnie (`AllowedBuildings` w etapie misji), bo złomu jest 34, a potrzeba 24. Płoty odblokowują się po misji, a do tego czasu ich ikonek w ogóle nie ma na mapie bazy.
- Lecznica na razie w ogóle nie jest do wyboru (decyzja Rafała 2026-12-30): `InfirmaryLeft` i `InfirmaryRight`, Can Be Built wyłączone. Włączyć, gdy gra do niej dojdzie. Cel: budynki odblokowują się stopniowo z postępem, a później gracz sam decyduje.
- Misja 2 `Loot the store`: zaczyna się po misji 1 i kończy, gdy ktoś wróci ze sklepu żywy (także z pustym plecakiem). Do testów: `Missions`, pole Test Start Step = 1 zaczyna od razu od niej (tylko w edytorze, potem wrócić do 0).
- Po powrocie ze sklepu trwają naraz dwie misje: `Build the warehouse` i `Explore the area` (wysłać kogoś na eksplorację, zalicza się, gdy ta osoba wyjdzie z bazy). Dopiero wtedy otwiera się zakładka Raids, wcześniej jest wyszarzona (`MissionManager.IsRaidsUnlocked`).
- Kilka misji naraz: w `MissionManager.Awake` jeden etap to lista misji, a następny etap zaczyna się po skończeniu wszystkich. Każda misja ma na ekranie własną kartkę (`MissionPanelUI`). Zapis: `m2:1` = etap 2, misja nr 1 (licząc od 0) skończona.

## Magazyn w stodole (2026-12-30, zbudowany)

- Misja 3 `Build the warehouse`: zaczyna się po powrocie ze sklepu, wtedy na mapie bazy pojawia się `Barn`. Prawa strona stodoły, najpierw trzeba rozbić 2 stare skrzynie. Jeden poziom, bez limitu miejsca, nie da się go rozebrać.
- Koszt 30 drewna, 6 złomu i 450 punktów budowy (`ScriptableObjects/BaseBuildings/Warehouse`). Złomu jest w całej grze tylko 39 (34 w bazie, 5 w sklepie), więc koszt musi być mały.
- Dookoła stoi siatka z przejściem bez drzwi, a na ścianie stodoły przy broniach pali się zawsze jedna świeca. Magazyn otwiera się tylko od środka.
- E przy magazynie otwiera okno: ekwipunek i `Base storage`. Torby i surowce zamieniają się od razu na surowce bazy (`Scripts/Building/Warehouse.cs`), broń i amunicja zostają jako przedmioty. Ludzie sami broni nie biorą.
- Widać do 12 broni (6 długich, 6 krótkich i białych), reszta jest tylko w oknie. Stosy surowców to `StockPile`: pole Units Per Piece mówi, ile sztuk to jedna skrzynka. Jedzenie: skrzynka na każde 10, reszta jako puszki.
- Pomoce do testów są WYŁĄCZONE (2026-12-31), gra zaczyna od zera. Żeby włączyć: `Missions` / Test Start Step = 2 (od razu po sklepie), obiekt `Test Resources` (60 toreb przed domem), `Resource Manager` / Init Resource Data po 250.
- Modele robi `BlenderSources/warehouse.py`. Przesunięte, żeby zrobić miejsce: narzędzia na lewą ścianę, deski i złom do zebrania pod stryszek.

### Pomysł na później: ratowanie człowieka (Rafałowi się podoba, 2026-12-30, niezbudowane)

- Dzień po zbudowaniu magazynu przychodzi wezwanie o pomoc, np. przez stare radio. Na mapie pojawia się nowe miejsce (stacja benzynowa albo mały dom).
- Wysłana osoba ratuje kogoś, kto zabarykadował się przed zombie, i wracają razem. W bazie jest 4 ludzi, więc trzeba więcej jedzenia i kolejnego łóżka.
- Potem: duży nocny atak na bazę, lecznica i ranni, kolejne miejsca, obcy i handel.
- Małe rzeczy do zrobienia wcześniej: więcej złomu w sklepie (inaczej misja 3 może utknąć) i koniec gry, gdy zginie ostatnia osoba w bazie.
- Numer misji nieustalony: Rafał ma własny pomysł na to, co będzie następne.

## Wyprawa do sklepu (2026-12-30)
**Ustalone z Rafałem**
- Mapa nie działa do końca misji 1.
- Kto zginie w sklepie, ginie naprawdę. Gracz przechodzi do losowej osoby w bazie i może wyruszyć znowu. Ciało leży tam, gdzie padło, i ma wszystko przy sobie. Później: palenie albo grzebanie ciał.
- Czas w bazie płynie, ale nikt jej wtedy nie atakuje. Droga do sklepu trwa 1 godzinę w każdą stronę (Travel Hours w `AbandonedGoodsStore`).

**Jak to działa**
- `ExpeditionTravel` (prefab w `Resources`) prowadzi całą drogę: osoba odchodzi, widać nogi na asfalcie (wtedy ładuje się scena), napis, nogi w nowej scenie, kamera się podnosi i gracz dostaje sterowanie. Czasy i ustawienie kamery są w tym prefabie. W czasie drogi nie działa sterowanie, Esc ani zapis.
- Skąd się wychodzi i gdzie wraca: obiekt `Travel point` w każdej scenie. Powrót: E przy starym szyldzie „Miller Farm, fresh eggs, 3 mi” przy drodze (`Prefab/Travel/TR_FarmSign`). Dawny drogowskaz HOME (`TR_HomeSign`) został w projekcie, ale nie stoi w scenie.
- Nowe miejsce na mapie: pole Scene Name w Map Location, scena w Build Settings, a w scenie `Travel point`, drogowskaz i obiekt `Expedition` (misja i śmierć poza domem). Bez Scene Name mapa pokazuje po staremu „To be continued".
- Droga nie zapisuje gry na dysk. Stan obu scen jest w pamięci (`GameSave.SendPerson`), zapisuje go dopiero gracz.
- Północ podczas wyprawy: posiłki podaje się po powrocie, za każdą noc (`CommunityMeals`). Budowy w tym czasie stoją.
- Ciało po powrocie leży dokładnie tak, jak padło (`PersonData.lyingPose`). Wcześniej przesuwało się o 2 m i mogło wpaść za ścianę. Gdy leżałoby w ścianie, przy wczytaniu obraca się w wolne miejsce (`FallenPerson.TurnOutOfWalls`).
- Dzień (6:00-18:00) trwa 15 prawdziwych minut, noc 7 (Rafał, 2026-12-31). Jeden plik dla wszystkich scen: `Resources/DayNightSettings`, pola Day Minutes i Night Minutes.
- Ciała (`FallenPerson`) zostają też po śmierci w bazie, są w zapisie i można je przeszukać pod E. Mapa pokazuje, kto gdzie zginął. Gdy w domu nie ma już nikogo żywego, gra wraca do menu głównego.
- Droga w ujęciu na nogi (2026-12-31): 4 kawałki po 48 m w `ExpeditionTravel` > `Road/Tiles`, w każdym gęsty las na zboczu (jeden sklejony mesh `Prefab/Travel/TR_Forest.asset`), porzucone auto i płot. Las widać tylko po lewej, bo tam patrzy kamera; po prawej jest wąski pas drzew.
- Gdy ktoś odchodzi, zombie bliżej niż 14 m znikają z ujęcia (`Hide Zombies Radius`). Stan sceny jest już wtedy zapamiętany, więc po powrocie są na miejscu.
- Modele drogi, zbocza, szyldu i dawnego drogowskazu: `BlenderSources/travel.py` (z `--new` tylko szyld i zbocze).

## Napad przy wyjściu ze sklepu (pomysł Rafała, 2026-12-31, zbudowany)
- Start: znak "Go home" z co najmniej 1 torbą w plecaku. Raz na całą grę. Bez torby zwykła droga do domu.
- Z Glockiem (gdziekolwiek w plecaku, z nabojem w magazynku albo luzem) jest "Shoot" na ok. 3 s w zwolnionym tempie. Bez Glocka albo za późno: zbir zabiera wszystkie torby, reszta rzeczy zostaje, misja 2 i tak się zalicza.
- Po strzale gracz wraca do sterowania: ciało (E) ma AK47, 60 naboi, nóż bojowy i 3 puszki, torby leżą obok. Strzał słychać, więc zombie przychodzą.
- W trakcie scenki: zegar stoi, zombie stoją, nie można zapisać ani otworzyć menu. Gracz nie może w niej zginąć.
- Gra zapamiętuje wynik (`GameSave.Robbery.outcome`: BagsTaken / RobberShot) i wygląd zbira. Na później: jego powrót.
- Pomoc do testów: siekiera na drodze przed sklepem, obiekt `Test Axe` w scenie `AbandonedStore`. Wyłączona od 2026-12-31, nie skasowana.
- Cała scenka: `Scripts/Robbery/RobberyScene.cs`, obiekt `Robbery` w scenie `AbandonedStore` (miejsca postaci i toreb, prędkość, czasy). Każde ujęcie to jedna linijka `SetCamera(skąd, na co, kąt)`. Napisy: `Prefab/UI/RobberyUI`.
- Wygląd zbira: listy dozwolonych twarzy, fryzur, ubrań i kolorów w `ScriptableObjects/Characters/RobberLook`. Nazwy takie same jak w kreatorze postaci.
- Animacje: `Animations/Mixamo/Robbery` (podnoszenie, zadowolony, śmierć od strzału w głowę). Podniesionych rąk nie ma. Rzut jest, ale nieużywany: Rafał woli sam asfalt, na który spadają torby.
- Patrzenie głową: `Scripts/Robbery/HeadLook.cs`, `LookAt(miejsce)` i `Stop()`. Działa na każdej postaci z ludzkim szkieletem, także w trakcie animacji.
- Broń z ciała albo magazynu bez miejsca w plecaku trafia do ręki, a poprzednia do plecaka, jeśli się mieści (`CharacterCore.TryTakeFrom`). Jak się nie da, jest napis "No room".
- Błysk wystrzału: `Prefab/Combat/MuzzleFlash`, pole Muzzle Flash Prefab w broni (na razie tylko Glock, działa przy każdym strzale).
- Glock jest teraz małym przedmiotem. Stare zapisy same go przekładają.
- Pudełko "Search" jest teraz na leżącym ciele, a nie tam, gdzie człowiek stał.

## Nowe bronie: modele (2026-12-30)
Status: same modele i prefaby, jeszcze NIE są przedmiotami w grze (brak statystyk, ikon, dźwięków i miejsca na mapie).

- Prefaby: `Prefab/Weapons/New`. Palne: Pistol45, Service9, PistolCompact, Revolver, PipePistol (samoróbka), PumpShotgun, SawedOff, HuntingRifle, Smg. Białe: HuntingKnife, KitchenKnife, Machete, FoldingKnife, ButterflyKnife, ScrapShiv, NailBat, Crowbar, PipeWrench.
- Każda ruchoma część to osobny obiekt w `Model`, ze środkiem w osi obrotu. Te same części nazywają się tak samo: Slide, Barrel, Magazine, Trigger, Hammer, Bolt, Pump.
- Części podpięte: bęben i wyrzutnik pod `Crane` w rewolwerze, stopka pod `Stock` w Smg, zatrzask pod `HandleFront` w motylku.
- `Muzzle`, `ShellEject` (tu wylatuje łuska) i `HitPoint` to punkty pomocnicze. `WeaponPositionInHand` ustawia broń w dłoni, sprawdzone w grze w pozach Glocka, AK47, noża i siekiery.
- Zmiany kształtu: `BlenderSources/weapons.py`. Kolory: `3Dmodels/Weapons/New/Materials`.

## Rodzina Millerów: dekoracje w bazie (2026-12-30)

- Historia: Martha, Tom, Lily i Ben wyjechali w pośpiechu. Tom pojechał niebieskim autem do sklepu i nie wrócił, sąsiad Frank zmienił się w zombie, pies Rex pobiegł za autem.
- Modele: `BlenderSources/home_details.py` → `3Dmodels/HomeDetails`, prefaby `Prefab/StartingBase/HomeDetails`. W scenie obiekty `Family things` w domu, w stodole i na podwórku.
- 5 rzeczy do czytania (E): list na ganku, kalendarz w salonie, lista zakupów na lodówce, pamiętnik Lily na piętrze, notatka Toma w stodole (podpowiedź do sklepu). Teksty zmienia się w scenie w komponencie `ReadableNote`.
- Dekoracji nie da się rozbić ani zabrać, więc liczniki misji się nie zmieniają. Nic nie stoi na meblach do rozbicia, bo wisiałoby w powietrzu.
- Dekoracje w pokojach na piętrze (`HD_RoomLeft`, `HD_RoomRight`) znikają, gdy ekipa zaczyna tam budować (`RoomArea`, lista Removed By Crew), i zapis to pamięta. Nową dekorację w tych pokojach trzeba dodać do tej listy.
- Wóz ma osobny collider na skrzynię i cienki na dyszel. Postać chodzi po NavMesh, więc po zmianie collidera w bazie trzeba też zrobić Bake na obiekcie `NavMesh`.
- Stolik ze starym radiem przy schodach usunięty (2026-12-30). Pomysł Rafała na później: takie rzeczy gracz sam wnosi do domu.

## Życie ludzi w bazie (2026-12-30)

- Wolna osoba, zamiast tylko chodzić, wybiera sobie zajęcie: siada (bujany fotel, fotel w salonie, ławki na podwórku i w stodole, trawa, pod drzewem, przy sianie), grzebie w ogródku, robi coś przy warsztacie, przy mapie, przy blacie albo sięga na półki w kuchni. Między zajęciami czasem przystaje i się rozgląda.
- Rozkaz, budowa, sen, warta, zombie w pobliżu albo przejęcie przez gracza przerywa zajęcie. Siedzący najpierw wstaje.
- Miejsca: komponent `ActivitySpot` w scenie (`World/Activity spots`, miejsca na ławkach są dziećmi ławek i znikają z nimi). Punkt = gdzie stoją stopy, przód = gdzie osoba patrzy. Nowe miejsce: skopiować istniejące, przesunąć, ustawić `Kind`. `Only By Day` = tylko w dzień, `Weight` = jak często wybierane.
- Skrypty: `Scripts/Activity` (`CharacterActivity` dodaje się postaci sam). Animacje: `Animations/Mixamo/Life`, stany `Life ...` w animatorze.
- Czekają w `D:/UNITY/MixamoPaczki`: grzanie rąk przy ognisku, taczka, noszenie skrzynek, podlewanie, dojenie.

## Wymiana rzeczy z ludźmi (2026-12-30)

- E przy osobie z bazy: staje (siedzący wstaje), patrzy na gracza i czeka. Pokazuje się lista z opcją Transfer Items (klawisz 1), a po niej okno z dwoma plecakami. Kliknięcie przenosi cały stos, także założoną broń razem z nabojami. Esc zamyka i osoba wraca do swoich spraw.
- Przy otwartym oknie kamera podjeżdża bliżej i w bok, żeby rozmówca był widoczny obok okna (pola `transfer...` w `DirectPlayerController`).
- Cios, zombie bliżej niż 6 m albo alarm przerywa czekanie i zamyka okno. Śpiącego i wartownika na wieży nie da się zaczepić.
- Broń trafia do plecaka, a nie do ręki. Osoba AI sama zakłada z plecaka tylko dużą broń i tylko wtedy, gdy broni punktu bez broni palnej.
- Skrypty: `InteractableActionTransferItems` (na prefabach postaci), `CharacterAiStateWaitHelper`, okno w `InventoryUI` (`PersonInventoryBlock` jest na razie tylko w StartingBase).
- Nowa opcja przy człowieku: skrypt z `IInteractableAction` na jego prefabie, sam wejdzie na listę.

## Zapis gry i menu główne (2026-12-30)

- Scena startowa: `Scenes/MainMenu`, układ jak w State of Decay 2: Continue (tylko gdy jest zapis, wczytuje najnowszy), Start New Journey, Settings, Quit. Inny slot wczytuje się w grze: Esc > Load Game. Działa myszka oraz strzałki i Enter.
- Tło menu: obiekt `Campfire` = ta sama chata z ogniskiem co przy wyborze postaci (`CharacterStageCabin`), więc zmiana prefabu zmienia oba miejsca. Rzeczy dodane tylko w menu są w `Campfire/Decorations`. Kamera lekko pływa (`MenuCameraSway`).
- Ustawienia: `Scripts/GameSettings` i okno `Prefab/UI/Menu/SettingsUI` (głośność, czułość myszy, pełny ekran). Wspólne dla wszystkich zapisów. W pauzie jeszcze ich nie ma.
- 5 slotów. Nowa gra od razu zajmuje slot, dalej zapisuje się ręcznie: Esc w grze > Save Game. Do tego jest zapis automatyczny (niżej).
- Esc = menu (`Prefab/UI/Menu/PauseMenuUI`). Nie zatrzymuje gry (ustalone 2026-12-30), tylko gracz nie steruje wtedy postacią. Gdy otwarty jest plecak albo mapa, Esc zamyka najpierw je.
- Zapisane: dzień i godzina, ludzie (miejsce, zdrowie, głód, kondycja, umiejętności, broń z nabojami, plecak), surowce, budynki i budowy w trakcie, rozbite meble, przedmioty na ziemi, zombie. Każda scena osobno, więc stan bazy zostaje, gdy zapisuje się w innej scenie.
- Po wczytaniu liczy się od nowa: kto śpi i kto ma wartę, pościg zombie, zajęcie ludzi. Śpiący stoi przy łóżku.
- Nie da się zapisać na drabinie i po śmierci gracza.
- Pliki: `%userprofile%/AppData/LocalLow/DefaultCompany/ZombieDefendURP/Saves/slotN.json`. Obok kopia `.bak`, czytana, gdy główny plik jest zepsuty.
- Skrypty: `Scripts/Save` (`GameSave` = nowa gra, zapis, wczytanie), `Scripts/UI/Menu`.
- Nowa rzecz w scenie z istniejącym skryptem (mebel, przedmiot, zombie): wystarczy zapisać scenę, `SceneSaveState` dopisze ją sam. Nowy rodzaj rzeczy do zapamiętania: skrypt musi mieć `ISceneState`. Nowa scena gry: dodać obiekt ze `SceneSaveState`, prefab `PauseMenuUI` i wpisać scenę w Build Profiles.
- Nowy przedmiot, postać, surowiec albo budynek trafia do `Resources/GameCatalog` sam.
- Zapis automatyczny (`AutoSaver`, `GameSave.AutoSave`): osobny plik `autosave.json`, jeden dla wszystkich gier. Robi się przed wyjściem z bazy na wyprawę, po powrocie (także po śmierci na wyprawie) i po północy. W sklepie po przyjściu nie, żeby został zapis sprzed wyprawy. Nie rusza 5 slotów gracza.
- Lista Load Game ma na górze wiersz "Autosave", w Save Game i nowej grze go nie ma. Continue bierze najnowszy zapis, także automatyczny. Po wczytaniu gra dalej należy do swojego slotu.
- Gra uruchomiona prosto ze sceny w edytorze (bez menu) nie zapisuje się sama.
- Przejście między bazą i sklepem: sekcja "Wyprawa do sklepu".
- Miejsca obrony (`BaseDefenseController`) nie są zapisywane, bo żadna scena ich teraz nie używa.

## Noce (pomysł Rafała, 2026-12-28)
Status: tylko pomysł, jeszcze NIE programujemy.

**Ustalone**
- Nie robimy fal: noc nie oznacza za każdym razem ataku zombie albo bandytów.
- Każda noc może być inna i gracz nie wie, jaka będzie:
  - spokojna, nic się nie dzieje,
  - zombie idą obok i mogą do nas zajść, ale nie muszą,
  - przychodzą bandyci,
  - przychodzą zwykli, dobrzy ludzie.
- Najważniejszy jest klimat i niepewność, a nie liczba wrogów.

**Propozycje Claude'a (do potwierdzenia lub zmiany)**
- Noc losuje wydarzenie, ale gracz ma na to wpływ: hałas i światło ściągają zombie, pełny magazyn ściąga bandytów. To samo wydarzenie nie wypada dwa razy z rzędu, a po ciężkiej nocy zwykle jest spokojna.
- Zombie przechodzące obok: grupa idzie swoją trasą koło bazy. Cicho i po ciemku minie nas, a strzał albo bieg ją ściągnie (słuch i wzrok zombie już działają).
- Obcy przy bramie: z daleka nie wiadomo, kim są. Można wpuścić, pohandlować, odprawić albo celować. Dobrzy proszą o nocleg lub leki, wymieniają się albo chcą dołączyć. Bandyci mogą udawać dobrych.
- Zapowiedzi zamiast napisu na ekranie: jęki w lesie, szczekanie psa, światło latarki między drzewami, pukanie do bramy.
- Decyzje wracają: komu pomogliśmy, ten kiedyś pomoże. Kogo okradliśmy albo odprawiliśmy, ten może wrócić z kolegami.
- Kolejność: 1. losowanie nocy + spokojna noc + zombie przechodzące obok, 2. obcy przy bramie (dobrzy), 3. bandyci.

## Rozbudowa domu (pomysł Rafała, 2026-12-28)
Status: zrobione pokoje na piętrze (sypialnia z 3 poziomami albo ambulatorium), wzmocnione okna i drzwi oraz wieża na dachu. Reszta to pomysł.

**Ustalone**
- Trafiamy na opuszczoną farmę. Poza płotem odbudowujemy też dom.
- Najpierw trzeba oczyścić dom z gratów, dopiero wtedy można w nim budować.
- Zombie nigdy nie wchodzą do domu, to nasza baza (umowna zasada, działa też bez drzwi).
- Dziura w dachu: można tam wejść i zrobić wieżę obronną.
- W pokojach powstają różne pomieszczenia, np. kuchnia, sypialnia, siłownia.

**Dom teraz (zmierzone):** parter: salon ok. 6 x 7,5 m (stół dowodzenia, skrzynia, schody) i kuchnia ok. 3,5 x 7,5 m. Piętro: dwa pokoje ok. 4,7 x 4,7 m i korytarz. Największa dziura w dachu jest nad prawym pokojem, od strony podwórka i drogi; druga nad schodami, od strony tyłu domu.

**Propozycje Claude'a (do potwierdzenia lub zmiany)**
- Każde miejsce ma kroki: zagracone, oczyszczone, zbudowane, ulepszone. Graty dają deski i złom na budowę.
- Salon: serce domu, zostaje. Ulepszenia: kominek, wspólny stół, radio.
- Kuchnia: zawsze kuchnia. Posiłki zużywają mniej jedzenia i poprawiają nastrój.
- Lewy i prawy pokój: gracz wybiera sypialnię (więcej ludzi, szybszy odpoczynek) albo ambulatorium (leczenie). Siłowni na razie nie robimy (ustalone). Pomieszczenia są gotowe, całość buduje ekipa, gracz nie ustawia mebli (ustalone). Pokoi jest mniej niż pomysłów, więc wybór ma znaczenie. Można przebudować za część kosztów.
- Korytarz: zbrojownia albo magazyn.
- Dach: załatać (sucho, lepszy sen) albo zrobić wieżę z drabiną z prawego pokoju. Wieża: strażnik widzi dalej i ostrzega w nocy, gracz może z niej strzelać, ale strzały ściągają zombie.
- Okna i drzwi: deski, potem wzmocnienie złomem.
- Stodoła (ustalone: bez zwierząt): warsztat, później garaż. Chlew: do wymyślenia.
- Kolejność: 1. (zrobione) sprzątanie i pokoje z wyborem, 2. (zrobione) okna, drzwi i wieża na dachu, 3. (zrobione) nocna warta na wieży, 4. kuchnia, 5. stodoła i chlew.

## Kolejność budowania pierwszej wersji
1. Baza i 4 osoby, chodzenie i przełączanie widoku.
2. Zasoby i czas: jedzenie znika, dzień mija.
3. Raid w tle z radiem.
4. Wezwanie o pomoc, grane na WASD w `TestingTown`.
5. Atak zombie na bazę.

Potem stop i granie. Jeśli wciąga, dokładamy resztę. Nowe pomysły trafiają na listę poniżej.

## Na później
- Fabuła.
- Wrak czołgu z karabinem i auto jako raidy wyjątkowe.
- Spacja w sterowaniu.

## Znane błędy do naprawy
- Gdy w bazie umrze ostatnia osoba (np. z głodu), nic się nie dzieje: brak końca gry, trzeba wyjść przez Esc. Na wyprawie działa (powrót do menu).
- Gdy wysłana osoba zginie w chwili ściemniania ekranu przed wyprawą, w konsoli pojawia się błąd "Resume" z `CharacterAi`. Gra działa dalej.
- Build do .exe raczej się nie uda: `InteractableActionPickUpStack.cs` ma `using UnityEditor...` (nie robiliśmy jeszcze builda).
- Po śmierci gracza kamera nie wraca: `ActiveCharacterManager` za wcześnie czyści aktywną postać.

---

# Scena StartingBase (pierwsza baza, rozdział 1)
- Dom z piętrem, stodoła, chlew, las i polna droga. Bez zombie, jeden gracz (Zeke bez siekiery na start).
- Siekiera jest wbita w pień obok domu. Stare meble rozbija się na deski: prefaby `Assets/Prefab/Demolishable/Demolishable_Old...`, pola Interactions To Demolish i Reward Amount.
- Modele: `Assets/3Dmodels/StartingBase`, a źródło do Blendera: `BlenderSources/StartingBase.blend`.
- Gra zaczyna się od razu w widoku 3. osoby (`StartInThirdPerson`). Menu postaci i widok z góry są wyłączone w tej scenie: `MainOverviewUI`, pola Character Menu Enabled i Base View Enabled.
- Centrum dowodzenia: stolik z mapą w salonie. E pokazuje bazę z góry i zasoby, E, F albo Esc wraca. Poza stolikiem widoku z góry nie ma. Skrypt: `InteractableActionOpenCommandCenter`.
- Skrzynia obok stolika: E oddaje z plecaka wszystkie surowce do bazy (`InteractableActionDepositResources`). Deski i złom idą do Materials, konserwa to 5 Food. Baza startuje od zera.
- W sterowaniu WASD interakcja jest pod E, a F nadal działa.
- Interakcja wybiera to, na co gracz patrzy (`InteractorLook`), z rzeczy w zasięgu ręki. Tolerancja: pola Look Side Angle i Look Up Angle w `Interactor` na postaci. Drabina, drzwi i plac budowy same mówią, gdzie trzeba patrzeć (`ILookAreas`). Postacie bez gracza nadal biorą najbliższą rzecz.
- Wygląd podpowiedzi: `Prefab/UI/InteractionUIManager`, obiekt `InteractionPrompt`. Stara podpowiedź została w prefabie. Wraca, gdy pole Prompt View jest puste.
- Płot: 4 strony na systemie slotów (`BaseSlotPoint`, obiekt `Fence slots`). W widoku z góry klikasz stronę, potem Repair. Koszt i punkty budowy: `ScriptableObjects/BaseBuildings/Fence...`, pola Repair Cost (8 Wood + 8 Scrap) i Build Points (1000). Cancel oddaje koszt za niezbudowaną część. Płot pojawia się dopiero po wciśnięciu Play.
- Płot po odbudowie jest ze złomu (`SB_ScrapFence...`, `Fence..._Scrap`). Stary drewniany (`SB_FenceNew`, `Fence..._New`) zostaje w projekcie, można go wpiąć w `ScriptableObjects/BaseBuildings`.
- Zasoby bazy: `ResourceMaterials` to teraz drewno (Wood), złom ma osobny `ResourceScrap`.
- Baza startuje z zerem wszystkich surowców (ustalone 2026-12-30). Do testów: obiekt z `Resource Manager`, pole Init Resource Data.
- Budowa na punkty: po Repair staje rusztowanie, a gracz podchodzi i klika E raz. Drugie E, ruch, atak, celowanie albo menu przerywa, a postęp zostaje. Uderzenie co 2 s, poziom Building 1 = 10 punktów, każdy następny +2. Build Points = 0 w budynku oznacza po staremu, na czas.
- Ustawienia budowania na prefabie postaci: `CharacterBuilder` (tempo, punkty, młotek, iskry, dźwięk) i `CharacterSkills` (poziomy). Skrypty: `Assets/Scripts/Building`. Pasek: `Prefab/UI/BuildProgressUI`.
- Animacja młotka i model: paczka Human Crafting Animations FREE (Kevin Iglesias, Asset Store), użyte pliki w `Assets/Animations/Crafting`. Dźwięk `build_hammer.wav` zrobiony w skrypcie.
- Ludzie w osadzie: `CommunityManager`, pole Other Starting Characters (teraz Dina Fritz i SWAT Operator, bez broni). Chodzą w promieniu Base Radius (13) z `BaseManager`.
- DO TESTÓW WALKI: `CommunityManager`, pole Spawn Other Characters włącza ludzi, a obiekt `TEST Zombies` (teraz wyłączony) ma 8 zombie.
- Dzień i noc: obiekt `DayNightManager` w StartingBase. Długość dnia i nocy jest w `Resources/DayNightSettings` (15 i 7 minut), Start Hour to godzina startu (8). Dzień 6:00-18:00, noc 18:00-6:00.
- Jasność nocy: Night Brightness w `DayNightManager` (1 = teraz, 2 = jaśniej, 0.5 = ciemniej). Jak daleko widać: Night Preset, Fog End (45 m). Blade kolory i ciemne rogi: `Assets/Settings/NightProfile`. W menu i widoku bazy noc jest jaśniejsza.
- Świece: prefaby `SB_Candle` i `SB_CandleGroup` w `Prefab/StartingBase`. Skrypt `NightLight` sam zapala je około 18:30 i gasi rano. Nie stawiać na meblach do rozbicia, bo zawisną w powietrzu.
- Numer dnia (`CurrentDay`, od 1) rośnie o północy, wtedy leci zdarzenie `OnDayChanged`. Pod nie podepniemy później zasoby. Dzień i godzinę w menu pokazuje `DayClockUI`.
- Klawisze sterowania postacią są w `Assets/Settings/Input/InputActions`, mapa Character. Kod czyta je przez `GameInput.Instance.Character`, bez klawiszy wpisanych w skryptach. Po zmianie klawisza kliknij Save Asset.
- Ctrl przełącza lekki bieg (domyślny) i chód: `DirectPlayerController`, pola Run Speed i Walk Speed. Shift dalej sprintuje.
- N albo Tab otwiera menu postaci (w StartingBase też). Zostawiona postać przechodzi pod AI.
- Wolni ludzie sami idą budować: `BuildCrew` na obiekcie z `BaseManager` (najwyżej 3 na budowę), praca w `CharacterAiStateBuildHelper`.
- Rusztowanie blokuje przejście od razu po Repair, brama zostaje otwarta.
- Budowa, dalej: etap 3 czas w Command center.
- Brama jest na razie zawsze otwarta.
- Powiadomienia o przedmiotach: `ItemNotificationsUI` w Canvas, wyglad w prefabie `Prefab/UI/ItemNotificationEntry`. Nowe miejsce, ktore daje przedmiot, wola `ItemNotifications.Notify`.
- Rozbijanie: mebel rozpada sie na swoje deski (`BreakIntoPieces`). Model musi miec w imporcie wlaczone Read/Write, inaczej poleca tylko drzazgi. Wstrzasy, drzazgi i start dzwieku ustawia sie w `InteractableActionDemolish`.
- Pokoje: obiekt `Room slots` (Left room, Right room). `RoomArea`: lista gratów Clutter i gruz, który sprząta ekipa. Nowy mebel do rozbicia trzeba dopisać do Clutter. `BaseSlotPoint`, pole Build Options: co można tu zbudować.
- Pomieszczenia: `ScriptableObjects/BaseBuildings/Bedroom...` i `Infirmary...` (osobno na lewy i prawy pokój): Build Cost, Build Points (350, poziom 2: 500, poziom 3: 150, ambulatorium 450), opis, ikona. Układ mebli: `Prefab/StartingBase/Rooms`. Wersja `_Construction` musi mieć tyle samo części w tej samej kolejności, a każda część `Box Collider`, inaczej ekipa nie skończy budowy.
- Widok bazy jest zagnieżdżony: mapa, `Main building` (kamera nad domem bez dachu i lista pokoi), pokój. Esc, E i F cofają o krok, B zamyka całość. Nowy pokój: dopisz do Rooms w `BaseBuildingGroup` na obiekcie `Room slots`.
- Poziomy: pole Upgrade w budynku wskazuje następny poziom (koszt i punkty bierze z niego). Sypialnia: 1 = dwa łóżka z odzysku, 2 = dwie piętrówki (4 miejsca), 3 = jeszcze dwa materace (6 miejsc). Podczas przebudowy pokój nie działa. Część o tej samej nazwie w obu prefabach (gotowym i `_Construction`) zostaje z poprzedniego poziomu bez pracy.
- Spanie ludzi: `CommunitySleep` (na tym samym obiekcie co `BuildCrew`). Każdy ma na każdą noc własne losowe godziny: Bed From / Bed To (23-2), Wake From / Wake To (6-7:30), Stay Awake Hours (ile jeszcze nie śpi ktoś oddany przez gracza albo obudzony alarmem), Health Per Hour (8). Mechaniki wpływające na sen dopisywać w `PickBedHour`.
- Gracz sam nie śpi i nie ma żadnego przeskoku nocy (ustalone). Przejęty śpiący budzi się, a oddana postać kładzie się po chwili. Kto pilnuje posterunku, nie idzie spać. Dla kogo zabraknie łóżka, ten nie śpi.
- Alarm: cios budzi wszystkich. Zombie bliżej niż Wake Distance (12 m) budzi tylko śpiących poza domem, bo do domu i tak nie wejdzie.
- Miejsce do spania: `SleepSpot` na prefabie łóżka, na wierzchu materaca, przód w stronę poduszki. Entry: Side (siada na brzegu), Floor, Ladder. Działa tylko w gotowym pokoju (`SleepingRoom`).
- Kładzenie się i wstawanie: `CharacterSleeper` prowadzi biodra, klipy z `Animations/Mixamo` dają tylko pozę (stany `Sleep...` w Animatorze). Wstawanie to `Lying Down` puszczone od tyłu.
- Budowa pokoju: rozbij graty, potem widok bazy, `Main building`, pokój, wybór, Build. Anulowanie oddaje koszt za niezbudowaną część, rozbiórka połowę ze wszystkich poziomów.
- Ambulatorium: ludzie w bazie odzyskują 30 zdrowia na minutę (`HealingRoom` na prefabie).
- Modele mebli: `BlenderSources/rooms.py`.
- Ulepszenie domu: `Main building`, `House`. Poziom 1 `HouseFortified` (30 drewna, 20 złomu, 700 punktów): 6 zabitych okien na parterze, 5 otwartych na piętrze, drzwi. Poziom 2 `HouseTower` (40 i 30, 900 punktów): wieża i drabina z prawego pokoju. Prefaby: `Prefab/StartingBase/House`, modele: `BlenderSources/house_up.py`.
- Stare okna i dach zostają w scenie, tylko się chowają: `ReplacesParts` na nowej części mówi, co zasłania. Po rozbiórce wracają.
- Skąd ludzie budują okna i wieżę: `BuildWorkSpots` na części (Stand Points).
- Drzwi: `HouseDoor` (Close After 4 s, Open Angle, dźwięki). Gracz otwiera E, ekipie otwierają się same.
- Drabina: `TowerLadder`, ruch postaci w `CharacterClimber` (klip `Climbing Ladder`, stan `Climb Ladder` w Animatorze, a dłonie i stopy skrypt dosuwa do szczebli). Tempo: stała ClimbSpeed w tym skrypcie. Postać zostawiona na wieży w dzień sama schodzi po 3 s.
- Zombie i dom: wnętrze ma na NavMesh obszar `House` (dwa obiekty `(people only)` pod `NavMesh`), a zombie mają go wyłączony (`HouseArea`). Gdy cel jest w środku, stoją pod ścianą i nie biją. Po zmianie tych obiektów trzeba kliknąć Bake na `NavMesh`.
- Młotek: `CharacterBuilder`, pola Hammer Position, Hammer Rotation i Wrist Turn (obrót nadgarstka w zamachu).
- Dom startuje niezbudowany (Start State = Empty, bez budynku). Do testów gotowy dom z wieżą: `Room slots` / `House`, `BaseSlotPoint`, Start State = Active, Start Building Definition = `HouseTower`.
- Nocna warta: `NightWatch` (obok `CommunitySleep`). Watch From / Watch To (19-6), Nap Chance (0,65), Nap Hours (3,5-4,5). Zawsze jedna osoba, wybiera się sama: najpierw ten, kto najdawniej wartował, w razie potrzeby kogoś budzi. Gracz o tym nie decyduje. Gdy przejmie wartownika, idzie ktoś inny.
- Wartownik: `CharacterGuard` (stoi z bronią, chodzi, siada na krześle, strzela do zombie do 28 m). Stany w Animatorze: `Watch Sit Down`, `Watch Sit`, `Watch Stand Up`. Animacje `Male Sitting Pose` i `Scared` są jeszcze wolne.
- Na wieży amunicja nie schodzi z ekwipunku, ale trzeba przeładowywać (wartownik i gracz). Zapasowego karabinu na wieży nie ma. Na wartę idą najpierw ludzie z bronią palną, a gdy nikt jej nie ma, ktoś stoi bez broni i tylko patrzy. Siadając, wartownik opiera własną broń obok krzesła.
- Rzeczy na wieży: prefab `House/Tower_Things`, modele `BlenderSources/tower_things.py`.
- Zombie, które widzą albo słyszą kogoś na wieży, stają na podwórku ok. 11 m od niej, bo pod ścianą wartownik ich nie widzi.
- Strzelanie z wieży: wartownik podchodzi pod samą balustradę od strony celu, punkty `Fire ...` w prefabie `House/Tower_Things` (pole Fire Points w `WatchPost`). Wybiera ten, z którego na linii broni jest najbliżej za balustradę. Strzela dopiero, gdy lufa ma czystą drogę do celu (`IsMuzzleClear` w `CharacterCoreWatch`), a po 0,7 s z zasłoniętą lufą szuka innego miejsca. `Stand ...` to miejsca do zwykłego stania.
- Z pistoletem wartownik radzi sobie wolniej: krótka lufa, a powyżej 25 m słaba celność.
- Pasek HP nad zombie jest wyłączony (życie działa dalej): obiekt `HealthBarUI` w prefabie `Zombie`. Żeby wrócił, wystarczy go zaznaczyć.
- Wydajność (zmierzone 2026-12-29, kadr 1080p, RX 5700 XT): dzień ok. 5 ms, noc ok. 10-11 ms. Prawie cała różnica to cienie świec, ok. 0,5 ms za każdą. `NightLight`, pole Skip When Unseen: świeca, której światła kamera nie widzi, nie jest liczona (piętro 11,3 -> 7,9 ms, salon 10,6 -> 9,1). Na podwórku prawie bez zysku, bo przez okna widać wszystkie 8.
- Wydajność, sprawdzone: GPU Resident Drawer spowalnia noc, nie włączać. Occlusion culling nie jest wypieczony (dałby w domu najwyżej ok. 1,3 ms, a dach i okna zmieniają się w grze). Inne koszty w każdej klatce: SSAO 1,1-1,5 ms, rozmycie tła pod paskami HUD 0,5-0,8 ms.
- Cienie w jednym kawałku: `MergedShadows` (obiekt `Merged shadows` w scenie i na prefabach domu i pokoi). Rzecz z kilkoma materiałami rzuca cień jako jeden niewidoczny model, wygląd bez zmian. Noc na podwórku 9,9 -> 8,5 ms, piętro razem ze świecami 11,3 -> 7,2. Po dodaniu nowych mebli, pokoi albo świec: menu `Tools > Merged Shadows > Refresh` i zapisać scenę. Bez tego wszystko działa, tylko nowe rzeczy rysują cień po staremu. Po zmianie modelu w Blenderze też kliknąć Refresh, inaczej cień zostanie stary.
- Wydajność, dalej (zmienia trochę wygląd): twarde cienie świec zamiast miękkich 0,6-1,4 ms, zwykłe tło pasków HUD zamiast rozmycia 0,5-0,8 ms.
- **Od tego zacząć następną sesję:** kuchnia (najpierw dopytać Rafała, jak ma działać).
- Na później: zadania rozdziału 1 (budowa płotu, wzmocnienie okien, naprawa dachu), widok z góry, magazyn na materiały.

---

# Walka wręcz (główna walka w grze)
Broń palna to luksus, AK47 i snajperka to rarytas. Na co dzień siekiera, nóż i miecz.

**Etapy**
- 0 (zrobiony): farmer w `3Dmodels/Characters/Farmer`, jeszcze niepodpięty do gry. Przed użyciem: opuścić o ok. 8 cm i sprawdzić, czy broń na plecach nie wchodzi w plecak.
- 1 (zrobiony): siekiera, seria 3 ciosów, mocny cios, reakcje zombie, krew, dźwięk.
- 2 (w trakcie): zrobione kondycja (`CharacterStamina`, koszt ciosu: Stamina Cost w broni), blok z idealnym momentem, groźniejsze zombie i ogłuszenie gracza. Zostaje unik (Spacja).
- Podniesiona broń zakłada się od razu, gdy jej miejsce (palna albo biała) jest puste (`InteractableActionPickUpStack`).
- 3: umiejętności Axe, Knife, Sword i odcinanie kończyn. `zombo.fbx` ma już animacje czołgania (`Crawl`, `Running_Crawl`).
- 4 (w trakcie): zrobione kucanie na C, skradanie i ciche zabójstwa. Zombie mają wzrok i słuch. Zostaje seria ciosów nożem.
- 5: miecz.
- 6: ludzie z osady walczą tak samo, broń palna i naboje rzadkie i głośne.

**Jak to działa**
- Klik to szybki cios, kolejne kliki łączą się w serię. Przytrzymanie (0.22 s) to mocny cios, trafia do 3 wrogów i odpycha.
- Liczby: `ScriptableObjects/Weapons/M_WeaponBasicAxe`, pola Combo i Heavy Attack (obrażenia, zasięg, ogłuszenie, odepchnięcie, tempo).
- Wyłącznik krwi i głośność: `ScriptableObjects/Combat/MeleeEffects` (nóż: `KnifeEffects`), pole Show Blood.
- Blok: prawy przycisk z bronią białą w ręce, tylko z przodu, zjada kondycję. Bez kondycji pęka i ogłusza gracza. Wciśnięty do 0.28 s przed ciosem ogłusza zombie na 2.2 s, a ciosy w ogłuszonego biją podwójnie. Liczby: broń, pole Block (Parry Window, Parry Stun, Counter Damage).
- Zombie: `ScriptableObjects/Zombies/BasicZombie`, lista Attacks (zamach, dwa ciosy, rzut z pchnięciem), Attack Pause, Chase Speed, Detect Radius, Lose Radius. Pusta lista = stary atak.
- Głos zombie: prefab `Zombie`, Audio Source > Max Distance (18 m) i `ZombieSoundManager` (przerwy, głośność).
- Nowe modele zombie: `Prefab/Zombies` (Ripped, Patient, Butcher, Burned), warianty prefabu `Zombie`: skrypty i liczby dziedziczą, zmieniony jest tylko wygląd i hitboxy. Modele i tekstury: `3Dmodels/Characters/Zombies`. Pliki robocze i skrypty Blendera: `D:/UNITY/_zombie_work`. Ciała i kości bazowe: Human Base Meshes z blender.org (CC0).
- Ruchomy zamek AK47: `WeaponBolt` na prefabie `WeaponAK47` (część `Tiro`, cofnięcie 7 cm, czasy ruchu). Inna broń: dodaj `WeaponBolt`, wskaż ruchomą część i wpisz go w `Weapon` > Bolt. Glock ma osobny `slide` i `mag`, AK magazynek `Cargador`.
- HUD w grze: `Prefab/UI/PlayerHudUI` (paski, sloty broni, skróty). Białe ikonki: `Textures/HUD`, każda broń ma pole `Hud Icon` w swoim WeaponItemSO. Stary panel `SelectedCharacterUI` jest tylko wyłączony (`Show Panel`).
- Ekwipunek (I) i powiadomienia: białe ikonki z pola `Hud Icon`, które ma teraz każdy przedmiot (ItemDefinitionSO). Puste = pokazuje się zwykła ikona (`Icon`, stare zdjęcia zostały). Nowe ikonki: `Textures/HUD/Item_*`. Sloty: `Prefab/UI/Inventory`, powiadomienie: `Prefab/UI/ItemNotificationEntry`, okna: `Canvas/InventoryUI` w scenach `StartingBase` i `TestingTown`.
- Menu (B / N): każdy surowiec ma pola `Icon` i `Color` w swoim ResourceTypeSO, ikonki są w `Textures/HUD`. Zakładka Community jest na razie wyszarzona, Raids to eksploracja. Zmiana postaci to cięcie kamery z krótkim ściemnieniem (`ScreenFadeUI`).
- Scena wyboru postaci: `Prefab/SelectCharacterStage/CharacterStageCabin` (chata, ognisko, światła). Pozy: `ScriptableObjects/PreviewPoses`, postać wybiera swoją w polu `Preview Pose` w CharacterSO (puste = zwykłe stanie). `StageAtmosphere` na czas menu wyłącza słońce i mgłę mapy. Stare ściany sceny są tylko wyłączone. Model źródłowy: `D:/UNITY/_stage_work`.
- Zeke2: `Prefab/CharacterZeke2` (wariant `CharacterZeke_NoAxe`, ten sam szkielet i awatar), model i tekstura w `3Dmodels/Characters/Zeke2`, dane w `ScriptableObjects/Characters/CharacterZeke2`. Pliki Blendera i skrypty: `D:/UNITY/_zeke2_work`. Nowa postać musi być wpisana też w swoim prefabie (`CharacterCore` > `Character SO`).
- Ashley, Conor, Eren: zrobione tak samo jak Zeke2 (`Prefab/Character*`, `3Dmodels/Characters/*`, `ScriptableObjects/Characters/*`), startują w `StartingBase` (`CommunityManager` > `Other Starting Characters`). Pozy w menu: `Pose_KnifeHip`, `Pose_AxeLowered`, `Pose_AxeHold` (stara `Pose_AxeReady` została). Statystyki na razie takie same jak Zeke. Menu ma 9 miejsc, zajęte 7. Pliki Blendera i skrypty: `D:/UNITY/_postacie_work` (`bash all.sh`).
- Aktualny wygląd całej czwórki (Zeke2, Ashley, Conor, Eren): skrypty w `D:/UNITY/_styl_work` (`bash all.sh`), ok. 60 tys. trójkątów na postać. Styl własny, wzorowany na `Adventure Character`, bez jego plików; zdjęcia tylko jako pomysł. Poprzednia wersja: `D:/UNITY/_styl_work/stare_wersje`. Ashley (28.12.2026): czarna kurtka z bordowymi wstawkami i bojówki wg `_zdjecia_postaci/Low-Poly Survivor in Abandoned Town.png`, materiał z dużych trójkątów (`facet` w `paint.py`), ok. 84 tys. trójkątów. Starsze wersje: `D:/UNITY/_styl_work/ashley_tshirt` i `ashley_przed`.
- Kucanie: `DirectPlayerController`, pola Crouch Speed (1.6), Crouch Aim Speed (1.2), Noise Time. Klawisz: akcja `Crouch` w `Settings/Input/InputActions`. Animacje: `Animations/Mixamo/Crouch`, stan `Crouch` w Animatorze (osobno z bronią palną i bez), warstwa `CrouchArms`. Karabin w kucki trzyma warstwa `RifleCarry`, tak samo jak w staniu. Po zmianie prędkości zmień w tej samej proporcji Time Scale chodów w tym stanie.
- Wzrok i słuch zombie: `ZombieAiSenses.cs`. Widzi tylko przed sobą (130 stopni, 13 m) i nie przez ściany, słyszy dookoła. Hałas idzie sprawdzić (`Investigate`): do kroków idzie, do strzału biegnie, na miejscu się rozgląda i wraca do włóczenia. Gdy 5 s nie widzi i nie słyszy celu, gubi go. Liczby: `ScriptableObjects/Zombies/BasicZombie`, sekcja Senses, Detect Radius i Lose Sight Time.
- Hałas (z ilu metrów słychać): gracz w `DirectPlayerController`, sekcja Noise (sprint 18, bieg 8, ciosy 6, chód i kucanie 0). Strzał: broń, pole Noise Radius (Glock 30, M4 40, AK 45, Barrett 60). Nowe źródło hałasu: `Noise.Make(miejsce, promień, sprawca)`.
- Skradanie: kucającego wróg widzi tylko z przodu i z 40% zwykłej odległości (`AiTarget.CanBeNoticedBy`). Strzał albo cios zdradza na 1.5 s.
- Ciche zabójstwo: w kucki, z bronią białą, za plecami wroga, który nie goni gracza: lewy przycisk. Zabija zawsze, zombie i ludzi. Liczby: broń, pole Stealth (stan animacji, moment trafienia, odległość). Nowa broń biała ma domyślnie ruch siekiery. Skrypty: `PlayerStealthKill`, `IStealthVictim`.
- Trafienie kulą: `BulletHitReaction` na prefabach zombie i postaci: krew i szarpnięcie trafionej części ciała. Zombie zwalnia, po mocniejszych trafieniach staje na chwilę, goni strzelca i pada w stronę lotu kuli (`ZombieAi.TakeBulletHit`).
- Zombie przerywa budowanie, gdy trafi gracza.
- Skrypty: `Scripts/Combat`, reakcja zombie w `ZombieAi.TakeMeleeHit`. Broń z pustym Combo (nóż) bije po staremu, rozbijanie mebli pod E i walka AI też.

---

## Pięści i kopniaki (pomysł Rafała, 2026-12-31, zbudowane)

- Decyzje Rafała: ciosy odblokowują się stopniowo z umiejętnością Fighting, najlepsze na 10. poziomie. Kopniak ma osobny klawisz i działa też z bronią w ręce. Zombie może się przewrócić i leżącego można dobić. Na razie bije się tak tylko grana postać; ludzie z bazy dostaną to w następnym kroku, jeśli system się spodoba.
- Sterowanie: puste ręce i LPM = seria, przytrzymany LPM = mocny cios, V = kopniak (akcja `Kick`), PPM = słaby blok gołymi rękami (od 6. poziomu lepszy i z idealnym blokiem).
- Poziomy: 1 prosty, sierp i kopniak z przodu; 2 cios w brzuch; 3 łokieć; 4 kopniak z półobrotu; 5 podbródkowy; 6 kopniak w głowę; 7 ciężkie zamachy; 8 seria czterech ciosów; 9 seria zakończona kopniakiem; 10 kopniaki z obrotu i długie serie. Przy awansie wyskakuje napis z nowym ciosem.
- Wszystkie liczby, serie i poziomy są w `Resources/UnarmedStyle`. Czasy ciosów są w sekundach klipu. Klipy: `Animations/Mixamo/Fists`, stany `Fist ...` w Animatorze.
- `PlayerUnarmedCombat` dziedziczy po `PlayerMeleeCombat` (siekiera). `StrikeReach` dociąga pięść, łokieć lub stopę do głowy wroga, `HitRecoil` odrzuca głowę trafionego. Postać sama podchodzi na dobrą odległość.
- Przewracanie: `ZombieAiKnockdown`, wstaje tak samo jak śpiący. Leżący ginie od jednego ciosu wręcz.
- Kopniak z przodu celowo idzie w klatkę piersiową i odpycha.
- Niezależny agent ocenił wygląd na 6,5/10 (przed poprawkami 5,5). Potem poprawione, ale już nieocenione przez agenta: siekiera w czasie kopniaka, zasięg łokcia, szybsza reakcja na kopniak z półobrotu. Do dopieszczenia: podbródkowe, miękki upadek zombie.
- Klipy na później (w `MixamoPaczki/fightanim`, nie w projekcie): Throwing, Picking Up, Shooting Gun.

### Chodzenie w bloku (2026-12-31)

- W bloku (pięści i broń biała) nogi mają osobny chód w każdą stronę: stan `Guard Walk` w Animatorze, klipy `Animations/Mixamo/Guard` z Pro Melee Axe Pack. Ręce i głowa są zwrócone prosto na wroga, pilnuje tego `GuardBody` (animacje bloku są nagrane bokiem, stąd stałe `FistsTurn` i `WeaponTurn`).
- Time Scale klipów jest policzony dla 2 m/s (`Aim Move Speed` w `DirectPlayerController`). Po zmianie tej prędkości zmień je w tej samej proporcji.
- Na skos idzie chód z sąsiedniej strony z biodrami obróconymi o 45 stopni, bo mieszanie dwóch chodów dreptało w miejscu.

### Scena do testowania walki (`Scenes/TestingFights`, 2026-12-31)

- Mały plac, 10 losowych ludzi z Fighting od 1 do 10, każdy z siekierą i AK. Zombie widzą tylko graną postać. Zawsze dzień.
- T = zombie, Y = 5 zombie, U = usuń zombie i ciała, Z / X = zmiana postaci, H = leczenie, F5 = nowi ludzie (tylko w edytorze). Po śmierci przychodzi nowa osoba z tym samym poziomem.
- Wszystko robi `Scripts/Testing/FightTestArena`. Sceny nie ma w Build Settings, nie da się w niej zapisać gry, menu N i pauza są wyłączone.

# Animacje z Mixamo
- Pobrane paczki (ZIP) leza poza projektem: `D:\UNITY\MixamoPaczki`. Do `Assets/Animations/Mixamo` trafia tylko to, czego uzywamy.
- Etap 1 (zrobiony): sprint na Shift. Predkosci: `DirectControl`, pola Run Speed (4.2) i Sprint Speed (6). Stan `Player Run` w Animatorze (bieg i sprint, z karabinem i bez) wlacza tylko gracz, AI nie.
- Sprint zużywa kondycję: `CharacterStamina`, sekcja Sprint (12 na sekundę, start od 15). Gdy się skończy, postać wraca do biegu, a Shift trzeba puścić i wcisnąć znowu. Tempo animacji sprintu (Time Scale w `Player Run`): 1.02, z karabinem 0.83, dobrane do 6 m/s. Po zmianie Sprint Speed zmień je w tej samej proporcji.
- Na start gra się Conorem (`CommunityManager`: Starting Character SO), a do ekipy są Dina i SWAT: Max Other Characters = 2, liczone od góry listy. Sam Conor: odznacz Spawn Other Characters. Lista reszty została w `StartingBase`.
- Bieg gracza: `Slow Run`. Z karabinem miks: nogi `Slow Run`, tulow i rece z `rifle idle` (warstwa `RifleCarry`, maska `HumanoidAimMask`, sila: `Rifle Carry Weight`). `Rifle Run.fbx` jest teraz nieuzywany. W biegu bron jest opuszczona, chod zostaje przy celowaniu.
- Celowanie gora/dol: tulow, rece i glowa ida za celownikiem (Animation Rigging, `BodyAim`). Ustawienia: `CharacterAnimatorFacade`, sekcja Aim Up/Down. AI celuje jak dawniej.
- Rozgladanie: gdy gracz stoi, glowa lagodnie idzie za wzrokiem, a przy kamerze z przodu wraca do neutralnej. Ustawienia: `DirectControl`, sekcja Rozgladanie sie glowa.
- Nowe animacje z Mixamo bez ruchu postaci: w imporcie zaznaczyc Root Transform Position (Y) > Bake Into Pose, inaczej stopy zapadaja sie w ziemie. Biegi maja tez Offset -0.06.
- Pistolet (2026-12-30): schowany siedzi za paskiem na plecach (`PistolSocketBack` pod biodrami w prefabie postaci, głębokość osobna dla typów ciała). Stare miejsce na udzie `PistolSocketIdle` zostało w prefabach, ale nic go nie używa. Wyciąganie i chowanie to jeden klip `Drawing Gun`, chowanie leci od tyłu (stan `Pistol Draw`, warstwa `MeleeTopBody`). Tempo i moment chwytu: `CharacterAnimatorFacade`, sekcja Pistol Draw. Ludzie AI też tak wyciągają i chowają (`CharacterCorePistol`): broń od razu liczy się jako wyjęta, model przechodzi do dłoni w chwili chwytu, a strzelają dopiero po wyciągnięciu. Karabin dalej zza ramienia.
- Etap 2: karabin (chod i bieg we wszystkie strony, `Pro Rifle Pack`).
- Etap 3: siekiera. Ciosy zrobione (`Mixamo/Axe`), postawa i bieg z siekierą jeszcze nie.

## Ludzie walczą sami (zasady Rafała, 2026-12-31, zbudowane)

- Zasady: jeden zombie = topór albo nóż, bez strzelania. Grupa = strzelają. Gołe ręce tylko, gdy nie ma ani naładowanej broni, ani siekiery, ani noża. Wartownik na wieży tylko strzela.
- Najpierw liczą siły: ile zombie jest w pobliżu, a ilu ludzi obok. Bez szans uciekają do domu. Ranny (poniżej 35%) też, chyba że ktoś obok ma zombie przy sobie.
- Biją tymi samymi ciosami i blokiem co gracz. Poziom Fighting decyduje o bloku, seriach i o tym, z iloma się zmierzą.
- Kod: `Scripts/Fight/CharacterFighter*` (decyzje, bron, ruch), stan `Fight` w `CharacterAi`, `CharacterCoreFight`, `ZombieAiThreat`. Wszystkie liczby są na górze tych plików.
- `TestingFights`: L = ilu ludzi walczy samych, J = ich sprzęt, K = zombie ignorują gracza.
- Niezależny agent: zachowanie 5/10, wygląd 7/10 (przed poprawkami). Poprawione: blok po przejęciu walczącego, obrona w drodze na wieżę, strzelanie do grup w bazie, ranny pomaga koledze.
- Zostało: zmiana karabinu na topór trwa około sekundy, stopy trochę się ślizgają przy cofaniu w bloku i ucieczce, w długiej walce odchodzą dalej od swojego miejsca, a grupa 4 zombie za wieżą raz nie została ostrzelana (przyczyna nieznana).
