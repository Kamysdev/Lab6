using TMPro;
using UnityEngine;

public class HealthGUI : MonoBehaviour
{
    [SerializeField] TMP_Text healthText;

    public void updateHealth(int currentHealth, int maximumHealth)
    {
        healthText.text = $"Health: {currentHealth}/{maximumHealth}";
        Debug.Log($"Health updated: {currentHealth}/{maximumHealth}");
    }
}
