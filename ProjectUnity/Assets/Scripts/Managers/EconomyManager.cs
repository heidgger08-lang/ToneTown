using System;
using UnityEngine;

// Controla toda a economia.
public class EconomyManager : MonoBehaviour
{
    public static EconomyManager Instance;

    public static event Action<int> OnMoneyChanged;

    [Header("Economia")]
    [SerializeField] private int money = 5000;
    [SerializeField] private int maxMoney = 10000000;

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
        }
    }

    public void ResetMoney()
    {
        money = 5000;

        OnMoneyChanged?.Invoke(money);

        Debug.Log("Dinheiro reiniciado para R$ 5.000.");
    }

    private void Start()
    {
        // Sempre começa uma nova sessão com o dinheiro inicial.
        OnMoneyChanged?.Invoke(money);
    }

    // Adiciona dinheiro.
    public void AddMoney(int amount)
    {
        money += amount;
        money = Mathf.Min(money, maxMoney);

        Debug.Log($"Recebeu R$ {amount}");
        Debug.Log($"Dinheiro atual: R$ {money}");

        OnMoneyChanged?.Invoke(money);

        SaveMoney();
    }

    // Remove dinheiro.
    public bool SpendMoney(int amount)
    {
        if (money < amount)
        {
            Debug.Log("Dinheiro insuficiente.");
            return false;
        }

        money -= amount;

        Debug.Log($"Gastou R$ {amount}");
        Debug.Log($"Dinheiro atual: R$ {money}");

        OnMoneyChanged?.Invoke(money);

        SaveMoney();

        return true;
    }

    // Salva o dinheiro para manter o registro atualizado.
    // Porém, não carregamos esse valor ao iniciar uma nova sessão.
    private void SaveMoney()
    {
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.SaveMoney(money);
        }
    }

    public int GetMoney()
    {
        return money;
    }

    public int GetMaxMoney()
    {
        return maxMoney;
    }
}