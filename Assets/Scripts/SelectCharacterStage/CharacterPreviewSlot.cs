using UnityEngine;

public class CharacterPreviewSlot : MonoBehaviour
{
    [SerializeField] private Transform characterPreviewVisualContainer;

    private Animator animator;
    private PlayableCharacter playableCharacter;
    private Transform characterVisual;

    public int SlotIndex { get; private set; }
    public int NavigationIndex { get; private set; }

    public void SetSlotIndex(int slotIndex) => SlotIndex = slotIndex;
    public void SetNavigationIndex(int navigationIndex) => NavigationIndex = navigationIndex;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void SetCharacter(PlayableCharacter playableCharacter, Transform cameraLookTarget)
    {
        this.playableCharacter = playableCharacter;

        UpdateCharacterVisual(cameraLookTarget);
    }

    private void UpdateCharacterVisual(Transform cameraLookTarget)
    {
        if (playableCharacter == null) return;

        CharacterSO characterSO = playableCharacter.GetCharacterCore().GetCharacterSO();
        if (characterSO == null) return;

        characterVisual = Instantiate(characterSO.mesh, characterPreviewVisualContainer);
        if (characterSO.hero != null) characterVisual.GetComponentInChildren<HeroBody>().Dress(characterSO.hero);

        CharacterLookAtTarget characterLookAtTarget = characterVisual.GetComponentInChildren<CharacterLookAtTarget>();
        PreviewPoseSO pose = characterSO.previewPose;
        if (characterLookAtTarget != null && cameraLookTarget != null)
        {
            characterLookAtTarget.SetSourceTarget(cameraLookTarget);
            if (pose != null && !pose.lookAtCamera) characterLookAtTarget.DisableLook();
        }

        if (pose != null) ApplyPose(pose);

        if (animator != null)
        {
            animator.Rebind();
            animator.Update(0f);
        }
    }

    private void ApplyPose(PreviewPoseSO pose)
    {
        Animator visualAnimator = characterVisual.GetComponentInChildren<Animator>();
        if (visualAnimator == null) return;

        if (pose.controller != null) visualAnimator.runtimeAnimatorController = pose.controller;

        // bron i rekwizyt sa dziecmi modelu, wiec znikaja razem z nim
        if (pose.weaponPrefab != null)
        {
            Transform hand = visualAnimator.GetBoneTransform(HumanBodyBones.RightHand);
            Transform weapon = Instantiate(pose.weaponPrefab, hand).transform;
            weapon.SetLocalPositionAndRotation(pose.weaponPosition, Quaternion.Euler(pose.weaponRotation));
        }

        if (pose.propPrefab != null)
        {
            Transform prop = Instantiate(pose.propPrefab, characterVisual).transform;
            prop.SetLocalPositionAndRotation(pose.propPosition, Quaternion.Euler(pose.propRotation));
            prop.localScale = pose.propScale;
        }
    }

    public bool HasCharacterAssigned()
    {
        return playableCharacter != null;
    }

    public void ClearCharacter()
    {
        Destroy(characterVisual.gameObject);
        characterVisual = null;
        playableCharacter = null;
    }

    public PlayableCharacter GetAssignedPlayableCharacter()
    {
        return playableCharacter; ;
    }
}
