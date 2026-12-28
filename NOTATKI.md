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
- Płot: 4 strony na systemie slotów (`BaseSlotPoint`, obiekt `Fence slots`). W widoku z góry klikasz stronę, potem Repair. Koszt i punkty budowy: `ScriptableObjects/BaseBuildings/Fence...`, pola Repair Cost (8 Wood + 8 Scrap) i Build Points (1000). Cancel oddaje koszt za niezbudowaną część. Płot pojawia się dopiero po wciśnięciu Play.
- Płot po odbudowie jest ze złomu (`SB_ScrapFence...`, `Fence..._Scrap`). Stary drewniany (`SB_FenceNew`, `Fence..._New`) zostaje w projekcie, można go wpiąć w `ScriptableObjects/BaseBuildings`.
- Zasoby bazy: `ResourceMaterials` to teraz drewno (Wood), złom ma osobny `ResourceScrap`.
- DO TESTÓW: baza startuje z zapasem (Wood 200, Scrap 200 itd.). Przed prawdziwą grą wyzerować w scenie: obiekt z `Resource Manager`, pole Init Resource Data.
- Budowa na punkty: po Repair staje rusztowanie, a gracz podchodzi i trzyma E. Uderzenie co 2 s, poziom Building 1 = 10 punktów, każdy następny +2. Build Points = 0 w budynku oznacza po staremu, na czas.
- Ustawienia budowania na prefabie postaci: `CharacterBuilder` (tempo, punkty, młotek, iskry, dźwięk) i `CharacterSkills` (poziomy). Skrypty: `Assets/Scripts/Building`. Pasek: `Prefab/UI/BuildProgressUI`.
- Animacja młotka i model: paczka Human Crafting Animations FREE (Kevin Iglesias, Asset Store), użyte pliki w `Assets/Animations/Crafting`. Dźwięk `build_hammer.wav` zrobiony w skrypcie.
- Ludzie w osadzie: `CommunityManager`, pole Other Starting Characters (teraz Dina Fritz i SWAT Operator, bez broni). Chodzą w promieniu Base Radius (13) z `BaseManager`.
- DO TESTÓW WALKI: `CommunityManager`, pole Spawn Other Characters jest odznaczone (ludzi nie ma), a obiekt `TEST Zombies` ma 8 zombie. Potem zaznaczyć pole i wyłączyć obiekt.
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
- Następny krok: okna i dach tym samym systemem.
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
- Na start jest tylko Conor (`CommunityManager`: Starting Character SO, odznaczone Spawn Other Characters). Lista reszty została w `StartingBase`.
- Bieg gracza: `Slow Run`. Z karabinem miks: nogi `Slow Run`, tulow i rece z `rifle idle` (warstwa `RifleCarry`, maska `HumanoidAimMask`, sila: `Rifle Carry Weight`). `Rifle Run.fbx` jest teraz nieuzywany. W biegu bron jest opuszczona, chod zostaje przy celowaniu.
- Celowanie gora/dol: tulow, rece i glowa ida za celownikiem (Animation Rigging, `BodyAim`). Ustawienia: `CharacterAnimatorFacade`, sekcja Aim Up/Down. AI celuje jak dawniej.
- Rozgladanie: gdy gracz stoi, glowa lagodnie idzie za wzrokiem, a przy kamerze z przodu wraca do neutralnej. Ustawienia: `DirectControl`, sekcja Rozgladanie sie glowa.
- Nowe animacje z Mixamo bez ruchu postaci: w imporcie zaznaczyc Root Transform Position (Y) > Bake Into Pose, inaczej stopy zapadaja sie w ziemie. Biegi maja tez Offset -0.06.
- Etap 2: karabin (chod i bieg we wszystkie strony, `Pro Rifle Pack`).
- Etap 3: siekiera. Ciosy zrobione (`Mixamo/Axe`), postawa i bieg z siekierą jeszcze nie.
