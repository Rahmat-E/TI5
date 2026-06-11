using UnityEngine;

public class aset : MonoBehaviour
{
    public int value = 20;

    private MazeLogic maze;   // cache 1x

    // void Start()
    // {
    //     GameObject mm = GameObject.Find("MazeManager");
    //     if (mm != null)
    //     {
    //         maze = mm.GetComponent<MazeLogic>();   // ini sekarang pasti RecursiveDFS
    //         Debug.Log("✅ aset.cs menemukan MazeLogic di MazeManager: " + maze);
    //     }
    //     else
    //     {
    //         Debug.LogError("❌ MazeManager tidak ditemukan!");
    //     }
    // }
// Di aset.cs - Start()
void Start()
{
    // Cari langsung tipe komponen, lebih umum dan tidak tergantung nama objek
    maze = FindObjectOfType<MazeLogic>(); 

    if (maze != null)
    {
        Debug.Log("✅ aset.cs menemukan MazeLogic: " + maze.gameObject.name);
    }
    else
    {
        Debug.LogError("❌ MazeLogic tidak ditemukan!");
    }
}
    private void OnTriggerEnter(Collider other)
{
    if (!other.CompareTag("Player"))
        return;

    PlayerLogic logic = other.GetComponent<PlayerLogic>();

    if (logic != null)
    {
        logic.AddScore(value);      // CoinsCollected ditambah di PlayerLogic ONLY
        logic.PlayCoinSound();
    }

    // MazeLogic cek coin
    if (maze != null)
        maze.CheckCoinCompletion();

    Destroy(gameObject);
}

}
