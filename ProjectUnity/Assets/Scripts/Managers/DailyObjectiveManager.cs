using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Controla os objetivos do jogo.
public class DailyObjectiveManager : MonoBehaviour
{
    public static DailyObjectiveManager Instance;

    public static Action OnFirstPurchaseCompleted;

    [Header("UI")]
    [SerializeField] private TMP_Text objectiveText;

    [Header("Objetivo de Vendas")]
    [SerializeField] private int salesGoal = 3;

    [Header("Fade")]
    [SerializeField] private float delayBeforeFade = 1f;
    [SerializeField] private float fadeDuration = 0.5f;

    private bool cleaningObjectiveCompleted = false;
    private bool counterObjectiveCompleted = false;
    private bool firstCustomerObjective = true;

    private int salesCount = 0;
    private int totalMoneyEarned = 0;

    private bool endGameStarted = false;

    // Controla se já iniciamos uma sessão de jogo.
    private static bool sessionInitialized = false;

    public static int FinalSalesCount;
    public static int FinalMoneyEarned;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        if (!sessionInitialized)
        {
            // Nova sessão: reinicia os objetivos.
            cleaningObjectiveCompleted = false;
            counterObjectiveCompleted = false;
            firstCustomerObjective = true;
            salesCount = 0;
            totalMoneyEarned = 0;

            SaveObjectives();

            sessionInitialized = true;

            Debug.Log("Nova sessão: objetivos reiniciados.");
        }
        else
        {
            // Troca de cena: recupera o progresso.
            LoadObjectives();
        }

        UpdateObjectiveText();

        if (counterObjectiveCompleted)
            OnFirstPurchaseCompleted?.Invoke();
    }

    // =========================
    // REINICIAR SESSÃO
    // =========================

    public static void ResetSession()
    {
        sessionInitialized = false;

        FinalSalesCount = 0;
        FinalMoneyEarned = 0;

        Debug.Log("Sessão de objetivos resetada.");
    }

    // =========================
    // CARREGAR OBJETIVOS
    // =========================

    private void LoadObjectives()
    {
        if (SaveManager.Instance == null)
        {
            Debug.LogWarning(
                "DailyObjectiveManager: SaveManager não encontrado."
            );

            return;
        }

        if (!SaveManager.Instance.SaveExists())
        {
            cleaningObjectiveCompleted = false;
            counterObjectiveCompleted = false;
            firstCustomerObjective = true;
            salesCount = 0;
            totalMoneyEarned = 0;

            return;
        }

        SaveManager.Instance.LoadObjectives(
            out cleaningObjectiveCompleted,
            out counterObjectiveCompleted,
            out firstCustomerObjective,
            out salesCount,
            out totalMoneyEarned
        );

        if (!counterObjectiveCompleted)
            firstCustomerObjective = true;

        Debug.Log("Objetivos carregados.");
    }

    // =========================
    // SALVAR OBJETIVOS
    // =========================

    private void SaveObjectives()
    {
        if (SaveManager.Instance == null)
        {
            Debug.LogWarning(
                "DailyObjectiveManager: SaveManager não encontrado."
            );

            return;
        }

        SaveManager.Instance.SaveObjectives(
            cleaningObjectiveCompleted,
            counterObjectiveCompleted,
            firstCustomerObjective,
            salesCount,
            totalMoneyEarned
        );
    }

    // =========================
    // ATUALIZAR TEXTO
    // =========================

    private void UpdateObjectiveText()
    {
        if (objectiveText == null)
        {
            Debug.LogWarning(
                "DailyObjectiveManager: Objective Text não atribuído."
            );

            return;
        }

        if (!cleaningObjectiveCompleted)
        {
            objectiveText.text =
                "☐ Limpe a loja";
        }
        else if (!counterObjectiveCompleted)
        {
            objectiveText.text =
                "☐ Compre um instrumento no jornal";
        }
        else if (firstCustomerObjective)
        {
            objectiveText.text =
                "☐ Atenda seu primeiro cliente";
        }
        else
        {
            UpdateSalesText();
        }
    }

    // =========================
    // PRIMEIRA LIMPEZA
    // =========================

    public void RegisterCleaningCompleted()
    {
        if (cleaningObjectiveCompleted)
            return;

        cleaningObjectiveCompleted = true;

        Debug.Log("Objetivo de limpeza concluído!");

        SaveObjectives();

        StartCoroutine(ShowPurchaseObjective());
    }

    private IEnumerator ShowPurchaseObjective()
    {
        yield return new WaitForSeconds(delayBeforeFade);

        yield return StartCoroutine(FadeOut());

        UpdateObjectiveText();

        yield return StartCoroutine(FadeIn());
    }

    // =========================
    // PRIMEIRA COMPRA
    // =========================

    public void RegisterPurchase()
    {
        if (!cleaningObjectiveCompleted || counterObjectiveCompleted)
            return;

        counterObjectiveCompleted = true;

        OnFirstPurchaseCompleted?.Invoke();

        objectiveText.text =
            "✓ Compre um instrumento no jornal";

        SaveObjectives();

        StartCoroutine(ShowFirstCustomerObjective());
    }

    private IEnumerator ShowFirstCustomerObjective()
    {
        yield return new WaitForSeconds(delayBeforeFade);

        yield return StartCoroutine(FadeOut());

        objectiveText.text =
            "☐ Atenda seu primeiro cliente";

        yield return StartCoroutine(FadeIn());
    }

    // =========================
    // REGISTRAR VENDA
    // =========================

    public void RegisterSale(int saleAmount)
    {
        if (endGameStarted)
            return;

        salesCount++;

        totalMoneyEarned += saleAmount;

        Debug.Log(
            $"Venda registrada: {salesCount}/{salesGoal}"
        );

        SaveObjectives();

        if (salesCount >= salesGoal)
        {
            UpdateSalesText();

            endGameStarted = true;

            StartCoroutine(EndGame());

            return;
        }

        if (firstCustomerObjective)
        {
            firstCustomerObjective = false;

            SaveObjectives();

            StartCoroutine(ShowSalesObjective());

            return;
        }

        UpdateSalesText();
    }

    private IEnumerator ShowSalesObjective()
    {
        yield return new WaitForSeconds(delayBeforeFade);

        yield return StartCoroutine(FadeOut());

        UpdateSalesText();

        yield return StartCoroutine(FadeIn());
    }

    private void UpdateSalesText()
    {
        if (objectiveText == null)
            return;

        objectiveText.text =
            $"☐ Venda {salesGoal} instrumentos. ({salesCount}/{salesGoal})";
    }

    // =========================
    // FINAL DO JOGO
    // =========================

    private IEnumerator EndGame()
    {
        yield return new WaitForSeconds(1.5f);

        FinalSalesCount = salesCount;
        FinalMoneyEarned = totalMoneyEarned;

        SceneManager.LoadScene("Credits");
    }

    // =========================
    // GETTERS
    // =========================

    public int GetSalesCount()
    {
        return salesCount;
    }

    public int GetTotalMoneyEarned()
    {
        return totalMoneyEarned;
    }

    public bool IsCleaningObjectiveCompleted()
    {
        return cleaningObjectiveCompleted;
    }

    // =========================
    // FADE
    // =========================

    private IEnumerator FadeOut()
    {
        if (objectiveText == null)
            yield break;

        Color originalColor = objectiveText.color;

        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;

            float alpha = Mathf.Lerp(
                1f,
                0f,
                timer / fadeDuration
            );

            objectiveText.color = new Color(
                originalColor.r,
                originalColor.g,
                originalColor.b,
                alpha
            );

            yield return null;
        }

        objectiveText.color = new Color(
            originalColor.r,
            originalColor.g,
            originalColor.b,
            0f
        );
    }

    private IEnumerator FadeIn()
    {
        if (objectiveText == null)
            yield break;

        Color color = objectiveText.color;

        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;

            float alpha = Mathf.Lerp(
                0f,
                1f,
                timer / fadeDuration
            );

            objectiveText.color = new Color(
                color.r,
                color.g,
                color.b,
                alpha
            );

            yield return null;
        }

        objectiveText.color = new Color(
            color.r,
            color.g,
            color.b,
            1f
        );
    }
}