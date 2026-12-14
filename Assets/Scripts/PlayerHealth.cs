using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int health = 100;
    public AudioClip hitSFX;

    private void OnCollisionEnter(Collision collision)
    {
        // Check if hit by an object tagged "damage" (e.g. enemy bullet)
        if (collision.gameObject.CompareTag("Damage"))
        {
            DecreaseHealth(10);
        }
    }

    private void DecreaseHealth(int decreaseAmount)
    {
        health -= decreaseAmount;

        // Trigger camera screen shake
        if (PlayerLook.instance != null)
        {
            PlayerLook.instance.AddShake(0.1f, 0.25f);
        }

        // Trigger red screen flash UI
        if (UIManager.instance != null)
        {
            UIManager.instance.SetHealthValue(health);
            UIManager.instance.InstantiateHitUI();
        }

        if (hitSFX != null) { 
            AudioManager.instance.PlaySFX(hitSFX); 
             }

        if (health <= 0)
        {
            Die();
        }
    }

    private void Die()
{
    Time.timeScale = 0f;

    if (UIManager.instance != null)
    {
        UIManager.instance.EnableDeathUI();
    }

    // Unlocks cursor so the player can click the restart button
    Cursor.lockState = CursorLockMode.None;
    Cursor.visible = true;
}
}