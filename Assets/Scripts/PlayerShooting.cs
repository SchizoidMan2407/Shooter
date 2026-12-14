using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour 
{
    public Gun gun;
    public Transform gunHolder; // Drag your 'Gun Holder' transform here in the Inspector

    private bool isHoldingShoot;

    private void OnShoot() 
    {
        isHoldingShoot = true;
    }

    private void OnShootrelease() 
    {
        isHoldingShoot = false;
    }

    private void OnReload() 
    {
        if (gun != null) 
        {
            gun.TryReload();
        }
    }

    public void OnDrop() { 
       if (gun != null) 
          { gun.Drop(); 
            gun = null; 
          }
    }

    private void Update() 
    {
        if (isHoldingShoot && gun != null) 
        {
            gun.Shoot();
        }
    }
}