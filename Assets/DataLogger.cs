using UnityEngine;
using System.IO;
using System.Collections.Generic;

public class DataLogger : MonoBehaviour
{
    // --- Variables de suivi ---
    private int totalClicks = 0;
    private float timeInScene = 0f;
    private float positionLogInterval = 2f;
    private float nextPositionLog = 0f;

    private GameObject player;

    [System.Serializable]
    public class LogEntry
    {
        public string type;
        public string objectName;
        public float time;
        public float posX, posY, posZ;
    }

    private List<LogEntry> logEntries = new List<LogEntry>();

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        Debug.Log("DataLogger initialisé !");
        Debug.Log("📁 Fichier JSON ici : " + Application.persistentDataPath);
    }

    void Update()
    {
        timeInScene += Time.deltaTime;

        if (Time.time >= nextPositionLog)
        {
            nextPositionLog = Time.time + positionLogInterval;
            LogPosition();
        }

        // Appuie sur F5 pour sauvegarder
        if (Input.GetKeyDown(KeyCode.F5))
        {
            SaveData();
            Debug.Log("✅ Sauvegardé ! Chemin : " + Application.persistentDataPath);
        }
    }

    public void LogClick(string objectName)
    {
        totalClicks++;

        LogEntry entry = new LogEntry();
        entry.type = "click";
        entry.objectName = objectName;
        entry.time = timeInScene;

        if (player != null)
        {
            entry.posX = player.transform.position.x;
            entry.posY = player.transform.position.y;
            entry.posZ = player.transform.position.z;
        }

        logEntries.Add(entry);
        Debug.Log($"[LOG] Clic #{totalClicks} sur {objectName} à t={timeInScene:F1}s");
    }

    private void LogPosition()
    {
        if (player == null) return;

        LogEntry entry = new LogEntry();
        entry.type = "position";
        entry.objectName = "Player";
        entry.time = timeInScene;
        entry.posX = player.transform.position.x;
        entry.posY = player.transform.position.y;
        entry.posZ = player.transform.position.z;

        logEntries.Add(entry);
    }

    void OnApplicationQuit()
    {
        SaveData();
    }

    public void SaveData()
    {
        LogEntry sessionEntry = new LogEntry();
        sessionEntry.type = "session_end";
        sessionEntry.objectName = "Session";
        sessionEntry.time = timeInScene;
        logEntries.Add(sessionEntry);

        SessionData session = new SessionData();
        session.totalClicks = totalClicks;
        session.totalTime = timeInScene;
        session.entries = logEntries;

        string json = JsonUtility.ToJson(session, true);
        string path = Application.persistentDataPath + "/session_data.json";
        File.WriteAllText(path, json);

        Debug.Log($"💾 Sauvegardé dans : {path}");
        Debug.Log($"Total clics : {totalClicks} | Temps : {timeInScene:F1}s");
    }

    [System.Serializable]
    public class SessionData
    {
        public int totalClicks;
        public float totalTime;
        public List<LogEntry> entries;
    }
}