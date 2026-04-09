// Skeleton for Save/Load System (SaveSystem.cs):
// This one uses a simple JSON (JavaScript Object Notation) approach which is more suitable for Sprint 1.

using UnityEngine;
using System.IO;

[System.Serializable]
public class PlayerData
{
    public int health;
    public float[] position = new float[3];
}

public static class SaveSystem
{
    private static string path = Application.persistentDataPath + "/player.json";

    public static void SavePlayer(int health, Vector3 pos)
    {
        PlayerData data = new PlayerData();
        data.health = health;
        data.position[0] = pos.x;
        data.position[1] = pos.y;
        data.position[2] = pos.z;

        string json = JsonUtility.ToJson(data);
        File.WriteAllText(path, json);
        Debug.Log("Saved to: " + path);
    }
}