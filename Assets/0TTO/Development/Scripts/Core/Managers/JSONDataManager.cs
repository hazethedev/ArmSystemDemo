using System.IO;
using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-9)]
public class JSONDataManager : Singleton<JSONDataManager>
{
    [field: SerializeField] public string DataFileName { get; private set; } = "";
    [field: SerializeField] public bool Refresh { get; private set; } = false;

    private string m_Path;
    public DataModel Data { get; private set; }

    protected override void Awake()
    {
        base.Awake();

        PlayerPrefs.SetInt("EntryAnimDontPlay", 0);

        m_Path = Path.Combine(Application.persistentDataPath, DataFileName + ".json");
        Data = new DataModel();

        if (Refresh)
        {
            DeleteFile();
        }

        if (GetData() == null)
        {
            Data.SceneIndex = 1;
            Data.InGameLevel = 1;
            Data.TotalMoney = 0;
            Data.TotalGem = 0;
            Data.OnboardingDone = false;

            List<IncrementalData> incrementals = new List<IncrementalData>();

            incrementals.Add(new IncrementalData(IncrementalType.Income, 2));

            Data.IncrementalLevels = incrementals;
        }

        SaveData();
    }

    public DataModel GetData()
    {
        if (!File.Exists(m_Path))
            return null;

        string json = File.ReadAllText(m_Path);
        Data = JsonUtility.FromJson<DataModel>(json);

        return Data;
    }

    public void SaveData()
    {
        string json = JsonUtility.ToJson(Data, true);
        File.WriteAllText(m_Path, json);
    }

    public void DeleteFile()
    {
        if (File.Exists(m_Path))
        {
            File.Delete(m_Path);
        }
    }
}

[System.Serializable]
public class DataModel
{
    public int SceneIndex;
    public int InGameLevel;
    public int TotalMoney;
    public int TotalGem;
    public bool OnboardingDone;
    public List<IncrementalData> IncrementalLevels;
}

[System.Serializable]
public class IncrementalData
{
    public IncrementalType Type;
    public int Level;

    public IncrementalData(IncrementalType type, int level = 1)
    {
        Type = type;
        Level = level;
    }
}