using System.Collections;
using System.Collections.Generic;
using UnityEngine.AI;
using UnityEngine;

public class MapLocation
{
    public int x;
    public int z;
    public MapLocation(int _x, int _z)
    {
        x = _x;
        z = _z;
    }
    public override string ToString(){
        return $"({x},{z})";
    }
}

public class MazeLogic : MonoBehaviour
{
    [Header("Pengaturan Ukuran Maze")]
    public int width = 30;
    public int depth = 30;
    public int scale = 6;
    public GameObject Enemy;
    public int EnemyCount;
    public NavMeshSurface surface;
    [Header("Prefab Tembok (Bisa Lebih dari Satu)")]
    // public GameObject[] Cube;
    public List<GameObject> Cube; 
    public int actualCoinCount = 0;  
    private bool[,] visited;
private System.Random rnd = new System.Random();


    [Header("Karakter Pemain")]
    public GameObject Character; // ✅ Tambahkan variabel karakter

    public byte[,] map;
    GameObject[,] BuildingList;

    [Header("Prefab Coin")]
    public GameObject Coin;
    public int CoinCount=0;
    public float CoinMinDistanceFromPlayer = 10f;
    public float EnemyMinDistanceFromPlayer = 10f;

[Header("Prefab Penjaga (OLD MAN)")]
public GameObject Penjaga;
public float PenjagaMinDistanceFromPlayer = 5f;

[Header("Prefab Gate (Exit)")]
public GameObject Gate;
public float GateMinDistanceFromPlayer = 10f;

// [Header("UI Notifikasi")]
// public GameObject notificationPanel; // <-- BARU: Hubungkan Panel Notifikasi UI di sini
private bool oldManSpawned = false; // <-- BARU: Flag agar Penjaga tidak di-spawn berulang kali





    public virtual void Start()
    {
        InstallasiMap();
        GenerateMaps();
        DrawMaps();
        PlaceCharacter();
        PlaceEnemy();
        PlaceCoin();
        surface.BuildNavMesh();
        if (Penjaga == null)
    Debug.LogError("❌ PENJAGA PREFAB DI INSPECTOR KOSONG!!!");
else
    Debug.Log("✅ Prefab Penjaga terisi: " + Penjaga.name);

    }
    void Update()
{
    if (Input.GetKeyDown(KeyCode.P))
    {
        Debug.Log("🧪 TEST SPAWN PENJAGA MANUAL");
        PlacePenjaga();
    }
}

public enum Direction { Up, Down, Left, Right }

void Shuffle(Direction[] dirs)
{
    for (int i = 0; i < dirs.Length - 1; i++)
    {
        int rand = rnd.Next(i, dirs.Length);
        Direction temp = dirs[i];
        dirs[i] = dirs[rand];
        dirs[rand] = temp;
    }
}
void RecursiveDFSGenerate(int x, int z)
{
    visited[x, z] = true;
    // map[x, z] = 0;
    map[x, z] = (byte)0;

    Direction[] dirs = new Direction[]
    {
        Direction.Up, Direction.Down, Direction.Left, Direction.Right
    };
    Shuffle(dirs);

    foreach (Direction dir in dirs)
    {
        int nx = x;
        int nz = z;

        switch (dir)
        {
            case Direction.Up: nz += 2; break;
            case Direction.Down: nz -= 2; break;
            case Direction.Left: nx -= 2; break;
            case Direction.Right: nx += 2; break;
        }

        if (nx <= 0 || nz <= 0 || nx >= width - 1 || nz >= depth - 1)
            continue;

        if (!visited[nx, nz])
        {
            // buka tembok di antaranya
            // map[(x + nx) / 2, (z + nz) / 2] = 0;
            map[(x + nx) / 2, (z + nz) / 2] = (byte)0;

            RecursiveDFSGenerate(nx, nz);
        }
    }
}

    public void InstallasiMap()
    {
        map = new byte[width, depth];
        for (int z = 0; z < depth; z++)
        {
            for (int x = 0; x < width; x++)
            {
                map[x, z] = 1; // 1 = tembok
            }
        }
    }

   public void GenerateMaps()
{
    // map = new int[width, depth];
    map = new byte[width, depth];

    visited = new bool[width, depth];

    // isi semua tembok
    for (int x = 0; x < width; x++)
        for (int z = 0; z < depth; z++)
            // map[x, z] = 1;
            map[x, z] = (byte)1;


    int startX = Random.Range(1, width - 2);
    int startZ = Random.Range(1, depth - 2);

    RecursiveDFSGenerate(startX, startZ);
}


    public void DrawMaps()
    {
        for (int z = 0; z < depth; z++)
        {
            for (int x = 0; x < width; x++)
            {
                if (map[x, z] == 1)
                {
                    Vector3 pos = new Vector3(x * scale, 0, z * scale);
                    // Vector3 pos = new Vector3(x * scale, 1f, z * scale);
                    GameObject wall = Instantiate(
                        Cube[Random.Range(0, Cube.Count)],
                        pos,
                        Quaternion.identity
                    );
                    wall.transform.localScale = new Vector3(scale, scale, scale);
                    wall.transform.position = pos;
                }
            }
        }
    }

    public int CountSquareNeighbours(int x, int z)
    {
        int count = 0;
        if (x <= 0 || x >= width - 1 || z <= 0 || z >= depth - 1)
            return 5;

        if (map[x - 1, z] == 0) count++;
        if (map[x + 1, z] == 0) count++;
        if (map[x, z + 1] == 0) count++;
        if (map[x, z - 1] == 0) count++;

        return count;
    }

    public virtual void PlaceCharacter()
    {
        if (Character == null)
        {
            // Coba cari karakter otomatis jika belum diassign
            Character = GameObject.FindWithTag("Player");
            if (Character == null)
            {
                Debug.LogWarning("❌ Character belum di-assign di Inspector dan tidak ditemukan Tag 'Player'.");
                return;
            }
        }

        bool playerSet = false;

        for (int i = 0; i < depth; i++)
        {
            for (int j = 0; j < width; j++)
            {
                int x = Random.Range(0, width);
                int z = Random.Range(0, depth);

                if (map[x, z] == 0 && !playerSet)
                {
                    Debug.Log("✅ Placing Character...");
                    playerSet = true;
                    // Character.transform.position = new Vector3(x * scale, 0, z * scale);
                    Character.transform.position = new Vector3(x * scale, 1f, z * scale);

                    return;
                }
            }
        }
    }

// Tambahkan di mana saja di dalam class MazeLogic
public void DebugCall(string caller)
{
    // Cek apakah instansi ini memiliki penjaga yang terisi
    bool isPenjagaNull = Penjaga == null; 
    
    // Tampilkan nama objek instansi ini
    Debug.Log($"[DEBUG MAZELOGIC] Dipanggil oleh: {caller}. Status Penjaga di objek '{gameObject.name}': {(isPenjagaNull ? "❌ NULL" : "✅ TERISI")}");

    if (isPenjagaNull)
    {
        Debug.LogError("⚠️ Instansi MazeLogic ini NULL! Ini yang dipanggil koin!");
    }
}
public virtual void PlaceEnemy()
{
    int enemySet = 0;
    List<Vector3> enemyPositions = new List<Vector3>();

    for (int i = 0; i < depth; i++)
    {
        for (int j = 0; j < width; j++)
        {
            int x = Random.Range(0, width);
            int z = Random.Range(0, depth);

            if (map[x, z] != 0) continue;
            if (enemySet >= EnemyCount) return;

            // Vector3 pos = new Vector3(x * scale, 0, z * scale);
            Vector3 pos = new Vector3(x * scale, 1f, z * scale);


            // ❌ Jangan spawn dekat player
            if (Vector3.Distance(pos, Character.transform.position) < EnemyMinDistanceFromPlayer)
                continue;

            // ❌ Jangan spawn dekat enemy lain
            bool tooClose = false;
            foreach (var ePos in enemyPositions)
            {
                if (Vector3.Distance(pos, ePos) < EnemyMinDistanceFromPlayer)
                {
                    tooClose = true;
                    break;
                }
            }
            if (tooClose) continue;

            // 🟢 Lolos semua cek → spawn
            Instantiate(Enemy, pos, Quaternion.identity);
            enemyPositions.Add(pos);

            enemySet++;
        }
    }
}

public virtual void PlaceCoin()
{
    if (Coin == null)
    {
        Debug.LogWarning("❌ Prefab Coin belum di-assign di Inspector!");
        return;
    }
    // ... (cek Character)

    // 🔥 DEKLARASI COINSET HARUS DI AWAL METHOD
    int coinSet = 0; 
    int attempt = 0;

    while (coinSet < CoinCount && attempt < 5000)
    {
        int x = Random.Range(1, width - 1);
        int z = Random.Range(1, depth - 1);
        attempt++;

        if (map[x, z] != 0) continue;

        Vector3 pos = new Vector3(x * scale, 0.5f, z * scale);

        float distance = Vector3.Distance(pos, Character.transform.position);
        if (distance < CoinMinDistanceFromPlayer) continue;

        Instantiate(Coin, pos, Quaternion.identity);
        Debug.Log($"🪙 Coin spawned at {x},{z} (Distance: {distance})");

        coinSet++;
    }

    actualCoinCount = coinSet; 

    if (coinSet == 0)
        Debug.LogWarning("⚠️ Gagal menemukan lokasi lorong yang cukup jauh untuk spawn coin!");
    else
        Debug.Log($"🎉 Total {actualCoinCount} koin berhasil di-spawn!"); // Output yang lebih jelas
}
public virtual void PlaceGate()
{
    if (Gate == null)
    {
        Debug.LogWarning("❌ Prefab Gate belum di-assign!");
        return;
    }

    int attempts = 0;

    while (attempts < 5000)
    {
        attempts++;

        int x = Random.Range(1, width - 1);
        int z = Random.Range(1, depth - 1);

        if (map[x, z] != 0) continue;

        // Vector3 pos = new Vector3(x * scale, 0, z * scale);
        Vector3 pos = new Vector3(x * scale, 1f, z * scale);


        // Jangan spawn dekat player
        float dist = Vector3.Distance(pos, Character.transform.position);
        if (dist < GateMinDistanceFromPlayer) continue;

        Instantiate(Gate, pos, Quaternion.identity);
        Debug.Log("🚪 Gate Spawned at: " + pos);
        return;
    }

    Debug.LogWarning("⚠ Tidak menemukan lokasi untuk spawn Gate!");
}

public void QuizSelesai(bool lulus)
{
    Debug.Log("Quiz selesai! Lulus = " + lulus);

    // Spawn gate dekat penjaga
    FindObjectOfType<MazeLogic>().PlaceGate();
}


public void CheckCoinCompletion()
{
    // 1. Guard Clause: Jika Old Man sudah di-spawn, jangan cek lagi
    if (oldManSpawned) 
    {
        Debug.Log("🔒 Cek koin dibatalkan: Penjaga sudah muncul.");
        return;
    }

    // 2. Dapatkan reference PlayerLogic. Menggunakan FindObjectOfType lebih aman
    PlayerLogic player = FindObjectOfType<PlayerLogic>(); 
    
    if (player == null) 
    {
        Debug.LogError("❌ PlayerLogic tidak ditemukan di Scene!");
        return;
    }

    int coinsCollected = player.CoinsCollected;
    Debug.Log($"🔎 Coin Check: Terkumpul: {coinsCollected} / Total Target: {actualCoinCount}"); 

    if (coinsCollected >= actualCoinCount && actualCoinCount > 0)
    {
        Debug.Log("🎉 KONDISI TERCAPAI! Memanggil Notifikasi dan Spawn Penjaga.");
        
        // A. Tampilkan Notifikasi
        UIGameplayLogic ui = FindObjectOfType<UIGameplayLogic>();
if (ui != null)
{
    ui.ShowNotificationPanel();
}
else
{
    Debug.LogError("❌ UIGameplayLogic tidak ditemukan!");
}

        
        // B. Spawn Old Man (Penjaga)
        PlacePenjaga();
        oldManSpawned = true; // Tandai bahwa Penjaga sudah muncul
    }
}

// public virtual void PlacePenjaga()
// {
//     Debug.Log("⚡ PlacePenjaga() DIPANGGIL!");

//     if (Penjaga == null)
//     {
//         Debug.LogError("❌ Penjaga PREFAB = NULL !!!!!");
//         return;
//     }

//     int attempts = 0;

//     while (attempts < 5000)
//     {
//         attempts++;

//         int x = Random.Range(1, width - 1);
//         int z = Random.Range(1, depth - 1);

//         // cek tile
//         if (map[x, z] != 0)
//         {
//             // Debug.Log("❌ Bukan lorong");
//             continue;
//         }

//         Vector3 pos = new Vector3(x * scale, 1f, z * scale);

//         float dist = Vector3.Distance(pos, Character.transform.position);

//         if (dist < PenjagaMinDistanceFromPlayer)
//         {
//             // Debug.Log("❌ Terlalu dekat player");
//             continue;
//         }

//         Debug.Log($"🧓 SPAWN PENJAGA DI {pos}");

//         Instantiate(Penjaga, pos, Quaternion.identity);
//         return;
//     }

//     Debug.LogError("❌ TIDAK MENEMUKAN TEMPAT UNTUK SPAWN PENJAGA!");
// }
public virtual void PlacePenjaga()
{
    Debug.Log("⚡ PlacePenjaga() DIPANGGIL!");

    if (Penjaga == null)
    {
        Debug.LogError("❌ Penjaga PREFAB = NULL !!!!!");
        return;
    }

    int attempts = 0;

    while (attempts < 5000)
    {
        attempts++;

        int x = Random.Range(1, width - 1);
        int z = Random.Range(1, depth - 1);

        if (map[x, z] != 0) continue;

        Vector3 pos = new Vector3(x * scale, 3f, z * scale);

        float dist = Vector3.Distance(pos, Character.transform.position);
        if (dist < PenjagaMinDistanceFromPlayer) continue;

        // 🔥 RAYCAST TURUNKAN KARAKTER KE TANAH
        if (Physics.Raycast(pos, Vector3.down, out RaycastHit hit, 10f))
        {
            pos = hit.point;  // posisi tepat di lantai
        }

        Instantiate(Penjaga, pos, Quaternion.identity);
        Debug.Log($"🧓 Penjaga Spawned at: {pos}");
        return;
    }

    Debug.LogError("❌ TIDAK MENEMUKAN TEMPAT UNTUK SPAWN PENJAGA!");
}



}
