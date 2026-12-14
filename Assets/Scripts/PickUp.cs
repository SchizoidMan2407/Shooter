using UnityEngine;
using UnityEngine.InputSystem; // [1]

public class Pickup : MonoBehaviour
{
    [Header("Highlight Settings")]
    public Material highlightMaterial; // [1]
    private Material[] originalMaterials; // [1]
    private MeshRenderer[] meshRenderers; // [1]

    [Header("Pickup Settings")]
    public GameObject weaponPrefab; // [1]
    public float lookRange = 3f; // [1]

    private bool isLookedAt = false; // [1]
    private Camera playerCam; // [1]
    private PlayerShooting player; // [1]

    private void Start()
    {
        // Cache all mesh renderers and store their default materials [2]
        meshRenderers = GetComponentsInChildren<MeshRenderer>(); // [2]
        originalMaterials = new Material[meshRenderers.Length]; // [2]

        for (int i = 0; i < meshRenderers.Length; i++) // [2]
        {
            originalMaterials[i] = meshRenderers[i].material; // [2]
        }

        // Get references to the player script and player camera [2]
        player = FindAnyObjectByType<PlayerShooting>();
        playerCam = player.GetComponentInChildren<Camera>(); // [2]
    }

    private void Update()
    {
        // Cast a ray from the camera center forward [3]
        Ray ray = new Ray(playerCam.transform.position, playerCam.transform.forward);
        RaycastHit hit; // [3]

        if (Physics.Raycast(ray, out hit, lookRange)) // [3]
        {
            // Check if looking directly at this dropped weapon pickup [3]
            if (hit.collider.GetComponentInParent<Pickup>() == this) // [3]
            {
                if (!isLookedAt) // [3]
                {
                    SetLookedAt(true); // [3]
                }
                return; // [3]
            }
        }

        if (isLookedAt) // [4]
        {
            SetLookedAt(false); // [4]
        }
    }

    private void SetLookedAt(bool lookedAt) // [5]
    {
        isLookedAt = lookedAt; // [5]

        if (lookedAt) // [5]
        {
            // Swap all mesh renderer materials to the highlight material [5]
            foreach (MeshRenderer mr in meshRenderers) // [5]
            {
                mr.material = highlightMaterial; // [5]
            }
        }
        else
        {
            // Revert back to the original materials [4, 5]
            for (int i = 0; i < meshRenderers.Length; i++) // [4, 5]
            {
                meshRenderers[i].material = originalMaterials[i]; // [4, 5]
            }
        }
    }

    public void OnPickUp() // [4]
    {
        if (!isLookedAt) return; // [4]

        // Destroy the currently equipped weapon if the player has one [4]
        
            player.OnDrop(); // [4]
        

        // Instantiate the new weapon as a child of the Gun Holder [6]
        GameObject newWeapon = Instantiate(weaponPrefab, player.gunHolder); // [6]
        newWeapon.transform.localPosition = Vector3.zero; // [6]
        newWeapon.transform.localRotation = Quaternion.identity; // [6]

        // Update the player's active gun reference [6]
        player.gun = newWeapon.GetComponent<Gun>(); // [6]

        // Destroy this dropped pickup item in the world [6]
        Destroy(gameObject); // [6]
    }
}