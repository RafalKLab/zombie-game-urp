using UnityEngine;
using UnityEngine.AI;

public class ItemDropHandler : MonoBehaviour
{
    [SerializeField] private DroppedItemStack pickableInteractableItemStackPrefab;

    public static ItemDropHandler Instance;

    private void Awake()
    {
        Instance = this;
    }

    public void DropItem(ItemStack stack, CharacterCore characterCore)
    {
        if (stack == null) return;
        if (characterCore == null) return;
        if (characterCore.inventory == null) return;
        if (pickableInteractableItemStackPrefab == null) return;

        bool success = characterCore.inventory.RemoveStack(stack);
        if (!success) return;

        PutInFront(stack, characterCore.transform);
    }

    /// <summary>Kladzie przedmiot na ziemi przed postacia.</summary>
    public void PutInFront(ItemStack stack, Transform characterTransform)
    {
        if (pickableInteractableItemStackPrefab == null) return;

        // przy scianie przedmiot laduje blizej, zeby nie wypadl na druga strone
        Vector3 spawnPosition = characterTransform.position + characterTransform.forward * 0.5f;
        if (NavMesh.Raycast(characterTransform.position, spawnPosition, out NavMeshHit edge, NavMesh.AllAreas))
            spawnPosition = edge.position;
        spawnPosition += Vector3.up * 0.01f;

        Quaternion spawnRotation = Quaternion.Euler(0f, characterTransform.eulerAngles.y, 0f);

        DroppedItemStack worldItem =
            Instantiate(pickableInteractableItemStackPrefab, spawnPosition, spawnRotation);

        worldItem.Init(stack);
    }

    /// <summary>Kladzie na ziemi przedmiot, ktory nie zmiescil sie w ekwipunku.</summary>
    public void SpawnStack(ItemStack stack, Vector3 position) => SpawnStack(stack, position, Quaternion.identity);

    /// <summary>Null, gdy nie bylo czego polozyc.</summary>
    public DroppedItemStack SpawnStack(ItemStack stack, Vector3 position, Quaternion rotation)
    {
        if (stack == null || stack.amount <= 0) return null;
        if (pickableInteractableItemStackPrefab == null) return null;

        DroppedItemStack item = Instantiate(pickableInteractableItemStackPrefab, position, rotation);
        item.Init(stack);
        return item;
    }
}
