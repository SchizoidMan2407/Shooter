using System.Collections;
using UnityEngine;

public class Gun : MonoBehaviour
{
    [Header("Gun Settings")]
    public float reloadTime = 1f;
    public float fireRate = 0.15f;
    public int maxSize = 20;

    [Header("References")]
    public GameObject bullet;
    public Transform bulletSpawnPoint;
    public GameObject weaponFlash;
    public GameObject droppedWeapon;
    public AudioClip shootingSFX;

    [Header("Recoil Settings")]
    public float recoilDistance = 0.1f;
    public float recoilSpeed = 15f;

    private int currentAmmo;
    private bool isReloading = false;
    private float nextTimeToFire = 0f;

    private Quaternion initialRotation;
    private Vector3 initialPosition;
    private Vector3 reloadRotationOffset = new Vector3(66f, 50f, 50f);

    private void Start()
    {
        currentAmmo = maxSize;
        initialRotation = transform.localRotation;
        initialPosition = transform.localPosition;

        UpdateAmmoUI(); //
    }

    public void Shoot()
    {
        if (isReloading) return;
        if (Time.time < nextTimeToFire) return;

        if (currentAmmo <= 0)
        {
            StartCoroutine(Reload());
            return;
        }

        nextTimeToFire = Time.time + fireRate;
        currentAmmo--;

        UpdateAmmoUI(); //

        if (shootingSFX != null && AudioManager.instance != null)
        {
            AudioManager.instance.PlaySFX(shootingSFX, 1.25f);
        }

        // Apply crosshair rotational alignment offset
        Quaternion adjustedRotation = bulletSpawnPoint.rotation * Quaternion.Euler(-6f, -3f, 0f); //
        Instantiate(bullet, bulletSpawnPoint.position, adjustedRotation); //

        if (weaponFlash != null)
        {
            Instantiate(weaponFlash, bulletSpawnPoint.position, bulletSpawnPoint.rotation);
        }

        StopCoroutine(nameof(Recoil));
        StartCoroutine(nameof(Recoil));
    }

    public void TryReload()
    {
        if (isReloading || currentAmmo == maxSize) return;
        StartCoroutine(Reload());
    }

    public void Drop()
    {
        if (UIManager.instance != null && UIManager.instance.ammoText != null)
        {
            UIManager.instance.ammoText.text = ""; //
        }

        Instantiate(droppedWeapon, transform.position, transform.rotation);
        Destroy(gameObject);
    }

    private void UpdateAmmoUI()
    {
        if (UIManager.instance != null && UIManager.instance.ammoText != null)
        {
            UIManager.instance.ammoText.text = currentAmmo.ToString(); //
        }
    }

    private IEnumerator Reload()
    {
        isReloading = true;
        Quaternion targetRotation = Quaternion.Euler(initialRotation.eulerAngles + reloadRotationOffset);
        float halfReload = reloadTime / 2f;

        float t = 0f;
        while (t < halfReload)
        {
            t += Time.deltaTime;
            transform.localRotation = Quaternion.Slerp(initialRotation, targetRotation, t / halfReload);
            yield return null;
        }

        t = 0f;
        while (t < halfReload)
        {
            t += Time.deltaTime;
            transform.localRotation = Quaternion.Slerp(targetRotation, initialRotation, t / halfReload);
            yield return null;
        }

        currentAmmo = maxSize;
        UpdateAmmoUI(); //
        isReloading = false;
    }

    private IEnumerator Recoil()
    {
        Vector3 recoilTarget = initialPosition + new Vector3(recoilDistance, 0f, 0f);

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * recoilSpeed;
            transform.localPosition = Vector3.Lerp(initialPosition, recoilTarget, t);
            yield return null;
        }

        t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * recoilSpeed;
            transform.localPosition = Vector3.Lerp(recoilTarget, initialPosition, t);
            yield return null;
        }

        transform.localPosition = initialPosition;
    }
}
