using UnityEngine;

public class GateExit : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerLogic player = other.GetComponent<PlayerLogic>();
        if (player == null) return;

        int finalScore = player.RewardPoints - player.sinPoints;

        bool isWin = player.RewardPoints > player.sinPoints;

        // Ambil UI
        UIGameplayLogic ui = FindObjectOfType<UIGameplayLogic>();

        if (ui != null)
            ui.ShowWinLosePanel(isWin, finalScore);
    }
}
