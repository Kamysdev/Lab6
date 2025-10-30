using UnityEngine;

public class WeaponSelector : MonoBehaviour
{
    public Transform weaponHolder;
    private int selectedWeaponIndex = 0;

    private void Start()
    {
        SetWeaponFalse();
    }

    public void SelectNextWeapon()
    {
        SetWeaponFalse();
        selectedWeaponIndex++;

        if (selectedWeaponIndex > weaponHolder.childCount - 1) selectedWeaponIndex = 0;

        SetWeaponActive();
    }

    public void SelectPrevWeapon()
    {
        SetWeaponFalse();
        selectedWeaponIndex--;

        if (selectedWeaponIndex < 0) selectedWeaponIndex = weaponHolder.childCount - 1;

        SetWeaponActive();
    }

    public void SelectWEaponByIndex(int index)
    {
        SetWeaponFalse();

        if (index > -1 && index <= weaponHolder.childCount)
        {
            selectedWeaponIndex = index;
            SetWeaponActive();
        }
    }

    private void SetWeaponFalse()
    {
        foreach (Transform child in weaponHolder)
        {
            child.gameObject.SetActive(false);
        }
    }
    
    private void SetWeaponActive() => weaponHolder.GetChild(selectedWeaponIndex).gameObject.SetActive(true);
}
