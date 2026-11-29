using System;
using System.Collections.Generic;
using UnityEngine;

// Controla o estoque de instrumentos do jogador.
public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    [Header("Instrumentos do jogo")]
    [SerializeField] private InstrumentData[] allInstruments;

    // Guarda a quantidade de cada instrumento.
    private Dictionary<InstrumentData, int> inventory =
        new Dictionary<InstrumentData, int>();

    // Evento disparado quando o estoque muda.
    public static event Action OnInventoryChanged;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        LoadInventory();

        Debug.Log("===== INVENTÁRIO INICIAL =====");

        foreach (InstrumentData instrument in allInstruments)
        {
            if (instrument != null)
            {
                Debug.Log(
                    $"{instrument.instrumentName}: {GetQuantity(instrument)} unidades"
                );
            }
        }

        OnInventoryChanged?.Invoke();
    }

    // =========================
    // ADICIONAR INSTRUMENTO
    // =========================

    public void AddInstrument(InstrumentData instrument)
    {
        if (instrument == null)
        {
            Debug.LogWarning("InventoryManager: Instrumento inválido.");
            return;
        }

        if (inventory.ContainsKey(instrument))
        {
            inventory[instrument]++;
        }
        else
        {
            inventory.Add(instrument, 1);
        }

        Debug.Log(
            $"Estoque: {instrument.instrumentName} x{inventory[instrument]}"
        );

        OnInventoryChanged?.Invoke();

        SaveInventory();
    }

    // =========================
    // REMOVER INSTRUMENTO
    // =========================

    public bool RemoveInstrument(InstrumentData instrument)
    {
        if (instrument == null)
        {
            Debug.LogWarning("InventoryManager: Instrumento inválido.");
            return false;
        }

        if (!inventory.ContainsKey(instrument))
        {
            Debug.LogWarning(
                $"Não há {instrument.instrumentName} no estoque."
            );

            return false;
        }

        if (inventory[instrument] <= 0)
        {
            Debug.LogWarning(
                $"{instrument.instrumentName} está SOLD OUT."
            );

            return false;
        }

        inventory[instrument]--;

        Debug.Log(
            $"Estoque: {instrument.instrumentName} x{inventory[instrument]}"
        );

        OnInventoryChanged?.Invoke();

        SaveInventory();

        return true;
    }

    // =========================
    // CONSULTAR QUANTIDADE
    // =========================

    public int GetQuantity(InstrumentData instrument)
    {
        if (instrument == null)
        {
            return 0;
        }

        if (inventory.TryGetValue(instrument, out int quantity))
        {
            return quantity;
        }

        return 0;
    }

    // =========================
    // SALVAR INVENTÁRIO
    // =========================

    private void SaveInventory()
    {
        if (SaveManager.Instance == null)
        {
            Debug.LogWarning("InventoryManager: SaveManager não encontrado.");
            return;
        }

        List<InstrumentSaveData> savedInventory =
            new List<InstrumentSaveData>();

        foreach (KeyValuePair<InstrumentData, int> item in inventory)
        {
            InstrumentSaveData savedItem = new InstrumentSaveData();

            savedItem.instrumentName = item.Key.instrumentName;
            savedItem.quantity = item.Value;

            savedInventory.Add(savedItem);
        }

        SaveManager.Instance.SaveInventory(savedInventory);
    }

    // =========================
    // CARREGAR INVENTÁRIO
    // =========================

    private void LoadInventory()
    {
        if (SaveManager.Instance == null)
        {
            Debug.LogWarning("InventoryManager: SaveManager não encontrado.");
            return;
        }

        List<InstrumentSaveData> savedInventory =
            SaveManager.Instance.LoadInventory();

        if (savedInventory == null)
        {
            return;
        }

        inventory.Clear();

        foreach (InstrumentSaveData savedItem in savedInventory)
        {
            InstrumentData instrument = FindInstrument(savedItem.instrumentName);

            if (instrument == null)
            {
                Debug.LogWarning(
                    $"Instrumento não encontrado: {savedItem.instrumentName}"
                );

                continue;
            }

            if (savedItem.quantity > 0)
            {
                inventory[instrument] = savedItem.quantity;
            }
        }

        Debug.Log("Inventário carregado.");
    }

    // Procura o ScriptableObject pelo nome.
    private InstrumentData FindInstrument(string instrumentName)
    {
        foreach (InstrumentData instrument in allInstruments)
        {
            if (instrument != null &&
                instrument.instrumentName == instrumentName)
            {
                return instrument;
            }
        }

        return null;
    }
}