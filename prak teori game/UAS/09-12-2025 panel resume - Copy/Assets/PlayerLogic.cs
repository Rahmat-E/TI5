using UnityEngine;

public class PlayerLogic : MonoBehaviour
{
    [Header("Player Setting")]
    public Transform PlayerOrientation;
    public CameraLogic camLogic;
    public Animator anim;
    public float walkspeed, runspeed;

    float horizontalInput;
    float verticalInput;
    Vector3 moveDirection;
    private Rigidbody rb;
    bool grounded = true, aerialboost = true;
    private GroundCheck groundCheck;

    [Header("Player Stats")]
    public int RewardPoints = 0;
    public int CoinsCollected = 0;
    public int sinPoints = 0;

    [Header("Hit/Stun Settings")]
    public float StunDuration = 1.5f; // Durasi karakter terjatuh/stun
    private bool isStunned = false;

    [Header("SFX")]
    public AudioClip ShootAudio;
    public AudioClip StepAudio;
    AudioSource PlayerAudio;

    [Header("Coin Pickup SFX")]
    public AudioClip coinPickupSound;
    public AudioSource audioSource;

    [Header("UI Gameplay")]
    public UIGameplayLogic uiGameplay;

    [Header("Kontrol Level")]
    public MazeLogic mazeLogic;

    // GABUNGKAN KODE START() MENJADI SATU SEPERTI INI:

void Start()
{
    rb = GetComponent<Rigidbody>();
    groundCheck = GetComponentInChildren<GroundCheck>();
    PlayerAudio = GetComponent<AudioSource>();

    anim = GetComponent<Animator>();
    if (anim == null)
        anim = GetComponentInChildren<Animator>();

    if (anim == null)
        Debug.LogError("Animator tidak ditemukan!");

    // --- LOGIC BARU ---
    // Cari MazeLogic secara otomatis jika belum terhubung
    if (mazeLogic == null)
    {
        // Cari objek yang memiliki script MazeLogic di scene
        mazeLogic = FindObjectOfType<MazeLogic>(); 
    }
    // -------------------

    rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    rb.interpolation = RigidbodyInterpolation.Interpolate;
    rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
}

   void FixedUpdate()
{
    Movement();
}


    void Movement()
    {
        // Karakter tidak bisa bergerak saat Stun/Terjatuh
        if (isStunned) return;
        
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");
        bool isMoving = (moveX != 0 || moveZ != 0);

        float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? runspeed : walkspeed;

        Vector3 camForward = camLogic.transform.forward;
        Vector3 camRight = camLogic.transform.right;
        camForward.y = 0;
        camRight.y = 0;
        camForward.Normalize();
        camRight.Normalize();

        Vector3 moveDir = (camForward * moveZ + camRight * moveX).normalized;

        if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, 1.2f))
            moveDir = Vector3.ProjectOnPlane(moveDir, hit.normal);

        if (moveDir != Vector3.zero && !Physics.Raycast(transform.position, moveDir, 0.6f))
            rb.MovePosition(rb.position + moveDir * currentSpeed * Time.deltaTime);

        if (isMoving && moveDir != Vector3.zero)
        {
            Quaternion targetRot = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, 0.1f);
        }

        bool isWalking = isMoving && !Input.GetKey(KeyCode.LeftShift);
        bool isRunning = isMoving && Input.GetKey(KeyCode.LeftShift);

        anim.SetBool("Walk", isWalking);
        anim.SetBool("Run", isRunning);
    }

    // ----------------------------------------------------
    // REWARD SYSTEM AND HIT LOGIC
    // ----------------------------------------------------
    
    // Dipanggil saat mengambil koin (+20 Pahala)
  // DI DALAM PlayerLogic.cs

public void AddScore(int amount)
{
    RewardPoints += amount;

    if (amount == 20)
    {
        CoinsCollected++;   // hanya ini, tanpa memanggil CheckCoinCompletion!
    }

    if (uiGameplay != null)
        uiGameplay.UpdateReward(RewardPoints);
}


    // Dipanggil saat terkena serangan musuh (Dosa +15, Pahala -15, Stun)
    public void OnHitByEnemy(int dosaAmount)
{
    if (isStunned) return;

    sinPoints += dosaAmount; // hanya dosa bertambah
    Debug.Log($"💥 Player kena serang! Dosa +{dosaAmount} | Total = {sinPoints}");

    if (uiGameplay != null)
    {
        uiGameplay.UpdateSinPoints(sinPoints);
    }

    // efek stun
    isStunned = true;
    anim.SetTrigger("FallDown");
    Invoke("ResetStun", StunDuration);
}


    private void ResetStun()
    {
        isStunned = false;
        // Opsional: Jika ada animasi pemulihan, bisa dipanggil di sini
        // anim.SetTrigger("Recover"); 
    }
    
    // Dipanggil untuk menambahkan Dosa TANPA efek Hit/Stun (misalnya dari kuis salah)
    public void AddSinPoints(int amount) 
    {
        sinPoints += amount; // Dosa bertambah +10 (dari kuis salah)
        Debug.Log("⚠ Player mendapat DOSA: +" + amount + " | Total = " + sinPoints);

        if (uiGameplay != null)
            uiGameplay.UpdateSinPoints(sinPoints);
    }
    // ----------------------------------------------------

    public void PlayCoinSound()
    {
        if (audioSource != null && coinPickupSound != null)
            audioSource.PlayOneShot(coinPickupSound);
    }

    public void Step()
    {
        if (PlayerAudio != null && StepAudio != null)
            PlayerAudio.PlayOneShot(StepAudio);
    }
}