
using UnityEngine;

public class CustomerTableSpawnManager : MonoBehaviour
{
    [Header("Table Spawn Points")]
    [SerializeField] private Transform[] tableSpawnPoints;

    private bool[] occupiedPoints;

    private void Awake()
    {
        if (tableSpawnPoints == null || tableSpawnPoints.Length == 0)
        {
            Debug.LogError("Aucun SpawnPoint de table assigné !");
            return;
        }

        occupiedPoints = new bool[tableSpawnPoints.Length];
    }

    public bool TryReserveTable(out int index, out Transform point)
    {
        index = -1;
        point = null;

        if (occupiedPoints == null)
            return false;

        for (int i = 0; i < tableSpawnPoints.Length; i++)
        {
            if (tableSpawnPoints[i] == null || occupiedPoints[i])
                continue;

            occupiedPoints[i] = true;
            index = i;
            point = tableSpawnPoints[i];

            return true;
        }

        return false;
    }

    public void ReleaseTable(int index)
    {
        if (occupiedPoints == null)
            return;

        if (index < 0 || index >= occupiedPoints.Length)
            return;

        occupiedPoints[index] = false;

        Debug.Log("SpawnPoint de table libéré : " + index);
    }
}
