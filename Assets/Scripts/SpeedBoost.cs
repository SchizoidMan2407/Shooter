using System.Collections;
using UnityEngine;

public class SpeedBoost : MonoBehaviour
{
    public float multiplier = 1.5f;
    public float boostDuration = 20f;

    [Header("Rotation")]
    public Vector3 rotationSpeed = new Vector3(0f, 90f, 0f); // degrees per second

    private bool used = false;

    private void Update()
    {
        if (used) return; // stop spinning once picked up
        transform.Rotate(rotationSpeed * Time.deltaTime, Space.World);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (used) return;

        if (other.name == "player")
        {
            used = true;
            StartCoroutine(ApplyBoost());
        }
    }

    private IEnumerator ApplyBoost()
    {
        GetComponent<Collider>().enabled = false;
        foreach (var r in GetComponentsInChildren<Renderer>())
            r.enabled = false;

        playermovement.movespeed *= multiplier;

        yield return new WaitForSeconds(boostDuration);

        playermovement.movespeed /= multiplier;

        Destroy(gameObject);
    }
}