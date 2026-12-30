using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Jeden na scene gry. Zna wszystkie rzeczy, ktore moga sie w niej zmienic, i zamienia je na dane zapisu.
/// Lista uzupelnia sie sama przy zapisaniu sceny w edytorze.
/// </summary>
public class SceneSaveState : MonoBehaviour
{
    [Serializable]
    public struct Entry
    {
        public string id;
        public GameObject target;
    }

    [Tooltip("Nazwa miejsca na liscie zapisow.")]
    [SerializeField] private string placeName = "Base";
    [Tooltip("Wypelnia sie sama przy zapisaniu sceny.")]
    [SerializeField] private List<Entry> entries = new();

    public string PlaceName => placeName;
    public IReadOnlyList<Entry> Entries => entries;

    private void Awake()
    {
        // wpis zostal, a rzecz nie ma juz czego pamietac: bez tego uchodzilaby za zuzyta i znikala
        entries.RemoveAll(entry => entry.target != null && entry.target.GetComponent<ISceneState>() == null);
    }

    private IEnumerator Start()
    {
        // nowa gra zajmuje slot od razu, ale dopiero gdy wszyscy juz stoja na swoich miejscach
        while (GameSave.IsFirstSavePending)
        {
            yield return null;
            GameSave.TryFirstSave();
        }
    }

    private void Update() => GameSave.PlaySeconds += Time.deltaTime;

    public SceneData Capture()
    {
        var data = new SceneData { scene = gameObject.scene.name, day = DayNightManager.Instance.CurrentDay };

        ResourceManager resources = FindFirstObjectByType<ResourceManager>();
        if (resources != null) data.resources = resources.Capture();
        BaseManager baseManager = FindFirstObjectByType<BaseManager>();
        if (baseManager != null) data.slots = baseManager.CaptureSlots();

        foreach (Entry entry in entries)
        {
            ObjectData state = CaptureObject(entry);
            if (state != null) data.objects.Add(state);
        }

        foreach (FallenPerson body in FindObjectsByType<FallenPerson>(FindObjectsSortMode.None)) data.bodies.Add(body.Capture());
        CaptureDroppedItems(data);
        return data;
    }

    private static ObjectData CaptureObject(Entry entry)
    {
        var data = new ObjectData { id = entry.id, gone = true };
        if (entry.target == null || IsInCommunity(entry.target)) return data;

        ISceneState[] parts = entry.target.GetComponents<ISceneState>();
        // bez skryptow = zuzyty i sam sie skasowal
        if (parts.All(part => part.IsGone)) return data;

        data.gone = false;
        // wylaczony w scenie nigdy sie nie obudzil, wiec nie ma czego pamietac
        if (!entry.target.activeInHierarchy) return null;

        for (int i = 0; i < parts.Length; i++)
        {
            string state = parts[i].SaveState();
            if (state != null) data.components.Add(new ComponentData { index = i, type = parts[i].GetType().Name, state = state });
        }
        return data.components.Count > 0 ? data : null;
    }

    // ktos obcy, kto dolaczyl do osady, jest juz zapisany miedzy ludzmi
    private static bool IsInCommunity(GameObject target) =>
        target.TryGetComponent(out PlayableCharacter person) && !string.IsNullOrEmpty(person.GetInstanceGuid());

    private void CaptureDroppedItems(SceneData data)
    {
        var placedInScene = new HashSet<GameObject>(entries.Select(entry => entry.target));
        foreach (DroppedItemStack item in FindObjectsByType<DroppedItemStack>(FindObjectsSortMode.None))
        {
            if (item.PickUp == null || item.PickUp.IsDepleted || placedInScene.Contains(item.PickUp.gameObject)) continue;

            data.droppedItems.Add(new DroppedItemData
            {
                stack = InventoryState.Capture(item.PickUp.Stack),
                position = item.transform.position,
                yaw = item.transform.eulerAngles.y,
            });
        }
    }

    /// <summary>Po Awake wszystkich obiektow, a przed ich Start. Ludzi ustawia potem CommunityManager.</summary>
    public void Restore(SceneData data)
    {
        ResourceManager resources = FindFirstObjectByType<ResourceManager>();
        if (resources != null) resources.Restore(data.resources);
        BaseManager baseManager = FindFirstObjectByType<BaseManager>();
        if (baseManager != null) baseManager.RestoreSlots(data.slots);

        var targets = new Dictionary<string, GameObject>();
        foreach (Entry entry in entries) targets[entry.id] = entry.target;
        foreach (ObjectData state in data.objects)
            if (targets.TryGetValue(state.id, out GameObject target) && target != null) RestoreObject(target, state);

        foreach (PersonData body in data.bodies) FallenPerson.Restore(body);
        foreach (DroppedItemData item in data.droppedItems)
        {
            ItemStack stack = InventoryState.Restore(item.stack);
            if (stack != null) ItemDropHandler.Instance.SpawnStack(stack, item.position, Quaternion.Euler(0f, item.yaw, 0f));
        }
    }

    private static void RestoreObject(GameObject target, ObjectData state)
    {
        if (state.gone)
        {
            // Destroy czeka do konca klatki, a wylaczony od razu nikomu nie przeszkadza
            target.SetActive(false);
            Destroy(target);
            return;
        }

        ISceneState[] parts = target.GetComponents<ISceneState>();
        foreach (ComponentData saved in state.components)
            if (saved.index < parts.Length && parts[saved.index].GetType().Name == saved.type) parts[saved.index].LoadState(saved.state);
    }

#if UNITY_EDITOR
    /// <summary>Zwraca true, gdy cos sie zmienilo.</summary>
    public bool SetEntries(List<Entry> newEntries)
    {
        if (entries.SequenceEqual(newEntries)) return false;

        entries = newEntries;
        return true;
    }
#endif
}
