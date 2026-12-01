using UnityEngine;
using UnityEngine.UI;

public class NPCPatienceBar : MonoBehaviour
{
    [Header("Barra")]
    [SerializeField] private Image fillImage;

    public void SetVisible(bool visible)
    {
        gameObject.SetActive(visible);
    }

    public void UpdateBar(float normalizedPatience)
    {
        normalizedPatience = Mathf.Clamp01(normalizedPatience);

        fillImage.fillAmount = normalizedPatience;

        if (normalizedPatience > 0.6f)
        {
            fillImage.color = Color.green;
        }
        else if (normalizedPatience > 0.3f)
        {
            fillImage.color = Color.yellow;
        }
        else
        {
            fillImage.color = Color.red;
        }
    }
}