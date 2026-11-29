using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void StartGame()
    {
        // Apaga completamente o save anterior,
        // mesmo que o SaveManager não esteja na tela inicial.
        SaveManager.DeleteSaveFile();

        // Reinicia o dinheiro.
        if (EconomyManager.Instance != null)
        {
            EconomyManager.Instance.ResetMoney();
        }

        // Reinicia os objetivos.
        DailyObjectiveManager.ResetSession();

        // Inicia uma nova partida.
        SceneManager.LoadScene("MainScene");
    }
}