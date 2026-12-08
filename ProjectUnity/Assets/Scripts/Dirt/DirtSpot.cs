using UnityEngine;

public class DirtSpot : MonoBehaviour
{
    [Header("Interação")]
    [SerializeField] private float interactionDistance = 1.5f;

    private Transform player;
    private bool isCleaned = false;

    private void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
            player = playerObject.transform;

        if (DirtManager.Instance != null)
            DirtManager.Instance.RegisterDirt();
    }

    private void Update()
    {
        if (player == null || isCleaned)
            return;

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        if (distance <= interactionDistance &&
            Input.GetKeyDown(KeyCode.F))
        {
            Clean();
        }
    }

    private void Clean()
    {
        isCleaned = true;

        if (DirtManager.Instance != null)
            DirtManager.Instance.CleanDirt();

        Debug.Log("Sujeira limpa!");

        Destroy(gameObject);
    }
}