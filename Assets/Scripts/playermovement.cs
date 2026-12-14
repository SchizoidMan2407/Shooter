
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class playermovement : MonoBehaviour
{
    static public float jumpforce=5f;
    static public float movespeed=5f;

    private bool isgrounded;

    public float grounddistance=0.5f;
    private Rigidbody rb;
    private PlayerInput playerinput;
    public LayerMask groundlayer;
    public Transform groundcheck;
    private Vector2 moveinput;
    public AudioClip footstepSFX;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb =GetComponent<Rigidbody>();
        playerinput = GetComponent<PlayerInput>();
        StartCoroutine(PlayFootstep());
    }

    // Update is called once per frame
    void Update()
    {
        checkground();
    }

    void FixedUpdate()
    {
        moveplayer();
    }

    void OnJump()
    {   if(isgrounded)
        rb.AddForce(new Vector3(0,jumpforce,0),ForceMode.Impulse);
         rb.freezeRotation = true;
    }

    void checkground()
    {
        isgrounded=Physics.CheckSphere(groundcheck.position,grounddistance,groundlayer);
    }

    void OnMovement(InputValue value)
    {
        moveinput=value.Get<Vector2>();
    }

    void moveplayer()
    {
        Vector3 direction =transform.right*moveinput.x+transform.forward*moveinput.y;
        direction.Normalize();
        rb.linearVelocity= new Vector3(direction.x*movespeed,rb.linearVelocity.y,direction.z*movespeed);
    }

    private IEnumerator PlayFootstep()
  {
      while (true)
      {
          if (rb.linearVelocity.magnitude > 0.1f && isgrounded)
          {
              AudioManager.instance.PlaySFX(footstepSFX); //
          }
          yield return new WaitForSeconds(0.5f); //
      }
  }

}
