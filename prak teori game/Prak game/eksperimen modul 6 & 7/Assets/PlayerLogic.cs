using UnityEngine;

public class PlayerLogic : MonoBehaviour
{
    [Header("Player Setting")]
public Transform PlayerOrientation;
public CameraLogic camLogic;
public Animator anim;
public float walkspeed, runspeed, jumppower, fallspeed, airMultiplier, HitPoints = 100f;

float horizontalInput;
float verticalInput;
Vector3 moveDirection;
private Rigidbody rb;
bool grounded = true, aerialboost = true;
bool AimMode = false, TPSMode = true;
private GroundCheck groundCheck;


[Header("SFX")]
public AudioClip ShootAudio;
public AudioClip StepAudio;
public AudioClip DeathAudio;
AudioSource PlayerAudio;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        groundCheck = GetComponentInChildren<GroundCheck>();
        PlayerAudio = GetComponent<AudioSource>();

        anim = GetComponent<Animator>();
        if (anim == null)
            anim = GetComponentInChildren<Animator>();

        if (anim == null)
            Debug.LogError("Animator tidak ditemukan! Pastikan ada di Player atau child.");

        // Safety constraints
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
    }

    void Update()
    {
        Movement();
        Jump();
        AdjustFallSpeed();
        AimModeToggle();
        Shoot();
        Death();
    }

    void Movement()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");
        bool isMoving = (moveX != 0 || moveZ != 0);

        float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? runspeed : walkspeed;

        // Ambil arah dari kamera
        Vector3 camForward = camLogic.transform.forward;
        Vector3 camRight = camLogic.transform.right;
        camForward.y = 0;
        camRight.y = 0;
        camForward.Normalize();
        camRight.Normalize();

        // Hitung arah gerak relatif kamera
        Vector3 moveDir = (camForward * moveZ + camRight * moveX).normalized;

        // Proyeksikan ke permukaan tanah agar tidak “terbang” di slope
        if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, 1.2f))
        {
            moveDir = Vector3.ProjectOnPlane(moveDir, hit.normal);
        }

        // Hindari nabrak tembok
        if (moveDir != Vector3.zero && !Physics.Raycast(transform.position, moveDir, 0.6f))
        {
            rb.MovePosition(rb.position + moveDir * currentSpeed * Time.deltaTime);
        }

        // Rotasi karakter menghadap arah gerak
        if (isMoving && moveDir != Vector3.zero)
        {
            Quaternion targetRot = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, 0.1f);
        }

        // Atur animasi
        bool isWalking = isMoving && !Input.GetKey(KeyCode.LeftShift);
        bool isRunning = isMoving && Input.GetKey(KeyCode.LeftShift);

        anim.SetBool("Walk", isWalking);
        anim.SetBool("Run", isRunning);
        UpdateWalkShoot(isWalking || isRunning, anim.GetBool("Shoot"));
    }

    void Jump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && groundCheck.isGrounded)
        {
            rb.velocity = new Vector3(rb.velocity.x, jumppower, rb.velocity.z);
            anim.SetBool("Jump", true);
        }
        else if (groundCheck.isGrounded && anim.GetBool("Jump"))
        {
            anim.SetBool("Jump", false);
        }
    }

    void AdjustFallSpeed()
    {
        if (rb.velocity.y < 0)
        {
            rb.velocity += Vector3.up * Physics.gravity.y * (airMultiplier - 1) * Time.deltaTime;
        }
    }

    void AimModeToggle()
    {
        if (Input.GetMouseButtonDown(1))
        {
            AimMode = !AimMode;
            TPSMode = !AimMode;

            anim.SetBool("Aim", AimMode);

            if (camLogic != null)
                camLogic.CameraModeChanger(TPSMode, AimMode);
            else
                Debug.LogWarning("CameraLogic belum di-assign di Inspector.");
        }
    }

    void Shoot()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (PlayerAudio != null && ShootAudio != null)
            {
                PlayerAudio.clip = ShootAudio;
                PlayerAudio.Play();
            }

            anim.SetBool("Shoot", true);
            UpdateWalkShoot(anim.GetBool("Walk") || anim.GetBool("Run"), true);
        }

        if (Input.GetMouseButtonUp(0))
        {
            anim.SetBool("Shoot", false);
            UpdateWalkShoot(anim.GetBool("Walk") || anim.GetBool("Run"), false);
        }
    }

    void Death()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            if (PlayerAudio != null && DeathAudio != null)
            {
                PlayerAudio.clip = DeathAudio;
                PlayerAudio.Play();
            }
            anim.SetBool("Death", true);
        }
    }

    void UpdateWalkShoot(bool isMoving, bool isShooting)
    {
        anim.SetBool("WalkShoot", isMoving && isShooting);
    }

    public void Step()
    {
        if (PlayerAudio != null && StepAudio != null)
        {
            PlayerAudio.clip = StepAudio;
            PlayerAudio.Play();
        }
    }

    public void PlayerGetHit(float damage)
    {
        Debug.Log("Player Receive Damage - " + damage);
        HitPoints -= damage;

        anim.SetTrigger("GetHit");

        if (HitPoints <= 0f)
        {
            HitPoints = 0f;
            if (PlayerAudio != null && DeathAudio != null)
            {
                PlayerAudio.clip = DeathAudio;
                PlayerAudio.Play();
            }
            anim.SetBool("Death", true);
        }
    }
}
