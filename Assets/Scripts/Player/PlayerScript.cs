using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    public WeaponSelector weaponSelector;
    public int numberOfWeapons = 4;

    private void Update()
    {
        float mouseWheelDelta = Input.GetAxisRaw("Mouse ScrollWheel");
        if (mouseWheelDelta > 0) weaponSelector.SelectNextWeapon();
        if (mouseWheelDelta < 0) weaponSelector.SelectPrevWeapon();
    }

    private void OnGUI()
    {
        Event e = Event.current;

        if (e.type == EventType.KeyDown)
        {
            int k = (int)(e.keyCode - KeyCode.Alpha0);
            if (!(k > 0 && k <= numberOfWeapons))
            {
                k = (int)(e.keyCode - KeyCode.Keypad0);

                if (!(k > 0 && k <= numberOfWeapons)) return;
            }
            weaponSelector.SelectWEaponByIndex(k - 2);
        }
    }
}
