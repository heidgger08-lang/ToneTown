using UnityEngine;
using System.Linq;

public class RecommendationUI : MonoBehaviour
{
    [Header("Painel")]
    [SerializeField] private GameObject recommendationPanel;

    private NPCController currentNPC;

    private bool isOpen;

    // Abre o painel de recomendação.
    public void OpenRecommendation(NPCController npc)
    {
        if (npc == null)
            return;

        currentNPC = npc;

        recommendationPanel.SetActive(true);

        isOpen = true;

        Debug.Log("Painel de recomendação aberto.");
    }

    // Fecha o painel sem finalizar o atendimento.
    public void CloseRecommendation()
    {
        recommendationPanel.SetActive(false);

        isOpen = false;

        Debug.Log(">>> PAINEL FECHADO | isOpen = " + isOpen);
    }

    // Retorna se o painel está aberto.
    public bool IsOpen()
    {
        return recommendationPanel != null &&
               recommendationPanel.activeSelf;
    }

    // Jogador escolheu um instrumento.
    public void SelectInstrument(InstrumentData selectedInstrument)
    {
        if (currentNPC == null)
        {
            Debug.LogWarning("Nenhum NPC está sendo atendido.");
            return;
        }

        if (selectedInstrument == null)
        {
            Debug.LogWarning("Nenhum instrumento foi selecionado.");
            return;
        }

        if (InventoryManager.Instance == null)
        {
            Debug.LogError("InventoryManager não encontrado na cena.");
            return;
        }

        if (EconomyManager.Instance == null)
        {
            Debug.LogError("EconomyManager não encontrado na cena.");
            return;
        }

        // Instrumento preferido do cliente.
        InstrumentData desiredInstrument =
            currentNPC.GetDesiredInstrument();

        // Verifica se o instrumento está no estoque.
        int stock =
            InventoryManager.Instance.GetQuantity(selectedInstrument);

        if (stock <= 0)
        {
            NotificationManager.Instance.Show(
                "SOLD OUT",
                Color.red
            );

            Debug.Log(
                $"{selectedInstrument.instrumentName} está SOLD OUT."
            );

            return;
        }

        // Verifica se é o instrumento preferido.
        bool isPreferred =
            selectedInstrument == desiredInstrument;

        // Verifica se o cliente aceita o instrumento.
        bool isAccepted =
            currentNPC.GetAcceptedInstruments()
            .Contains(selectedInstrument);

        // ❤️ Instrumento preferido.
        if (isPreferred)
        {
            CompleteSale(
                selectedInstrument,
                "+R$ " + selectedInstrument.salePrice.ToString("N0"),
                Color.green
            );

            Debug.Log(
                $"Cliente adorou! {selectedInstrument.instrumentName} era o instrumento preferido."
            );
        }
        // Instrumento que ele aceita.
        else if (isAccepted)
        {
            CompleteSale(
                selectedInstrument,
                "Venda realizada!",
                Color.yellow
            );

            Debug.Log(
                $"Cliente aceitou {selectedInstrument.instrumentName}, embora não fosse sua preferência."
            );
        }
        // Instrumento recusado.
        else
        {
            NotificationManager.Instance.Show(
                "Venda recusada",
                Color.red
            );

            Debug.Log(
                $"{selectedInstrument.instrumentName} foi recusado pelo cliente."
            );

            CloseRecommendation();

            currentNPC.FinishService();

            currentNPC = null;
        }
    }

    // Realiza uma venda.
    private void CompleteSale(
        InstrumentData instrument,
        string notificationText,
        Color notificationColor)
    {
        // Remove do estoque.
        bool removed =
            InventoryManager.Instance.RemoveInstrument(instrument);

        if (!removed)
            return;

        // Adiciona dinheiro.
        EconomyManager.Instance.AddMoney(
            instrument.salePrice
        );

        // Registra venda no objetivo.
        DailyObjectiveManager.Instance.RegisterSale(
            instrument.salePrice
        );

        // Notificação.
        NotificationManager.Instance.Show(
            notificationText,
            notificationColor
        );

        Debug.Log(
            $"Venda realizada: {instrument.instrumentName}"
        );

        // Fecha painel.
        CloseRecommendation();

        // Finaliza atendimento.
        currentNPC.FinishService();

        // Limpa referência.
        currentNPC = null;
    }
}