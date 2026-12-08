using System.IO;
using System.Collections.Generic;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;

    private string savePath;
    private SaveData currentSave;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        savePath = Path.Combine(
            Application.persistentDataPath,
            "ToneTownSave.json"
        );

        LoadGame();

        Debug.Log($"Save localizado em: {savePath}");
    }

    public void LoadGame()
    {
        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);

            currentSave = JsonUtility.FromJson<SaveData>(json);

            if (currentSave == null)
            {
                currentSave = new SaveData();
            }

            // Evita listas nulas em saves antigos.
            if (currentSave.inventory == null)
            {
                currentSave.inventory = new List<InstrumentSaveData>();
            }

            Debug.Log("Save carregado com sucesso!");
        }
        else
        {
            currentSave = new SaveData();

            Debug.Log("Nenhum save encontrado. Novo jogo.");
        }
    }

    private void WriteSave()
    {
        string json = JsonUtility.ToJson(currentSave, true);

        File.WriteAllText(savePath, json);

        Debug.Log("Jogo salvo com sucesso!");
    }

    // =========================
    // ECONOMIA
    // =========================

    public void SaveMoney(int money)
    {
        currentSave.money = money;
        WriteSave();
    }

    public int LoadMoney()
    {
        return currentSave.money;
    }

    // =========================
    // INVENTÁRIO
    // =========================

    public void SaveInventory(List<InstrumentSaveData> inventory)
    {
        currentSave.inventory = inventory;
        WriteSave();
    }

    public List<InstrumentSaveData> LoadInventory()
    {
        return currentSave.inventory;
    }

    // =========================
    // OBJETIVOS
    // =========================

    public void SaveObjectives(
        bool cleaningObjectiveCompleted,
        bool counterObjectiveCompleted,
        bool firstCustomerObjective,
        int salesCount,
        int totalMoneyEarned)
    {
        currentSave.cleaningObjectiveCompleted = cleaningObjectiveCompleted;
        currentSave.counterObjectiveCompleted = counterObjectiveCompleted;
        currentSave.firstCustomerObjective = firstCustomerObjective;
        currentSave.salesCount = salesCount;
        currentSave.totalMoneyEarned = totalMoneyEarned;

        WriteSave();
    }

    public void LoadObjectives(
        out bool cleaningObjectiveCompleted,
        out bool counterObjectiveCompleted,
        out bool firstCustomerObjective,
        out int salesCount,
        out int totalMoneyEarned)
    {
        cleaningObjectiveCompleted = currentSave.cleaningObjectiveCompleted;
        counterObjectiveCompleted = currentSave.counterObjectiveCompleted;
        firstCustomerObjective = currentSave.firstCustomerObjective;
        salesCount = currentSave.salesCount;
        totalMoneyEarned = currentSave.totalMoneyEarned;
    }

    // =========================
    // UTILIDADES
    // =========================

    public bool SaveExists()
    {
        return File.Exists(savePath);
    }

    public void DeleteSave()
    {
        if (File.Exists(savePath))
        {
            File.Delete(savePath);
        }

        currentSave = new SaveData();

        Debug.Log("Save apagado e dados reiniciados.");
    }

    public static void DeleteSaveFile()
    {
        string path = Path.Combine(
            Application.persistentDataPath,
            "ToneTownSave.json"
        );

        Debug.Log("=== RESET NEW GAME ===");
        Debug.Log("Caminho do save: " + path);
        Debug.Log("Save existia antes? " + File.Exists(path));

        if (File.Exists(path))
        {
            File.Delete(path);
            Debug.Log("Arquivo antigo foi deletado!");
        }

        Debug.Log("Save existe depois? " + File.Exists(path));

        if (Instance != null)
        {
            Instance.currentSave = new SaveData();
            Debug.Log("CurrentSave da instância também foi resetado!");
        }
        else
        {
            Debug.Log("SaveManager Instance é NULL no Menu!");
        }

        Debug.Log("=== RESET TERMINADO ===");
    }
}