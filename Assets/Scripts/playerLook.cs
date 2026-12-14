
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerLook : MonoBehaviour
{
    public static PlayerLook instance;

    [Header("Look Settings")]
    public Transform cam;
    public float mouseSensitivity = 0.1f;
    private float xRotation = 0f;

    [Header("Camera Shake Settings")]
    private float shakeDuration = 0f;
    private float shakeMagnitude = 0.1f;
    private float shakeFadeSpeed = 1.5f;
    private Vector3 initialCamPosition;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        // Lock and hide mouse cursor in game view
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (cam != null)
        {
            initialCamPosition = cam.localPosition;
        }
    }

    private void Update()
    {
        HandleLook();
        HandleShake();
    }

    private void HandleLook()
    {
        if (Mouse.current == null) return;

        // Read mouse movement delta from Unity's New Input System
        Vector2 mouseDelta = Mouse.current.delta.ReadValue() * mouseSensitivity;

        // Pitch (vertical camera look clamped between -90 and 90 degrees)
        xRotation -= mouseDelta.y;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        if (cam != null)
        {
            cam.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        }

        // Yaw (horizontal player rotation)
        transform.Rotate(Vector3.up * mouseDelta.x);
    }

    private void HandleShake()
    {
        if (shakeDuration > 0)
        {
            cam.localPosition = initialCamPosition + Random.insideUnitSphere * shakeMagnitude;
            shakeDuration -= Time.deltaTime * shakeFadeSpeed;
        }
        else if (cam != null)
        {
            cam.localPosition = initialCamPosition;
        }
    }

    public void AddShake(float duration, float magnitude)
    {
        shakeDuration = duration;
        shakeMagnitude = magnitude;
    }
}
