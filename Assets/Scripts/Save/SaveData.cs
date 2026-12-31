using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Cala zapisana gra. Zwykle dane, bez odwolan do sceny: przedmioty i postacie sa zapisane jako id z GameCatalogSO.</summary>
[Serializable]
public class SaveData
{
    /// <summary>Podnies, gdy zmieni sie znaczenie zapisanych danych. Nowe pola nie wymagaja nowej wersji.</summary>
    public const int CurrentVersion = 1;

    public int version = CurrentVersion;
    [Tooltip("Inne w kazdej nowej grze.")]
    public string gameId;
    public string savedAt;
    [Tooltip("Slot gracza, do ktorego nalezy ta gra. -1 = nieznany.")]
    public int slot = -1;
    public float playSeconds;

    [Tooltip("Scena, w ktorej jest gracz.")]
    public string scene;
    public string placeName;
    public int day = 1;
    public float timeOfDay;

    [Tooltip("Wszyscy zywi ludzie ze wszystkich scen.")]
    public List<PersonData> people = new();
    [Tooltip("Stan kazdej sceny, w ktorej gracz juz byl.")]
    public List<SceneData> scenes = new();
    [Tooltip("Miejsca, z ktorych ktos wrocil zywy.")]
    public List<string> returnedFrom = new();
    [Tooltip("Napad przy sklepie: czy byl, jak sie skonczyl i kto to byl.")]
    public RobberyData robbery = new();
    [Tooltip("Kto szuka teraz surowcow i co ostatnio przyniesiono.")]
    public ExplorationData exploration = new();

    public SceneData FindScene(string sceneName) => scenes.Find(entry => entry.scene == sceneName);
}

[Serializable]
public class PersonData
{
    public string id;
    public string character;
    public string scene;
    public bool isPlayer;
    [Tooltip("Wlasnie przyszedl z innej sceny i stanie przy wejsciu, nie w zapisanym miejscu.")]
    public bool arriving;

    public Vector3 position;
    public float yaw;
    public bool onTower;
    [Tooltip("Cialo po strzale w glowe: lezy na plecach.")]
    public bool fellBack;
    [Tooltip("Cialo: animacja, w ktorej lezy. 0 = zapis sprzed tej liczby.")]
    public int lyingPose;

    public float health;
    public float stamina;
    public int missedMeals;
    public float hungerPenalty;
    [Tooltip("Ile godzin gry bez snu.")]
    public float hoursAwake;
    [Tooltip("Godzina gry (od poczatku), z ktorej jest ten zapis. -1 = nieznana.")]
    public float savedAtHours = -1f;

    public string story;
    [Tooltip("Dzien gry, w ktorym osoba dolaczyla do grupy.")]
    public int joinedDay = 1;
    [Tooltip("Ciezko ranna, jeszcze nie wyleczona.")]
    public bool wasHurt;
    [Tooltip("Godzina gry, o ktorej ostatnio nauczyla sie czegos z ran. -1 = nigdy.")]
    public float lastRecovery = -1f;

    public string rangedWeapon;
    public int rangedAmmo;
    public string meleeWeapon;
    public InventoryData inventory = new();
    public List<SkillData> skills = new();
}

[Serializable]
public class SkillData
{
    public string type;
    public int level;
    public int experience;
}

[Serializable]
public class InventoryData
{
    public List<StackData> normal = new();
    public List<StackData> huge = new();
}

[Serializable]
public class StackData
{
    public int slot;
    public string item;
    public int amount;
    [Tooltip("Naboje w magazynku broni. -1 = nieznane, bron jest pelna.")]
    public int magazineAmmo = -1;
}

[Serializable]
public class SceneData
{
    public string scene;
    [Tooltip("Dzien, w ktorym gracz widzial te scene ostatni raz. 0 = nieznany.")]
    public int day;
    [Tooltip("Ciala ludzi z osady i to, co przy sobie mieli.")]
    public List<PersonData> bodies = new();
    public List<ResourceData> resources = new();
    public List<BaseSlotSaveData> slots = new();
    public List<ObjectData> objects = new();
    public List<DroppedItemData> droppedItems = new();
}

[Serializable]
public class ResourceData
{
    public string resource;
    public int amount;
}

[Serializable]
public class BaseSlotSaveData
{
    public string slotId;
    public BaseSlotState state;
    public BaseSlotState stateBeforeConstruction;
    public string building;
    public string levelBeforeUpgrade;
    public float buildRemainingTime;
    public int requiredPoints;
    public int buildPoints;
    [Tooltip("Skrzynie i szafki w gotowym budynku.")]
    public List<InventoryData> storages = new();
    public bool rubbleRemoved;
    public List<int> finishedParts = new();
}

/// <summary>Rzecz stojaca w scenie: mebel, puszka, zombie. Bez wpisu = nic sie z nia nie stalo.</summary>
[Serializable]
public class ObjectData
{
    public string id;
    public bool gone;
    public List<ComponentData> components = new();
}

[Serializable]
public class ComponentData
{
    [Tooltip("Ktory to skrypt na obiekcie, bo ten sam moze byc na nim kilka razy.")]
    public int index;
    public string type;
    public string state;
}

[Serializable]
public class DroppedItemData
{
    public StackData stack;
    public Vector3 position;
    public float yaw;
}
