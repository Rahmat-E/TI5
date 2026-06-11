using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class QuizManager : MonoBehaviour
{
    public GameObject quizPanel;
    public TMP_Text questionText;
    public Button[] optionButtons;

    public List<Question> questions;
    private List<Question> quizOrder = new List<Question>();

    int currentIndex = 0;

    // 👉 Ambil referensi Player & Maze
    private PlayerLogic player;
    private MazeLogic maze;
    
    [Header("SFX Quiz")]
    public AudioSource audioSource;
    public AudioClip correctSound;
    public AudioClip wrongSound;

    private bool quizCompleted = false;
    
    // --- Konstanta Poin Kuis (Sesuai tabel) ---
    private const int REWARD_QUIZ_CORRECT = 20; // Pahala bertambah +20
    private const int SIN_QUIZ_WRONG = 10;      // Dosa bertambah +10

    void Start()
    {
        quizPanel.SetActive(false);

        // 👉 Ambil referensi player & maze
        player = FindObjectOfType<PlayerLogic>();
        maze   = FindObjectOfType<MazeLogic>();
    }

    void Update()
    {
        if (quizPanel == null || !quizPanel.activeSelf)
            return;

        if (Input.GetKeyDown(KeyCode.A)) Answer(0);
        if (Input.GetKeyDown(KeyCode.B)) Answer(1);
        if (Input.GetKeyDown(KeyCode.C)) Answer(2);
        if (Input.GetKeyDown(KeyCode.D)) Answer(3);
    }

    public void StartQuiz()
    {
        // ❌ Kalau sudah pernah selesai, jangan mulai lagi
        if (quizCompleted)
        {
            Debug.Log("❗ Quiz sudah pernah selesai, tidak bisa diulang.");
            return;
        }

        quizPanel.SetActive(true);
        Time.timeScale = 0f;

        quizOrder.Clear();
        quizOrder.AddRange(questions);

        Shuffle();
        currentIndex = 0;
        ShowQuestion();
    }


    void ShowQuestion()
    {
        Question q = quizOrder[currentIndex];
        questionText.text = q.questionText;

        for (int i = 0; i < optionButtons.Length; i++)
        {
            Button btn = optionButtons[i];

            if (i < q.options.Length)
            {
                btn.gameObject.SetActive(true);

                TMP_Text label = btn.GetComponentInChildren<TMP_Text>();
                label.text = q.options[i];

                int idx = i;
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(() => Answer(idx));
            }
            else
            {
                btn.gameObject.SetActive(false);
            }
        }
    }

    // 🔥 PERBAIKAN DI FUNGSI ANSWER 🔥
    void Answer(int index)
    {
        Question q = quizOrder[currentIndex];

        if (index == q.correctIndex)
        {
            Debug.Log("✔ BENAR! +" + REWARD_QUIZ_CORRECT + " Reward");
            
            // ✅ KUIS BENAR: Panggil AddScore untuk Pahala +20
            player.AddScore(REWARD_QUIZ_CORRECT); 

            // 🔊 mainkan suara benar
            if (audioSource != null && correctSound != null)
                audioSource.PlayOneShot(correctSound);
        }
        else
        {
            Debug.Log("❌ SALAH! +" + SIN_QUIZ_WRONG + " Dosa");
            
            // ❌ KUIS SALAH: Panggil AddSinPoints untuk Dosa +10
            // Ini adalah nama fungsi yang benar setelah perbaikan di PlayerLogic
            player.AddSinPoints(SIN_QUIZ_WRONG); 

            // 🔊 mainkan suara salah
            if (audioSource != null && wrongSound != null)
                audioSource.PlayOneShot(wrongSound);
        }

        currentIndex++;

        if (currentIndex < quizOrder.Count)
            ShowQuestion();
        else
            FinishQuiz();
    }


 void FinishQuiz()
{
    quizPanel.SetActive(false);
    Time.timeScale = 1f;

    quizCompleted = true;

    // Spawn EXIT gate
    if (maze != null)
        maze.PlaceGate();

    // 🔥 MUNCULKAN NOTIF SETELAH DELAY 1.5 DETIK
    StartCoroutine(ShowExitNotifWithDelay());
}

IEnumerator ShowExitNotifWithDelay()
{
    yield return new WaitForSeconds(2.5f); // << Atur delay disini (detik)

    UIGameplayLogic ui = FindObjectOfType<UIGameplayLogic>();
    if (ui != null)
        ui.ShowFindExitNotification();
    else
        Debug.LogError("❌ UIGameplayLogic tidak ditemukan!");
    
    ProcessGameOutcome();
}



    void ProcessGameOutcome()
    {
        // 🚨 Placeholder: Di sini Anda akan menjalankan logic untuk
        // menampilkan layar WINNER atau FAILED berdasarkan RewardPoints dan SinPoints.
        Debug.Log("Quiz Selesai. Proses hasil akhir game dimulai...");
        // Misalnya, panggil: FindObjectOfType<GameManager>().CheckWinCondition(player.RewardPoints, player.sinPoints);
    }


    void Shuffle()
    {
        for (int i = 0; i < quizOrder.Count; i++)
        {
            int r = Random.Range(i, quizOrder.Count);
            (quizOrder[i], quizOrder[r]) = (quizOrder[r], quizOrder[i]);
        }
    }
}