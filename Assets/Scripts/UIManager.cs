using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;

    [Header("UI Prefabs & References")]
    public GameObject hitUI;
    public GameObject deathUI;
    public TextMeshProUGUI ammoText;

    [Header("Health Bar Settings")]
    public Image healthBar;
    public Gradient healthGradient;

    private void Awake()
    {
        instance = this;
        Time.timeScale = 1f; // [2]
    }

    public void InstantiateHitUI()
    {
        if (hitUI != null)
        {
            Instantiate(hitUI, transform);
        }
    }

    public void EnableDeathUI()
    {
        if (deathUI != null)
        {
            deathUI.SetActive(true); // [3]
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f; // [2]
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // [2]
    }

    public void SetHealthValue(float health)
    {
        float floatHealth = health / 100f; // [5]

        if (healthBar != null)
        {
            healthBar.fillAmount = floatHealth; // [5]
            healthBar.color = healthGradient.Evaluate(floatHealth); // [5]
        }
    }
}