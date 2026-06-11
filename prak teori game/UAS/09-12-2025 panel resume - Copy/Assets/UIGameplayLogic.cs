using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class UIGameplayLogic : MonoBehaviour
{
    [Header("Notification UI")]
    public GameObject NotificationPanel;

    [Header("Point UI")]
    public Text pointText;

    [Header("Press E UI")]
    public GameObject PressEPanel;

    [Header("Start Game Notif")]
    public GameObject StartGamePanel;
    public float startNotifDuration = 4f;

    [Header("Win / Lose UI")]
    public GameObject WinLosePanel;
    public Text ResultTitleText;
    public Text ResultScoreText;

    [Header("Exit Notification UI")]
public GameObject ExitNotificationPanel;

[Header("Pause Menu")]
public GameObject ControlPanel;
private bool isPaused = false;



    private int reward = 0;
    private int sin = 0;
    private bool winLoseActive = false;
    private bool gameplayFrozen = false;

    private CameraLogic camLogic;
    private Transform mainCamTransform;
    private Vector3 frozenCamPos;
    private Quaternion frozenCamRot;

    [Header("Dialog Penjaga")]
    public GameObject DialogPanel;
    public Text DialogText;
    // public Button NextButton;
    // public Button SkipButton;
    public float typingSpeed = 0.02f;

    private string[] dialogLines =
    {
        "Wahai pemuda, sebelum mencapai pintu keluar, kamu harus menjawab soal yang kuberikan.",
        "Setiap jawaban benar akan memberimu +20 poin, tetapi jawaban salah mengurangi 20 poinmu.",
        "Kamu dapat menjawab soal dengan menekan A, B, C, atau D.",
        "Semoga keberuntungan menyertaimu!"
    };

    private int dialogIndex = 0;
    private bool dialogActive = false;
    private bool isTyping = false;

    void Start()
    {
        camLogic = FindObjectOfType<CameraLogic>();
        if (Camera.main != null)
            mainCamTransform = Camera.main.transform;

        UpdatePointDisplay();

        if (StartGamePanel != null)
        {
            StartGamePanel.SetActive(true);
            Invoke(nameof(HideStartGamePanel), startNotifDuration);
        }

        DialogPanel.SetActive(false);
        PressEPanel.SetActive(false);
    }

    void Update()
    {
        if (winLoseActive)
        {
            if (Input.GetKeyDown(KeyCode.M)) BackToMenu();
            if (Input.GetKeyDown(KeyCode.N)) NextLevel();
        }
        if (Input.GetKeyDown(KeyCode.Escape))
    {
        if (!isPaused)
            PauseGame();
        else
            ResumeGame();
    }

        if (gameplayFrozen && mainCamTransform != null)
        {
            mainCamTransform.position = frozenCamPos;
            mainCamTransform.rotation = frozenCamRot;
        }
    }

    void HideStartGamePanel()
    {
        StartGamePanel.SetActive(false);
    }

    public void UpdateReward(int currentReward)
    {
        reward = currentReward;
        UpdatePointDisplay();
    }

    public void UpdateSinPoints(int sinPoints)
    {
        sin = sinPoints;
        UpdatePointDisplay();
    }

    private void UpdatePointDisplay()
    {
        pointText.text = (reward - sin).ToString();
    }

    public void ShowWinLosePanel(bool isWin, int score)
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        winLoseActive = true;
        Time.timeScale = 0f;

        NotificationPanel.SetActive(false);

        WinLosePanel.SetActive(true);
        ResultTitleText.text = isWin ? "YOU WIN" : "YOU LOSE";
        ResultScoreText.text = score.ToString();
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void NextLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Level2");
    }

    // ============== DIALOG SYSTEM ==============

    public void StartDialogPenjaga()
{
    FreezeGameplay(true);

    PressEPanel.SetActive(false);
    Cursor.visible = true;
    Cursor.lockState = CursorLockMode.None;

    DialogPanel.SetActive(true);
    dialogActive = true;

    dialogIndex = 0;

    StopAllCoroutines();         // <<< WAJIB!
    isTyping = true;             // <<< HARUS TRUE, supaya coroutine jalan normal
    DialogText.text = "";

    StartCoroutine(TypeDialogLine());
}


    IEnumerator TypeDialogLine()
{
    isTyping = true;
    DialogText.text = "";

    foreach (char c in dialogLines[dialogIndex])
    {
        if (!isTyping) yield break;  // hentikan kalau user tekan NEXT
        
        DialogText.text += c;
        yield return new WaitForSeconds(typingSpeed);
    }

    isTyping = false;
}


    public void NextDialog()
{
    if (isTyping)
    {
        isTyping = false; // hentikan ketik per huruf
        StopAllCoroutines();
        DialogText.text = dialogLines[dialogIndex]; // tampilkan langsung full
        return;
    }

    dialogIndex++;

    if (dialogIndex >= dialogLines.Length)
    {
        DialogPanel.SetActive(false);
        dialogActive = false;
        FreezeGameplay(false);

        QuizManager quiz = FindObjectOfType<QuizManager>();
        if (quiz != null) quiz.StartQuiz();
        return;
    }

    StopAllCoroutines();          // <<< HARUS
    isTyping = true;
    DialogText.text = "";         // <<< reset tulisan
    StartCoroutine(TypeDialogLine());
}


    public void SkipDialog()
    {
        StopAllCoroutines();
        isTyping = false;

        DialogPanel.SetActive(false);
        dialogActive = false;

        FreezeGameplay(false);

        QuizManager quiz = FindObjectOfType<QuizManager>();
        if (quiz != null) quiz.StartQuiz();
    }

    // ================== NOTIFICATION PANEL ==================

public void ShowNotificationPanel()
{
    if (NotificationPanel != null)
    {
        NotificationPanel.SetActive(true);
        Invoke(nameof(HideNotification), 5f);
    }
}

private void HideNotification()
{
    if (NotificationPanel != null)
        NotificationPanel.SetActive(false);
}

    // ================= FREEZE SYSTEM (STUN) =================

    public void FreezeGameplay(bool freeze)
    {
        gameplayFrozen = freeze;

        if (freeze && mainCamTransform != null)
        {
            frozenCamPos = mainCamTransform.position;
            frozenCamRot = mainCamTransform.rotation;
        }

        // Freeze Player
        PlayerLogic player = FindObjectOfType<PlayerLogic>();
        if (player != null)
            player.enabled = !freeze;

        // STUN ALL ENEMIES
        EnemyLogic[] enemies = FindObjectsOfType<EnemyLogic>();
        foreach (var e in enemies)
            e.isStunned = freeze;

        // Freeze Camera
        if (camLogic == null)
            camLogic = FindObjectOfType<CameraLogic>();

        if (camLogic != null)
            camLogic.enabled = !freeze;

        Cursor.visible = freeze;
        Cursor.lockState = freeze ? CursorLockMode.None : CursorLockMode.Locked;
    }

    // UI Press E
    public void ShowPressEPanel(bool show)
    {
        PressEPanel.SetActive(show);
    }

    public void OnQuizFinished()
{
    // Spawn pintu exit
    MazeLogic maze = FindObjectOfType<MazeLogic>();
    if (maze != null)
        maze.PlaceGate();

    // Tampilkan notifikasi
    ShowFindExitNotification();
}
public void ShowFindExitNotification()
{
    if (ExitNotificationPanel != null)
    {
        ExitNotificationPanel.SetActive(true);
        Invoke(nameof(HideExitNotification), 5f);
    }
    else
    {
        Debug.LogError("🛑 ExitNotificationPanel belum diassign di Inspector!");
    }
}

void HideExitNotification()
{
    if (ExitNotificationPanel != null)
        ExitNotificationPanel.SetActive(false);
}

      public void PauseGame()
    {
        // kalau panel pause belum di-assign, log biar ketahuan
        if (ControlPanel == null)
            Debug.LogWarning("ControlPanel belum di-assign di UIGameplayLogic!");

        isPaused = true;
        Time.timeScale = 0f;

        if (ControlPanel != null) ControlPanel.SetActive(true);

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void ResumeGame()
    {
        Debug.Log("RESUME CLICKED");

        isPaused = false;
        Time.timeScale = 1f;

        if (ControlPanel != null) ControlPanel.SetActive(false);

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void ReplayLevel()
    {
        Time.timeScale = 1f;
        isPaused = false;
        winLoseActive = false;

        SceneManager.LoadScene("Maze");
    }
}


