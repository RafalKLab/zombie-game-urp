# Notatki projektowe

## Zasady pracy
- Nie usuwamy starych skryptów, scen ani mechanik.
- Najpierw sprawdzamy, czy da się wykorzystać istniejące skrypty. Jeśli nie, tworzymy nowe obok starych.

## Do zrobienia: nowe sterowanie postacią
Status (2026-12-26): WASD, mysz, bron pod 1/2/3, celowanie, strzelanie i sprint (Shift) sa zrobione. C i Spacja jeszcze NIE.

Skrypty: `Assets/Scripts/ThirdPerson/DirectPlayerController.cs` i `Assets/Scripts/Character/CharacterCoreDirectControl.cs`.
Powrot do starego sterowania w scenie: wylacz `DirectControl`, wlacz komponenty `MovementHandler` i `AttackHandler`.

Dotychczas postać chodziła po NavMeshu tam, gdzie kliknęło się myszką. W nowej wersji gry sterowanie będzie bezpośrednie:

| Klawisz | Akcja |
| --- | --- |
| W A S D | chodzenie |
| Myszka | obracanie |
| Shift | sprint |
| B | widok bazy z góry (Command center), działa z każdego miejsca. Zamyka B, Esc, E albo F |
| C | przysiad |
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
- C i Spacja w sterowaniu.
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
- Płot: 4 strony na systemie slotów (`BaseSlotPoint`, obiekt `Fence slots`). W widoku z góry klikasz stronę, potem Repair. Koszt i punkty budowy: `ScriptableObjects/BaseBuildings/Fence...`, pola Repair Cost (8 Wood + 8 Scrap) i Build Points (1000). Cancel oddaje koszt za niezbudowaną część. Płot pojawia się dopiero po wciśnięciu Play.
- Płot po odbudowie jest ze złomu (`SB_ScrapFence...`, `Fence..._Scrap`). Stary drewniany (`SB_FenceNew`, `Fence..._New`) zostaje w projekcie, można go wpiąć w `ScriptableObjects/BaseBuildings`.
- Zasoby bazy: `ResourceMaterials` to teraz drewno (Wood), złom ma osobny `ResourceScrap`.
- DO TESTÓW: baza startuje z zapasem (Wood 200, Scrap 200 itd.). Przed prawdziwą grą wyzerować w scenie: obiekt z `Resource Manager`, pole Init Resource Data.
- Budowa na punkty: po Repair staje rusztowanie, a gracz podchodzi i trzyma E. Uderzenie co 2 s, poziom Building 1 = 10 punktów, każdy następny +2. Build Points = 0 w budynku oznacza po staremu, na czas.
- Ustawienia budowania na prefabie postaci: `CharacterBuilder` (tempo, punkty, młotek, iskry, dźwięk) i `CharacterSkills` (poziomy). Skrypty: `Assets/Scripts/Building`. Pasek: `Prefab/UI/BuildProgressUI`.
- Animacja młotka i model: paczka Human Crafting Animations FREE (Kevin Iglesias, Asset Store), użyte pliki w `Assets/Animations/Crafting`. Dźwięk `build_hammer.wav` zrobiony w skrypcie.
- Ludzie w osadzie: `CommunityManager`, pole Other Starting Characters (teraz Dina Fritz i SWAT Operator, bez broni). Chodzą w promieniu Base Radius (13) z `BaseManager`.
- Dzień i noc: obiekt `DayNightManager` w StartingBase. Day Minutes i Night Minutes to długość w prawdziwych minutach (teraz 5 i 5), Start Hour to godzina startu (8). Dzień 6:00-18:00, noc 18:00-6:00.
- Jasność nocy: Night Brightness w `DayNightManager` (1 = teraz, 2 = jaśniej, 0.5 = ciemniej). Jak daleko widać: Night Preset, Fog End (45 m). Blade kolory i ciemne rogi: `Assets/Settings/NightProfile`. W menu i widoku bazy noc jest jaśniejsza.
- Świece: prefaby `SB_Candle` i `SB_CandleGroup` w `Prefab/StartingBase`. Skrypt `NightLight` sam zapala je około 18:30 i gasi rano. Nie stawiać na meblach do rozbicia, bo zawisną w powietrzu.
- Numer dnia (`CurrentDay`, od 1) rośnie o północy, wtedy leci zdarzenie `OnDayChanged`. Pod nie podepniemy później zasoby. Dzień i godzinę w menu pokazuje `DayClockUI`.
- Klawisze sterowania postacią są w `Assets/Settings/Input/InputActions`, mapa Character. Kod czyta je przez `GameInput.Instance.Character`, bez klawiszy wpisanych w skryptach. Po zmianie klawisza kliknij Save Asset.
- Ctrl przełącza lekki bieg (domyślny) i chód: `DirectPlayerController`, pola Run Speed i Walk Speed. Shift dalej sprintuje.
- C albo Tab otwiera menu postaci (w StartingBase też). Zostawiona postać przechodzi pod AI.
- Wolni ludzie sami idą budować: `BuildCrew` na obiekcie z `BaseManager` (najwyżej 3 na budowę), praca w `CharacterAiStateBuildHelper`. Gdy przyjdzie kucanie, C jest już zajęte przez menu.
- Rusztowanie blokuje przejście od razu po Repair, brama zostaje otwarta.
- Budowa, dalej: etap 3 czas w Command center.
- Brama jest na razie zawsze otwarta.
- Powiadomienia o przedmiotach: `ItemNotificationsUI` w Canvas, wyglad w prefabie `Prefab/UI/ItemNotificationEntry`. Nowe miejsce, ktore daje przedmiot, wola `ItemNotifications.Notify`.
- Rozbijanie: mebel rozpada sie na swoje deski (`BreakIntoPieces`). Model musi miec w imporcie wlaczone Read/Write, inaczej poleca tylko drzazgi. Wstrzasy, drzazgi i start dzwieku ustawia sie w `InteractableActionDemolish`.
- Następny krok: okna i dach tym samym systemem.
- Na później: zadania rozdziału 1 (budowa płotu, wzmocnienie okien, naprawa dachu), widok z góry, magazyn na materiały.

---

# Animacje z Mixamo
- Pobrane paczki (ZIP) leza poza projektem: `D:\UNITY\MixamoPaczki`. Do `Assets/Animations/Mixamo` trafia tylko to, czego uzywamy.
- Etap 1 (zrobiony): sprint na Shift. Predkosci: `DirectControl`, pola Run Speed (4.2) i Sprint Speed (6). Stan `Player Run` w Animatorze (bieg i sprint, z karabinem i bez) wlacza tylko gracz, AI nie.
- Bieg gracza: `Slow Run`. Z karabinem miks: nogi `Slow Run`, tulow i rece z `rifle idle` (warstwa `RifleCarry`, maska `HumanoidAimMask`, sila: `Rifle Carry Weight`). `Rifle Run.fbx` jest teraz nieuzywany. W biegu bron jest opuszczona, chod zostaje przy celowaniu.
- Celowanie gora/dol: tulow, rece i glowa ida za celownikiem (Animation Rigging, `BodyAim`). Ustawienia: `CharacterAnimatorFacade`, sekcja Aim Up/Down. AI celuje jak dawniej.
- Rozgladanie: gdy gracz stoi, glowa lagodnie idzie za wzrokiem, a przy kamerze z przodu wraca do neutralnej. Ustawienia: `DirectControl`, sekcja Rozgladanie sie glowa.
- Nowe animacje z Mixamo bez ruchu postaci: w imporcie zaznaczyc Root Transform Position (Y) > Bake Into Pose, inaczej stopy zapadaja sie w ziemie. Biegi maja tez Offset -0.06.
- Etap 2: karabin (chod i bieg we wszystkie strony, `Pro Rifle Pack`).
- Etap 3: siekiera (postawa, bieg, nowe ciosy, `Pro Melee Axe Pack`).
