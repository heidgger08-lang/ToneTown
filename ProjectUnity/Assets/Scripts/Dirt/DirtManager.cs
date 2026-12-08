using UnityEngine;

public class DirtManager : MonoBehaviour
{
    public static DirtManager Instance;

    private int totalDirt;
    private int cleanedDirt;

    public bool IsStoreClean => totalDirt > 0 && cleanedDirt >= totalDirt;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void RegisterDirt()
    {
        totalDirt++;
    }

    public void CleanDirt()
    {
        cleanedDirt++;

        Debug.Log($"Sujeiras limpas: {cleanedDirt}/{totalDirt}");

        if (IsStoreClean)
        {
            Debug.Log("A loja está completamente limpa!");

            if (DailyObjectiveManager.Instance != null)
            {
                DailyObjectiveManager.Instance.RegisterCleaningCompleted();
            }
        }
    }
}