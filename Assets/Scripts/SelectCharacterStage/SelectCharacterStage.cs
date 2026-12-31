using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class SelectCharacterStage : MonoBehaviour
{
    [Header("Stage Setup")]
    [SerializeField] private Transform characterPreviewContainer;
    [SerializeField] private CharacterPreviewSlot characterPreviewSlotPrefab;
    [SerializeField] private int maxPreviewSlots = 10;
    [SerializeField] private float slotSpacing = 1.5f;
    [SerializeField] private Vector3 basePosition = new Vector3(0f, 1.5f, 0f);

    [Header("Camera")]
    [SerializeField] private CinemachineCamera stageCinemachineCamera;
    [SerializeField] private Transform cameraLookTarget;
    [SerializeField] private LayerMask stageClickableMask;
    [SerializeField] private CinemachineBrain cinemachineBrain;
    [Tooltip("Moze byc puste, wtedy kamera przeskakuje bez sciemnienia.")]
    [SerializeField] private ScreenFadeUI screenFade;

    private const int ActiveCameraPriority = 1000;
    private const int InactiveCameraPriority = 0;

    private int currentSelectedNavigationIndex = -1;
    private bool selectCharacterStageIsActive = false;
    private CinemachineBlendDefinition cachedBlendDefinition;
    private Coroutine cutRoutine;
    private List<CharacterPreviewSlot> previewSlots = new List<CharacterPreviewSlot>();

    public bool IsActive => selectCharacterStageIsActive;

    /// <summary>Osoba, na ktora patrzy kamera. Moze byc pusta.</summary>
    public PlayableCharacter FocusedCharacter
    {
        get
        {
            CharacterPreviewSlot slot = FindSlotByNavigationIndex(currentSelectedNavigationIndex);
            return slot != null ? slot.GetAssignedPlayableCharacter() : null;
        }
    }

    private void Awake()
    {
        GenerateSlots();
        AssignNavigationIndexes();
    }

    private void Start()
    {
        SyncExistingCharactersToSlots();
        SubscribeToGameInputEvents();

        PrepareStageCamera();
    }

    private void PrepareStageCamera()
    {
        CharacterPreviewSlot cameraTargetSlot = GetInitialCameraTargetSlot();
        if (cameraTargetSlot != null)
        {
            FocusSlot(cameraTargetSlot);
        }

        stageCinemachineCamera.PreviousStateIsValid = false;
    }

    private void OnEnable()
    {
        SubscribeToCommunityManagerEvents();
    }

    private void OnDisable()
    {
        UnsubscribeFromCommunityManagerEvents();
    }

    private void SubscribeToGameInputEvents()
    {
        if (GameInput.Instance == null) return;

        GameInput.Instance.OnCycleNextCharacter += GameInput_OnCycleNextCharacter;
        GameInput.Instance.OnCyclePreviousCharacter += GameInput_OnCyclePreviousCharacter;
        GameInput.Instance.OnClickPreviewCharacter += GameInput_OnClickPreviewCharacter;
        GameInput.Instance.OnSelectCharacter += GameInput_OnSelectCharacter;
    }

    public void Show()
    {
        CutCamera();

        CharacterPreviewSlot camTarget = GetInitialCameraTargetSlot();
        if (camTarget != null)
        {
            FocusSlot(camTarget);
        }

        stageCinemachineCamera.Priority = ActiveCameraPriority;
        selectCharacterStageIsActive = true;
    }

    public void Hide()
    {
        // scena z postaciami stoi wysoko nad mapa, wiec powrot bez przelotu
        if (selectCharacterStageIsActive) CutCamera();

        stageCinemachineCamera.Priority = InactiveCameraPriority;
        selectCharacterStageIsActive = false;
    }

    /// <summary>Najblizsza zmiana kamery to od razu ciecie, schowane za krotkim sciemnieniem.</summary>
    private void CutCamera()
    {
        if (cutRoutine != null) StopCoroutine(cutRoutine);
        else cachedBlendDefinition = cinemachineBrain.DefaultBlend;

        cinemachineBrain.DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.Cut, 0f);
        cutRoutine = StartCoroutine(RestoreDefaultBlend());

        if (screenFade != null) screenFade.FadeFromBlack();
    }

    private IEnumerator RestoreDefaultBlend()
    {
        // druga klatka, bo kamera postaci moze wlaczyc sie klatke pozniej
        yield return null;
        yield return null;
        cinemachineBrain.DefaultBlend = cachedBlendDefinition;
        cutRoutine = null;
    }

    private void GameInput_OnCycleNextCharacter()
    {
        if (!selectCharacterStageIsActive) return;

        CycleNextCharacter();
    }

    private void GameInput_OnCyclePreviousCharacter()
    {
        if (!selectCharacterStageIsActive) return;

        CyclePreviousCharacter();
    }

    private void GameInput_OnClickPreviewCharacter()
    {
        if (!selectCharacterStageIsActive) return;

        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

        if (Physics.Raycast(ray, out RaycastHit hit, 999f, stageClickableMask))
        {
            CharacterPreviewSlot clickedSlot = hit.collider.GetComponentInParent<CharacterPreviewSlot>();
            if (clickedSlot == null) return;
            if (!clickedSlot.HasCharacterAssigned()) return;

            // klik w postac, na ktora juz patrzy kamera = wybor (tak jak F)
            if (clickedSlot.NavigationIndex == currentSelectedNavigationIndex)
            {
                SelectCharacter();
                return;
            }

            FocusSlot(clickedSlot);
        }
    }

    private void GameInput_OnSelectCharacter()
    {
        SelectCharacter();
    }

    private void SubscribeToCommunityManagerEvents()
    {
        if (CommunityManager.Instance == null) return;

        CommunityManager.Instance.OnPlayableCharacterSpawned += CommunityManager_OnPlayableCharacterSpawned;
        CommunityManager.Instance.OnPlayableCharacterRemoved += CommunityManager_OnPlayableCharacterRemoved;
    }

    private void UnsubscribeFromCommunityManagerEvents()
    {
        if (CommunityManager.Instance == null) return;

        CommunityManager.Instance.OnPlayableCharacterSpawned -= CommunityManager_OnPlayableCharacterSpawned;
        CommunityManager.Instance.OnPlayableCharacterRemoved -= CommunityManager_OnPlayableCharacterRemoved;
    }

    private void CommunityManager_OnPlayableCharacterSpawned(object sender, CommunityManager.OnPlayableCharacterSpawnedEventArgs e)
    {
        AddCharacterToFirstEmptySlot(e.playableCharacter);
    }

    private void CommunityManager_OnPlayableCharacterRemoved(object sender, CommunityManager.OnPlayableCharacterRemovedEventArgs e)
    {
        RemoveCharacterFromSlot(e.playableCharacter);
    }

    private void GenerateSlots()
    {
        for (int i = 0; i < maxPreviewSlots; i++)
        {
            CharacterPreviewSlot slot = Instantiate(characterPreviewSlotPrefab, characterPreviewContainer);

            float zOffset = GetZOffset(i);
            slot.transform.localPosition = basePosition + new Vector3(0f, 0f, zOffset);
            slot.SetSlotIndex(i);

            previewSlots.Add(slot);
        }
    }

    private float GetZOffset(int index)
    {
        if (index == 0)
            return 0f;

        int step = (index + 1) / 2;
        float offset = step * slotSpacing;

        if (index % 2 == 0)
            offset = -offset;

        return offset;
    }

    private void AssignNavigationIndexes()
    {
        List<CharacterPreviewSlot> sortedSlots = new List<CharacterPreviewSlot>(previewSlots);

        sortedSlots.Sort((a, b) =>
            a.transform.localPosition.z.CompareTo(b.transform.localPosition.z));

        for (int i = 0; i < sortedSlots.Count; i++)
        {
            sortedSlots[i].SetNavigationIndex(i);
        }
    }

    private void SyncExistingCharactersToSlots()
    {
        if (CommunityManager.Instance == null) return;

        Dictionary<string, PlayableCharacter> spawnedPlayableCharacterDictionary =
            CommunityManager.Instance.GetSpawnedPlayableCharacterDictionary();

        foreach (PlayableCharacter playableCharacter in spawnedPlayableCharacterDictionary.Values)
        {
            AddCharacterToFirstEmptySlot(playableCharacter);
        }
    }

    private void AddCharacterToFirstEmptySlot(PlayableCharacter playableCharacter)
    {
        if (playableCharacter == null) return;

        if (FindSlotWithPlayableCharacter(playableCharacter) != null)
            return;

        CharacterPreviewSlot emptySlot = FindSlot(true);
        if (emptySlot == null)
        {
            Debug.LogWarning("Brak wolnych slotow.");
            return;
        }

        emptySlot.SetCharacter(playableCharacter, cameraLookTarget);
    }

    private void RemoveCharacterFromSlot(PlayableCharacter playableCharacter)
    {
        if (playableCharacter == null) return;

        CharacterPreviewSlot slot = FindSlotWithPlayableCharacter(playableCharacter);
        if (slot == null) return;

        slot.ClearCharacter();
    }

    private void CycleNextCharacter()
    {
        CycleCharacter(1);
    }

    private void CyclePreviousCharacter()
    {
        CycleCharacter(-1);
    }

    private void CycleCharacter(int direction)
    {
        if (previewSlots.Count == 0) return;

        int startIndex = currentSelectedNavigationIndex;

        if (startIndex < 0 || startIndex >= previewSlots.Count)
        {
            CharacterPreviewSlot firstNotEmptySlot = FindSlot(false);
            if (firstNotEmptySlot == null) return;

            currentSelectedNavigationIndex = firstNotEmptySlot.NavigationIndex;
            stageCinemachineCamera.Follow = firstNotEmptySlot.transform;
            return;
        }

        int nextIndex = startIndex;

        for (int i = 0; i < previewSlots.Count; i++)
        {
            nextIndex += direction;

            if (nextIndex >= previewSlots.Count)
                nextIndex = 0;
            else if (nextIndex < 0)
                nextIndex = previewSlots.Count - 1;

            CharacterPreviewSlot slot = FindSlotByNavigationIndex(nextIndex);

            if (slot != null && slot.HasCharacterAssigned())
            {
                FocusSlot(slot);
                return;
            }
        }
    }

    private void FocusSlot(CharacterPreviewSlot slot)
    {
        currentSelectedNavigationIndex = slot.NavigationIndex;
        stageCinemachineCamera.Follow = slot.transform;
    }

    private CharacterPreviewSlot GetInitialCameraTargetSlot()
    {
        PlayableCharacter activePlayableCharacter = ActiveCharacterManager.Instance.GetActivePlayableCharacter();

        if (activePlayableCharacter != null)
        {
            CharacterPreviewSlot activeCharacterSlot = FindSlotWithPlayableCharacter(activePlayableCharacter);
            if (activeCharacterSlot != null)
            {
                return activeCharacterSlot;
            }
        }

        return FindSlot(false);
    }

    private CharacterPreviewSlot FindSlot(bool wantEmpty)
    {
        for (int i = 0; i < previewSlots.Count; i++)
        {
            bool isEmpty = !previewSlots[i].HasCharacterAssigned();

            if (isEmpty == wantEmpty)
            {
                return previewSlots[i];
            }
        }

        return null;
    }

    private CharacterPreviewSlot FindSlotWithPlayableCharacter(PlayableCharacter playableCharacter)
    {
        for (int i = 0; i < previewSlots.Count; i++)
        {
            if (previewSlots[i].HasCharacterAssigned() &&
                previewSlots[i].GetAssignedPlayableCharacter() == playableCharacter)
            {
                return previewSlots[i];
            }
        }

        return null;
    }

    private CharacterPreviewSlot FindSlotByNavigationIndex(int navigationIndex)
    {
        for (int i = 0; i < previewSlots.Count; i++)
        {
            if (previewSlots[i].NavigationIndex == navigationIndex)
            {
                return previewSlots[i];
            }
        }

        return null;
    }

    private void SelectCharacter()
    {
        if (!selectCharacterStageIsActive) return;
        if (currentSelectedNavigationIndex < 0) return;

        CharacterPreviewSlot characterPreviewSlot = FindSlotByNavigationIndex(currentSelectedNavigationIndex);
        if (characterPreviewSlot == null) return;

        PlayableCharacter playableCharacter = characterPreviewSlot.GetAssignedPlayableCharacter();
        if (playableCharacter == null) return;

        ActiveCharacterManager.Instance.SetActivePlayableCharacter(playableCharacter);
        UiEventsManager.Instance.GameInput_OnToggleSelectCharacterStage();
    }
}