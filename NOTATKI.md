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
- Obiekt `Test Weapons` w `StartingBase`: siekiera, nóż, Glock, M4, AK47, Barrett i amunicja przed graczem, do sprawdzania animacji. Do usunięcia przed prawdziwą grą.

**Do zrobienia**
- Losowi ludzie tworzeni przez grę: losowy wygląd i imię, portret robiony w grze, zapis.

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
- Test: baza zaczyna z 10 jedzenia. Jedna puszka to 5 jednostek (`resourceUnits`).

**Do zrobienia**
- Nastrój: w grze nie ma go jeszcze wcale, posiłek na razie tylko leczy.
- Pierwszy raid, na który gracz idzie sam, potem raid w tle.

## Mapa na ścianie i raidy (pomysł Rafała, 2026-12-29)
Status: mapa z jednym punktem i wyborem osoby jest zrobiona. Samej wyprawy jeszcze nie ma: ekran ciemnieje i jest napis "To be continued".

**Ustalone**
- Na eksploracji się nie ginie. Osoba może wrócić ranna, bez łupu, a nawet bez swojej broni, ale zawsze żywa.
- Podczas wyprawy czas w bazie płynie normalnie. Droga też trwa kilka godzin gry.
- Na wyprawę idzie na razie jedna osoba.

**Zrobione**
- Tablica nad stolikiem w salonie: E otwiera mapę. Klik w punkt, wybór osoby, Send. E, F albo Esc zamyka. Skrypty: `Assets/Scripts/Expedition`.
- Nowy punkt: Create > ScriptableObjects > Map Location (wzór: `ScriptableObjects/MapLocations/AbandonedGoodsStore`), potem dopisać go w `ExpeditionMapUI`, pole Locations. Kreskowana linia od bazy jest wyłączona (decyzja Rafała), włącza ją pole Show Lines.
- Mapa pokazuje dużą okolicę, żeby zmieściło się wiele punktów. Narysowane miejsca pod przyszłe punkty: miasteczko ze szpitalem i kościołem, dwie wioski, stacja kolejowa, tartak, kamieniołom, obóz wojskowy, domek nad jeziorem, farmy.
- Droga do sklepu ma 2 godziny (Travel Hours), na razie tylko do pokazania. Napis "Not visited" jest na stałe, bo nie ma jeszcze wypraw.

**Pomysł Rafała**
- Mapa na ścianie obok centrum dowodzenia. Na początku zaznaczona jest tylko nasza baza, od niej idą kreskowane linie do punktów (na start 2, np. opuszczony sklep).
- Eksploracja: wysyłamy kogoś, a on działa sam, jak w Fallout Shelter. Trwa 2-3 godziny gry (do ustalenia), wraca z łupem, czasem ranny.
- Wyprawa do punktu: klikamy miejsce, wybieramy, kto idzie, i gramy. Krótka scenka wyjścia z bazy i wejścia do nowego miejsca, w tym czasie ładuje się scena.
- Później może być kilka różnych map.
- Na później: na eksploracji można się z kimś zaprzyjaźnić.

**Propozycje Claude'a (do potwierdzenia)**
- Eksploracja odkrywa nowe punkty na mapie, a do punktów gracz idzie sam.
- 1 godzina gry to 25 sekund, więc eksploracja 6-8 godzin (2,5-3,5 minuty) zamiast 2-3 godzin (ok. minuty).
- Baza zostaje w pamięci, a miejsce wyprawy doczytuje się obok niej, żeby nic nie przepadło bez systemu zapisu.
- Kolejność: 1. mapa i eksploracja, 2. wyprawa do sklepu bez scenki, 3. scenki.

## Opuszczony sklep (scena `Scenes/AbandonedStore`, 2026-12-29)
Status: sama scena gotowa i grywalna osobno. **Następny krok:** wejście z mapy (Send), czas drogi i powrót z łupem do bazy.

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
- `TEST axe` na drodze przy starcie jest tylko do testów, usunąć po podłączeniu mapy.
- Modele: `BlenderSources/abandoned_store.py`, kolory wspólne z bazą. Scena powstała ze skryptu, ale teraz poprawia się ją normalnie w edytorze.
- W tej scenie wyłączone są menu bazy i postaci, posiłki, sen i warta.

## Zapis gry i menu główne (2026-12-30)

- Scena startowa: `Scenes/MainMenu` (Continue, New Game, Load Game, Quit). 5 slotów. Nowa gra od razu zajmuje slot, dalej zapisuje się ręcznie: Esc w grze > Save Game. Automatycznego zapisu w trakcie gry nie ma.
- Esc = pauza (`Prefab/UI/Menu/PauseMenuUI`), czas stoi. Gdy otwarty jest plecak albo mapa, Esc zamyka najpierw je.
- Zapisane: dzień i godzina, ludzie (miejsce, zdrowie, głód, kondycja, umiejętności, broń z nabojami, plecak), surowce, budynki i budowy w trakcie, rozbite meble, przedmioty na ziemi, zombie. Każda scena osobno, więc stan bazy zostaje, gdy zapisuje się w innej scenie.
- Po wczytaniu liczy się od nowa: kto śpi i kto ma wartę, pościg zombie, zajęcie ludzi. Śpiący stoi przy łóżku.
- Nie da się zapisać na drabinie i po śmierci gracza.
- Pliki: `%userprofile%/AppData/LocalLow/DefaultCompany/ZombieDefendURP/Saves/slotN.json`. Obok kopia `.bak`, czytana, gdy główny plik jest zepsuty.
- Skrypty: `Scripts/Save` (`GameSave` = nowa gra, zapis, wczytanie), `Scripts/UI/Menu`.
- Nowa rzecz w scenie z istniejącym skryptem (mebel, przedmiot, zombie): wystarczy zapisać scenę, `SceneSaveState` dopisze ją sam. Nowy rodzaj rzeczy do zapamiętania: skrypt musi mieć `ISceneState`. Nowa scena gry: dodać obiekt ze `SceneSaveState`, prefab `PauseMenuUI` i wpisać scenę w Build Profiles.
- Nowy przedmiot, postać, surowiec albo budynek trafia do `Resources/GameCatalog` sam.
- Następny krok: przejście między sceną bazy i sklepu (wysłanie osoby z mapy). Danych jest na to miejsce, ale samego przenoszenia ludzi jeszcze nie ma.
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
- Animacja wyciągania pistoletu z kabury.

## Znane błędy do naprawy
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
- DO TESTÓW: baza startuje z zapasem (Wood 200, Scrap 200 itd.). Przed prawdziwą grą wyzerować w scenie: obiekt z `Resource Manager`, pole Init Resource Data.
- Budowa na punkty: po Repair staje rusztowanie, a gracz podchodzi i klika E raz. Drugie E, ruch, atak, celowanie albo menu przerywa, a postęp zostaje. Uderzenie co 2 s, poziom Building 1 = 10 punktów, każdy następny +2. Build Points = 0 w budynku oznacza po staremu, na czas.
- Ustawienia budowania na prefabie postaci: `CharacterBuilder` (tempo, punkty, młotek, iskry, dźwięk) i `CharacterSkills` (poziomy). Skrypty: `Assets/Scripts/Building`. Pasek: `Prefab/UI/BuildProgressUI`.
- Animacja młotka i model: paczka Human Crafting Animations FREE (Kevin Iglesias, Asset Store), użyte pliki w `Assets/Animations/Crafting`. Dźwięk `build_hammer.wav` zrobiony w skrypcie.
- Ludzie w osadzie: `CommunityManager`, pole Other Starting Characters (teraz Dina Fritz i SWAT Operator, bez broni). Chodzą w promieniu Base Radius (13) z `BaseManager`.
- DO TESTÓW WALKI: `CommunityManager`, pole Spawn Other Characters włącza ludzi, a obiekt `TEST Zombies` (teraz wyłączony) ma 8 zombie.
- Dzień i noc: obiekt `DayNightManager` w StartingBase. Day Minutes i Night Minutes to długość w prawdziwych minutach (teraz 5 i 5), Start Hour to godzina startu (8). Dzień 6:00-18:00, noc 18:00-6:00.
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
- Do testów dom startuje od razu na poziomie 2: `Room slots` / `House`, `BaseSlotPoint`, Start State = Active, Start Building Definition = `HouseTower`. Powrót do normalnej gry: Empty i None.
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
- Menu (B / N): każdy surowiec ma pola `Icon` i `Color` w swoim ResourceTypeSO, ikonki są w `Textures/HUD`. Zakładki Community i Raids są na razie wyszarzone. Zmiana postaci to cięcie kamery z krótkim ściemnieniem (`ScreenFadeUI`).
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

# Animacje z Mixamo
- Pobrane paczki (ZIP) leza poza projektem: `D:\UNITY\MixamoPaczki`. Do `Assets/Animations/Mixamo` trafia tylko to, czego uzywamy.
- Etap 1 (zrobiony): sprint na Shift. Predkosci: `DirectControl`, pola Run Speed (4.2) i Sprint Speed (6). Stan `Player Run` w Animatorze (bieg i sprint, z karabinem i bez) wlacza tylko gracz, AI nie.
- Sprint zużywa kondycję: `CharacterStamina`, sekcja Sprint (12 na sekundę, start od 15). Gdy się skończy, postać wraca do biegu, a Shift trzeba puścić i wcisnąć znowu. Tempo animacji sprintu (Time Scale w `Player Run`): 1.02, z karabinem 0.83, dobrane do 6 m/s. Po zmianie Sprint Speed zmień je w tej samej proporcji.
- Na start gra się Conorem (`CommunityManager`: Starting Character SO), a do ekipy są Dina i SWAT: Max Other Characters = 2, liczone od góry listy. Sam Conor: odznacz Spawn Other Characters. Lista reszty została w `StartingBase`.
- Bieg gracza: `Slow Run`. Z karabinem miks: nogi `Slow Run`, tulow i rece z `rifle idle` (warstwa `RifleCarry`, maska `HumanoidAimMask`, sila: `Rifle Carry Weight`). `Rifle Run.fbx` jest teraz nieuzywany. W biegu bron jest opuszczona, chod zostaje przy celowaniu.
- Celowanie gora/dol: tulow, rece i glowa ida za celownikiem (Animation Rigging, `BodyAim`). Ustawienia: `CharacterAnimatorFacade`, sekcja Aim Up/Down. AI celuje jak dawniej.
- Rozgladanie: gdy gracz stoi, glowa lagodnie idzie za wzrokiem, a przy kamerze z przodu wraca do neutralnej. Ustawienia: `DirectControl`, sekcja Rozgladanie sie glowa.
- Nowe animacje z Mixamo bez ruchu postaci: w imporcie zaznaczyc Root Transform Position (Y) > Bake Into Pose, inaczej stopy zapadaja sie w ziemie. Biegi maja tez Offset -0.06.
- Etap 2: karabin (chod i bieg we wszystkie strony, `Pro Rifle Pack`).
- Etap 3: siekiera. Ciosy zrobione (`Mixamo/Axe`), postawa i bieg z siekierą jeszcze nie.
