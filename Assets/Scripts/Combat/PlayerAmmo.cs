
using UnityEngine;
using System;

public class PlayerAmmo : MonoBehaviour
{
    [Header("Configurações")]
    [SerializeField] private int magazineCapacity = 30;
    [SerializeField] private int startingReserveAmmo = 90;

    public int CurrentAmmo { get; private set; }
    public int ReserveAmmo { get; private set; }

    public event Action<int, int> OnAmmoChanged;

    void Awake()
    {
        CurrentAmmo = magazineCapacity;
        ReserveAmmo = startingReserveAmmo;
    }

    public bool HasAmmo()
    {
        return CurrentAmmo > 0;
    }

    public bool UseAmmo()
    {
        if (!HasAmmo())
            return false;

        CurrentAmmo--;

        NotifyAmmoChanged();

        return true;
    }

    public bool CanReload()
    {
        return CurrentAmmo < magazineCapacity
            && ReserveAmmo > 0;
    }

    public void Reload()
    {
        if (!CanReload())
            return;

        int missingAmmo = magazineCapacity - CurrentAmmo;

        int ammoToLoad = Mathf.Min(missingAmmo, ReserveAmmo);

        CurrentAmmo += ammoToLoad;
        ReserveAmmo -= ammoToLoad;

        NotifyAmmoChanged();
    }

    void NotifyAmmoChanged()
    {
        OnAmmoChanged?.Invoke(CurrentAmmo, ReserveAmmo);
    }
}
