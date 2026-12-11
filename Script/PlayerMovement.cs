using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float turnSpeed = 20f;
    public float walkSpeed = 3f;
    public GameObject pistolInHand; // assign in Inspector
    public Camera playerCamera;     // assign Main Camera in Inspector
    public float shootRange = 20f;
    public int damage = 100;
    public int currentBullets = 0;
    public AmmoUI ammoUI; // assign in Inspector
    public int keyCards = 0;
    public AudioClip shootClip;         // drag your shooting sound here

    


    Animator m_Animator;
    Rigidbody m_Rigidbody;
    AudioSource m_AudioSource;
    Vector3 m_Movement;
    Quaternion m_Rotation = Quaternion.identity;

    Transform mainCameraTransform;

    bool isAiming = false;   // track pistol mode
    bool hasPistol = false;  // track if pistol is picked up
    

    void Start()
    {
        m_Animator = GetComponent<Animator>();
        m_Rigidbody = GetComponent<Rigidbody>();
        m_AudioSource = GetComponent<AudioSource>();

        if (Camera.main != null)
        {
            mainCameraTransform = Camera.main.transform;
        }
    }

    void Update()
    {
        // Toggle aim mode with E (only if pistol is picked up)
        if (hasPistol && Input.GetKeyDown(KeyCode.E))
        {
            isAiming = !isAiming;
            m_Animator.SetBool("isAiming", isAiming);

            if (pistolInHand != null)
            {
                pistolInHand.SetActive(isAiming); // show only when aiming
            }
        }

        if (isAiming && Input.GetMouseButtonDown(0)) // Left click
        {
            if (currentBullets > 0)
            {
                m_Animator.SetTrigger("shoot");
                Shoot();
                currentBullets--;
                ammoUI.UpdateAmmo(currentBullets);

                // Play shooting sound at player position
        if (shootClip != null)
        {
            AudioSource.PlayClipAtPoint(shootClip, transform.position);
        }
            }
            else
            {
                Debug.Log("No bullets!");
            }
        }
    }

    public void CollectBullet(int amount)
    {
        currentBullets += amount;
        ammoUI.UpdateAmmo(currentBullets);
    }

    void Shoot()
    {
        Ray ray = playerCamera.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, shootRange))
        {
            Debug.Log("Shot hit: " + hit.collider.name);

            if (hit.collider.CompareTag("Enemy"))
            {
                EnemyHealth enemyHealth = hit.collider.GetComponent<EnemyHealth>();
                if (enemyHealth != null)
                {
                    enemyHealth.TakeDamage(damage);
                }
            }
        }
    }


    void FixedUpdate()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        bool hasHorizontalInput = !Mathf.Approximately(horizontal, 0f);
        bool hasVerticalInput = !Mathf.Approximately(vertical, 0f);
        bool isWalking = hasHorizontalInput || hasVerticalInput;

        m_Animator.SetBool("isWalking", isWalking);

        if (isWalking)
        {
            if (m_AudioSource != null && !m_AudioSource.isPlaying)
            {
                m_AudioSource.Play();
            }

            Vector3 camForward = mainCameraTransform.forward;
            Vector3 camRight = mainCameraTransform.right;

            camForward.y = 0f;
            camRight.y = 0f;
            camForward.Normalize();
            camRight.Normalize();

            m_Movement = (camForward * vertical + camRight * horizontal).normalized;

            Vector3 desiredForward = Vector3.RotateTowards(
                transform.forward,
                m_Movement,
                turnSpeed * Time.fixedDeltaTime,
                0f
            );
            m_Rotation = Quaternion.LookRotation(desiredForward);
        }
        else
        {
            if (m_AudioSource != null)
            {
                m_AudioSource.Stop();
            }
            m_Movement = Vector3.zero;
        }
    }

    private void OnAnimatorMove()
    {
        if (m_Animator.GetBool("isWalking"))
        {
            m_Rigidbody.MovePosition(m_Rigidbody.position + m_Movement * walkSpeed * Time.fixedDeltaTime);
            m_Rigidbody.MoveRotation(m_Rotation);
        }
    }

    // Called by pickup script
    public void EquipPistol()
    {
        hasPistol = true;
        m_Animator.SetBool("hasPistol", true);
        Debug.Log("Pistol picked up!");
        // Do NOT activate pistol mesh here
    }

    public bool HasPistol()
    {
        return hasPistol;
    }

    public Transform spawnPoint; // assign in Inspector

public void RespawnPlayer()
{
    transform.position = spawnPoint.position;
    transform.rotation = spawnPoint.rotation;

    // Reset movement/aiming only
    isAiming = false;
    m_Animator.SetBool("isAiming", false);
    m_Movement = Vector3.zero;

    // Keep pistol if already picked up
    if (hasPistol)
    {
        m_Animator.SetBool("hasPistol", true);

        if (pistolInHand != null)
        {
            pistolInHand.SetActive(false); // hidden until aiming again
        }
    }
}


}
