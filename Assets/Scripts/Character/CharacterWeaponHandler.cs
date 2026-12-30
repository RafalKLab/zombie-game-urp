using System;
using System.Collections;
using UnityEngine;

public class CharacterWeaponHandler
{
    public readonly struct AmmoInfo
    {
        public int CurrentAmmo { get; }
        public int TotalAmmo { get; }
        public int MagazineSize { get; }

        public AmmoInfo(int currentAmmo, int totalAmmo, int magazineSize)
        {
            CurrentAmmo = currentAmmo;
            TotalAmmo = totalAmmo;
            MagazineSize = magazineSize;
        }
    }

    public event Action OnWeaponChanged;
    public event Action OnAmmoChanged;

    public class WeaponDataEventArgs : EventArgs
    {
        public int ammo;
        public int totalAmmo;
        public WeaponTypeSO weaponTypeSO;
    }

    private WeaponItemSO weaponItemSO;
    private WeaponTypeSO weaponTypeSO;
    private Transform weaponSocket;
    private Transform pistolSocketIdle;
    private Transform rifleSocketIdle;
    private Inventory inventory;

    private readonly MonoBehaviour runner;

    // Weapon runtime
    private Transform weaponTransform;
    private Weapon weapon;
    private float weaponCooldown;
    private bool isWeaponPrepared = false;

    // Ammo
    private int currentMagazineAmmo = 0;
    private bool isReloading = false;
    private Coroutine reloadRoutine;

    public CharacterWeaponHandler(
        MonoBehaviour runner,
        Transform weaponSocket,
        Transform pistolSocketIdle,
        Transform rifleSocketIdle,
        Inventory inventory
        )
    {
        this.runner = runner;
        this.weaponSocket = weaponSocket;
        this.pistolSocketIdle = pistolSocketIdle;
        this.rifleSocketIdle = rifleSocketIdle;
        this.inventory = inventory;
    }


    public void InstantiateWeapon(WeaponItemSO weaponItemSO, WeaponRuntimeState runtimeState = null)
    {
        if (weaponItemSO == null) return;
        if (weaponItemSO.weaponTypeSO == null) return;

        this.weaponItemSO = weaponItemSO;
        this.weaponTypeSO = weaponItemSO.weaponTypeSO;

        Transform weaponPoistion;

        switch (weaponTypeSO.weaponType)
        {
            default:
            case WeaponType.Pistol:
                weaponPoistion = pistolSocketIdle;
                break;
            case WeaponType.Rifle:
                weaponPoistion = rifleSocketIdle;
                break;
        }

        weaponTransform = UnityEngine.Object.Instantiate(weaponTypeSO.prefab, weaponPoistion);
        weaponTransform.localPosition = Vector3.zero;
        weaponTransform.localRotation = Quaternion.identity;

        weapon = weaponTransform.GetComponent<Weapon>();
        if (weapon == null)
        {
            Debug.LogError("Weapon prefab does not have Weapon script component");
        }


        // If we have runtime state (e.g. from inventory stack), restore mag ammo and do NOT consume ammo.
        if (runtimeState != null)
        {
            currentMagazineAmmo = Mathf.Clamp(runtimeState.CurrentMagazineAmmo, 0, weaponTypeSO.magazineCapacity);
        }
        else
        {
            // default behavior: start with full mag, 
            currentMagazineAmmo = weaponTypeSO.magazineCapacity;

            if (inventory != null && weaponTypeSO.requiredAmmoItemSO != null)
            {
                currentMagazineAmmo = weaponTypeSO.magazineCapacity;

            }
        }

        OnWeaponChanged?.Invoke();
        OnAmmoChanged?.Invoke();
    }

    /// <summary>MoveModel false: bron jest juz wyjeta, ale jej model czeka na reke z animacji (ShowInHand).</summary>
    public void PrepareWeapon(bool moveModel = true)
    {
        if (weaponTypeSO == null) return;
        if (weaponSocket == null) return;
        if (isWeaponPrepared) return;
        if (weaponTransform == null) return;

        if (weapon == null)
        {
            Debug.LogError("Weapon instance does not have Weapon script component");
            return;
        }

        if (moveModel) ShowInHand();

        weaponCooldown = 0f;
        isWeaponPrepared = true;
    }


    /// <summary>MoveModel false: bron jest juz schowana, ale jej model czeka na reke z animacji (ShowHolstered).</summary>
    public void HolsterWeapon(bool moveModel = true)
    {
        if (weaponTransform == null) return;
        if (isWeaponPrepared == false) return;

        if (moveModel) ShowHolstered();
        isWeaponPrepared = false;
    }

    public bool IsModelInHand => weaponTransform != null && weaponTransform.parent == weaponSocket;

    public void ShowInHand()
    {
        if (weaponTransform != null) WeaponPositionInHand.PlaceInHand(weaponTransform, weaponSocket);
    }

    public void ShowHolstered()
    {
        if (weaponTransform == null) return;

        switch (weaponTypeSO.weaponType)
        {
            default:
            case WeaponType.Pistol:
                weaponTransform.SetParent(pistolSocketIdle, worldPositionStays: false);
                weaponTransform.localPosition = Vector3.zero;
                weaponTransform.localRotation = Quaternion.identity;
                break;
            case WeaponType.Rifle:
                weaponTransform.SetParent(rifleSocketIdle, worldPositionStays: false);
                weaponTransform.localPosition = Vector3.zero;
                weaponTransform.localRotation = Quaternion.identity;
                break;
        }
    }

    private const float SlideTime = 0.1f;

    /// <summary>Zmiana miejsca broni bez skoku: z miejsca, w ktorym byla, w krotkim czasie dojezdza do nowego.</summary>
    public void SlideFrom(Vector3 position, Quaternion rotation)
    {
        if (weaponTransform != null) runner.StartCoroutine(SlideRoutine(weaponTransform, position, rotation));
    }

    public Transform WeaponTransform => weaponTransform;

    private static IEnumerator SlideRoutine(Transform moved, Vector3 position, Quaternion rotation)
    {
        Transform parent = moved.parent;
        Vector3 toPosition = moved.localPosition;
        Quaternion toRotation = moved.localRotation;
        Vector3 fromPosition = parent.InverseTransformPoint(position);
        Quaternion fromRotation = Quaternion.Inverse(parent.rotation) * rotation;

        for (float time = 0f; time < SlideTime; time += Time.deltaTime)
        {
            float part = time / SlideTime;
            moved.localPosition = Vector3.Lerp(fromPosition, toPosition, part);
            moved.localRotation = Quaternion.Slerp(fromRotation, toRotation, part);
            yield return null;
            // w tym czasie bron zniknela albo trafila gdzie indziej
            if (moved == null || moved.parent != parent) yield break;
        }

        moved.localPosition = toPosition;
        moved.localRotation = toRotation;
    }

    /// <summary>Na wiezy: przeladowanie nie bierze naboi z ekwipunku.</summary>
    public bool UnlimitedAmmo { get; set; }

    private bool isLeftAside;

    /// <summary>Odklada bron obok, np. gdy wartownik siada. Nie jest dzieckiem tego miejsca, zeby nie zniknela razem z nim.</summary>
    public void LeaveAt(Transform place)
    {
        if (weaponTransform == null || place == null) return;

        weaponTransform.SetParent(null, false);
        weaponTransform.SetPositionAndRotation(place.position, place.rotation);
        isWeaponPrepared = false;
        isLeftAside = true;
    }

    public void TakeBack()
    {
        if (!isLeftAside) return;

        isLeftAside = false;
        // HolsterWeapon chowa tylko bron wyjeta
        isWeaponPrepared = true;
        HolsterWeapon();
    }

    public void TryStartReload()
    {
        if (weaponTypeSO == null) return;
        if (weapon == null) return;
        if (inventory == null) return;
        if (isReloading) return;
        if (currentMagazineAmmo >= weaponTypeSO.magazineCapacity) return;

        if (weaponTypeSO.requiredAmmoItemSO == null) return;

        int available = UnlimitedAmmo ? int.MaxValue : inventory.GetTotalAmount(weaponTypeSO.requiredAmmoItemSO);
        if (available <= 0) return;

        reloadRoutine = runner.StartCoroutine(ReloadRoutine());
    }

    private IEnumerator ReloadRoutine()
    {
        isReloading = true;
        weapon.PlayReload();

        yield return new WaitForSeconds(weaponTypeSO.reloadTime);

        if (weaponTypeSO == null || inventory == null || weaponTypeSO.requiredAmmoItemSO == null)
        {
            isReloading = false;
            reloadRoutine = null;
            yield break;
        }

        FillMagazine();

        isReloading = false;
        reloadRoutine = null;
        OnAmmoChanged?.Invoke();
    }

    /// <summary>Przeklada naboje z ekwipunku do magazynka od razu, bez czasu przeladowania.</summary>
    public void FillMagazine()
    {
        int missingAmmo = weaponTypeSO.magazineCapacity - currentMagazineAmmo;

        if (UnlimitedAmmo)
        {
            currentMagazineAmmo = weaponTypeSO.magazineCapacity;
        }
        else if (missingAmmo > 0)
        {
            int taken = inventory.TryConsumeUpToAndGetRemaining(
                weaponTypeSO.requiredAmmoItemSO,
                missingAmmo,
                out int _,
                out int remainingInInventory);

            currentMagazineAmmo += taken;
        }
    }

    public void CancelReload()
    {
        if (reloadRoutine != null)
        {
            runner.StopCoroutine(reloadRoutine);
            reloadRoutine = null;
        }
        isReloading = false;
    }

    public void TickWeaponCooldown(float deltaTime)
    {
        if (weaponCooldown > 0f)
            weaponCooldown -= deltaTime;
    }

    public Weapon GetWeapon() { return weapon; }
    public bool GetIsPrepared() { return isWeaponPrepared; }
    public bool GetIsReloading() { return isReloading; }
    public int GetMagazineAmmo() { return currentMagazineAmmo; }

    public bool WeaponIsReadyToShoot()
    {
        if (isWeaponPrepared == false) return false;
        if (weapon == null) return false;
        if (weaponCooldown > 0) return false;
        if (isReloading) return false;

        return true;
    }

    public void UpdateAfterShot()
    {
        weaponCooldown = weaponTypeSO.shootCooldown;
        currentMagazineAmmo -= 1;
        OnAmmoChanged?.Invoke();
    }

    public AmmoInfo GetAmmoInfo()
    {
        if (weaponTypeSO == null) return new AmmoInfo();
        if (weapon == null) return new AmmoInfo();

        int total = 0;
        if (inventory != null && weaponTypeSO.requiredAmmoItemSO != null)
            total = inventory.GetTotalAmount(weaponTypeSO.requiredAmmoItemSO);

        return new AmmoInfo(currentMagazineAmmo, total, weaponTypeSO.magazineCapacity);
    }


    public WeaponRuntimeState SwapCurrentWeaponWithWeaponItem(WeaponItemSO weaponItemSO, WeaponRuntimeState weaponRuntimeState)
    {
        if (weaponItemSO == null) return null;

        // we get a snapshot of current weapon 
        WeaponRuntimeState previousWeaponRuntimeState = SnapshotWeapon();
        if (previousWeaponRuntimeState == null) return null;

        // we destory current weapon object
        weapon.DestroySelf();

        // we instantiate new
        InstantiateWeapon(weaponItemSO, weaponRuntimeState);

        return previousWeaponRuntimeState;
    }

    /// <summary>Zabiera bron postaci (np. do wyrzucenia). Zwraca jej stan z nabojami w magazynku albo null, gdy broni nie ma.</summary>
    public WeaponRuntimeState TakeWeapon()
    {
        WeaponRuntimeState state = SnapshotWeapon();
        if (state == null) return null;

        CancelReload();
        weapon.DestroySelf();

        weapon = null;
        weaponTransform = null;
        weaponItemSO = null;
        weaponTypeSO = null;
        isWeaponPrepared = false;
        isLeftAside = false;
        currentMagazineAmmo = 0;

        return state;
    }

    private WeaponRuntimeState SnapshotWeapon()
    {
        if (weaponTypeSO == null) return null;

        return new WeaponRuntimeState(weaponItemSO, currentMagazineAmmo);
    }

    public WeaponTypeSO GetWeaponTypeSO()
    {
        return weaponTypeSO;
    }

    public WeaponItemSO GetWeaponItemSO()
    {
        return weaponItemSO;
    }
}

public class WeaponRuntimeState
{
    public WeaponItemSO WeaponItemSO { get; }
    public int CurrentMagazineAmmo { get; }

    public WeaponRuntimeState(WeaponItemSO weaponItemSO, int currentAmmo)
    {
        WeaponItemSO = weaponItemSO;
        CurrentMagazineAmmo = currentAmmo;
    }
}
