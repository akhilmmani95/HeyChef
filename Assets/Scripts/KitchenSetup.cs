using UnityEngine;

/// <summary>
/// Attach this to an empty GameObject called "KitchenSetup".
/// It builds the kitchen floor, walls, and placeholder station meshes
/// using Unity primitives so the game is immediately playable without art assets.
///
/// All stations are color-coded:
///   Refrigerator = cyan, Table = green, Stove = red,
///   Windows = yellow, Trash = orange, Player = white
/// </summary>
public class KitchenSetup : MonoBehaviour
{
    [Header("Prefab References (assign in Inspector)")]
    public GameObject playerPrefab;
    public GameObject refrigeratorPrefab;
    public GameObject choppingTablePrefab;
    public GameObject stovePrefab;
    public GameObject customerWindowPrefab;
    public GameObject trashPrefab;

    [Header("Auto-build (leave false if scene is already built)")]
    public bool buildOnStart = true;

    void Start()
    {
        if (!buildOnStart) return;
        BuildKitchen();
    }

    void BuildKitchen()
    {
        // ── Floor ───────────────────────────────────────────────
        CreateBox("Floor", new Vector3(0, -0.1f, 0), new Vector3(20, 0.2f, 14), Color.gray);

        // ── Walls ───────────────────────────────────────────────
        CreateBox("WallNorth", new Vector3(0,  1.5f, -7f), new Vector3(20, 3, 0.3f), new Color(0.8f,0.8f,0.8f));
        CreateBox("WallSouth", new Vector3(0,  1.5f,  7f), new Vector3(20, 3, 0.3f), new Color(0.8f,0.8f,0.8f));
        CreateBox("WallEast",  new Vector3(10, 1.5f,  0f), new Vector3(0.3f, 3, 14), new Color(0.8f,0.8f,0.8f));
        CreateBox("WallWest",  new Vector3(-10,1.5f,  0f), new Vector3(0.3f, 3, 14), new Color(0.8f,0.8f,0.8f));

        // ── Stations ────────────────────────────────────────────
        // Refrigerator — top right
        SpawnOrBuildStation(refrigeratorPrefab, "Refrigerator", new Vector3(7, 0.5f, -5), new Vector3(1.5f, 1, 1.5f), Color.cyan);
        // Chopping Table — center
        SpawnOrBuildStation(choppingTablePrefab, "ChoppingTable", new Vector3(2, 0.5f, -2), new Vector3(2, 1, 1.5f), Color.green);
        // Stove — center-lower
        SpawnOrBuildStation(stovePrefab, "Stove", new Vector3(2, 0.5f, 1), new Vector3(2, 1, 1.5f), Color.red);
        // Trash — bottom right
        SpawnOrBuildStation(trashPrefab, "Trash", new Vector3(7, 0.5f, 4), new Vector3(1, 1, 1), new Color(1f,0.5f,0f));

        // Customer Windows — left wall, 4 windows
        float[] windowZ = { -5f, -1.8f, 1.4f, 4.6f };
        for (int i = 0; i < 4; i++)
            SpawnOrBuildStation(customerWindowPrefab, $"Window{i+1}", new Vector3(-9f, 0.5f, windowZ[i]), new Vector3(0.5f, 1f, 1.5f), Color.yellow);

        // ── Player ──────────────────────────────────────────────
        if (playerPrefab != null)
            Instantiate(playerPrefab, new Vector3(0, 0.9f, 0), Quaternion.identity);
        else
            CreateBox("Player_Placeholder", new Vector3(0, 0.9f, 0), new Vector3(0.8f, 1.8f, 0.8f), Color.white);
    }

    private void SpawnOrBuildStation(GameObject prefab, string name, Vector3 pos, Vector3 scale, Color color)
    {
        if (prefab != null)
        {
            var obj = Instantiate(prefab, pos, Quaternion.identity);
            obj.name = name;
        }
        else
        {
            CreateBox(name, pos, scale, color);
        }
    }

    private GameObject CreateBox(string name, Vector3 pos, Vector3 scale, Color color)
    {
        var obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = name;
        obj.transform.position = pos;
        obj.transform.localScale = scale;
        obj.GetComponent<Renderer>().material.color = color;
        return obj;
    }
}
