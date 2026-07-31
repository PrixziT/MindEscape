using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

public static class PlayerDataManager
{
    private static readonly string saveFilePath = Application.persistentDataPath + "/save_file.dat";
    public static PlayerData PlayerData { get; private set; }

    public static void CreateNewData()
    {
        PlayerData = new();
    }

    public static void SaveData()
    {
        using (FileStream stream = new(saveFilePath, FileMode.Create))
        {
            BinaryFormatter formatter = new();
            formatter.Serialize(stream, PlayerData);
        }
        Debug.Log("Data saved to: " + saveFilePath);
    }

    public static bool LoadData()
    {
        if (File.Exists(saveFilePath))
        {
            using (FileStream stream = new FileStream(saveFilePath, FileMode.Open))
            {
                BinaryFormatter formatter = new();
                PlayerData data = (PlayerData)formatter.Deserialize(stream);
                PlayerData = data;
                Debug.Log("Data loaded from: " + saveFilePath);
            }
            return true;
        }
        else
        {
            Debug.LogWarning("Save file not found.");
            CreateNewData();
            return false;
        }
    }

    public static void DeleteSave()
    {
        if (File.Exists(saveFilePath))
        {
            File.Delete(saveFilePath);
            Debug.Log("Save file deleted.");
        }
        else
        {
            Debug.LogWarning("No save file to delete.");
        }
    }
}
