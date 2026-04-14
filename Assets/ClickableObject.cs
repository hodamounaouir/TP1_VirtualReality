using UnityEngine;

public class ClickableObject : MonoBehaviour
{
    private Renderer objectRenderer;
    private Color originalColor;

    void Start()
    {
        objectRenderer = GetComponent<Renderer>();
        originalColor = objectRenderer.material.color;
    }

    // Appelée quand on clique sur cet objet
    public void OnClick()
    {
        // Changer la couleur aléatoirement
        objectRenderer.material.color = new Color(
            Random.value,
            Random.value,
            Random.value
        );

        // Message dans la console
        Debug.Log("Objet cliqué : " + gameObject.name);

        // Notifier le DataLogger
        DataLogger logger = Object.FindFirstObjectByType<DataLogger>();
        if (logger != null)
        {
            logger.LogClick(gameObject.name);
        }
    }

    // Remettre la couleur originale
    public void ResetColor()
    {
        objectRenderer.material.color = originalColor;
    }
}