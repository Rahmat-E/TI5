using System.Collections;
using System.Collections.Generic;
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
    public int EnemyCount=3;

    [Header("Prefab Tembok (Bisa Lebih dari Satu)")]
    public GameObject[] Cube;

    [Header("Karakter Pemain")]
    public GameObject Character; // ✅ Tambahkan variabel karakter

    protected byte[,] map;

    public virtual void Start()
    {
        InstallasiMap();
        GenerateMaps();
        DrawMaps();
        PlaceCharacter();
        PlaceEnemy();
    }

    // Inisialisasi map (semua tembok dulu)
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

    // Membuat lorong secara acak
    public virtual void GenerateMaps()
    {
        for (int z = 0; z < depth; z++)
        {
            for (int x = 0; x < width; x++)
            {
                if (Random.Range(0, 100) < 50)
                    map[x, z] = 0; // 0 = lorong
            }
        }
    }

    // Menggambar maze berdasarkan map
    public void DrawMaps()
    {
        for (int z = 0; z < depth; z++)
        {
            for (int x = 0; x < width; x++)
            {
                if (map[x, z] == 1)
                {
                    Vector3 pos = new Vector3(x * scale, 0, z * scale);
                    GameObject wall = Instantiate(
                        Cube[Random.Range(0, Cube.Length)],
                        pos,
                        Quaternion.identity
                    );
                    wall.transform.localScale = new Vector3(scale, scale, scale);
                    wall.transform.position = pos;
                }
            }
        }
    }

    // Hitung tetangga (digunakan untuk logika maze lanjutan)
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

    // Tempatkan karakter di posisi acak yang merupakan lorong (bukan tembok)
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
                    Character.transform.position = new Vector3(x * scale, 0, z * scale);
                    return;
                }
            }
        }
    }

    public virtual void PlaceEnemy()
{
    if (Enemy == null)
    {
        Debug.LogWarning("❌ Prefab Enemy belum di-assign di Inspector!");
        return;
    }

    int enemySet = 0;
    int attempt = 0;

    while (enemySet < EnemyCount && attempt < 5000)
    {
        int x = Random.Range(1, width - 1);
        int z = Random.Range(1, depth - 1);
        attempt++;

        if (map[x, z] == 0)
        {
            Vector3 pos = new Vector3(x * scale, 1.0f, z * scale); // 🟢 lebih tinggi sedikit
            Instantiate(Enemy, pos, Quaternion.identity);
            Debug.Log($"🧟 Enemy spawned at {x},{z}");
            enemySet++;
        }
    }

    if (enemySet == 0)
        Debug.LogWarning("⚠️ Gagal menemukan lokasi kosong untuk spawn enemy!");
}

}
