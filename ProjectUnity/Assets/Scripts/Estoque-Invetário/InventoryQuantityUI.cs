using TMPro;
using UnityEngine;

// Atualiza os mostradores de quantidade de instrumentos na UI.
public class InventoryQuantityUI : MonoBehaviour
{
    [System.Serializable]
    public class InstrumentDisplay
    {
        [Header("Instrumento")]
        public InstrumentData instrument;

        [Header("Texto da quantidade")]
        public TMP_Text quantityText;
    }

    [Header("Mostradores")]
    [SerializeField] private InstrumentDisplay[] displays;

    private void OnEnable()
    {
        InventoryManager.OnInventoryChanged += UpdateQuantities;

        UpdateQuantities();
    }

    private void OnDisable()
    {
        InventoryManager.OnInventoryChanged -= UpdateQuantities;
    }

    private void UpdateQuantities()
    {
        if (InventoryManager.Instance == null)
            return;

        foreach (InstrumentDisplay display in displays)
        {
            if (display.instrument == null || display.quantityText == null)
                continue;

            int quantity = InventoryManager.Instance.GetQuantity(
                display.instrument
            );

            display.quantityText.text = "x" + quantity;
        }
    }
}