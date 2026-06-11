using UnityEngine;

public class PenjagaLogic : MonoBehaviour
{
    public float interactDistance = 3f;

    private Transform player;
    private Animator anim;

    private bool playerNearby = false;
    private bool dialogStarted = false;

    private UIGameplayLogic ui;

    void Start()
    {
        // Cari player
        player = GameObject.FindWithTag("Player")?.transform;

        // Cari UI Gameplay
        ui = FindObjectOfType<UIGameplayLogic>();
        if (ui == null)
            Debug.LogError("❌ UIGameplayLogic TIDAK DITEMUKAN!");

        // Cari animator Penjaga
        anim = GetComponentInChildren<Animator>();
        if (anim == null)
            Debug.LogError("❌ Animator Penjaga tidak ditemukan!");
    }

    void Update()
    {
        if (player == null) return;

        float dist = Vector3.Distance(transform.position, player.position);

        // ========================================================
        //  PLAYER DALAM JARAK INTERAKSI
        // ========================================================
        if (dist <= interactDistance)
        {
            if (!playerNearby)
            {
                playerNearby = true;

                // Tampilkan panel "TEKAN E"
                if (ui != null)
                    ui.ShowPressEPanel(true);
            }

            // Pemain menekan E → mulai dialog
            if (Input.GetKeyDown(KeyCode.E) && !dialogStarted)
            {
                dialogStarted = true;

                if (ui != null)
                {
                    ui.ShowPressEPanel(false);
                    ui.StartDialogPenjaga();
                }

                // Nyalakan animasi bicara
                anim.SetBool("Talk", true);
            }
        }
        else
        {
            // ========================================================
            //  PLAYER MENJAUH
            // ========================================================
            playerNearby = false;

            if (ui != null)
                ui.ShowPressEPanel(false);

            anim.SetBool("Talk", false);
        }
    }
}
