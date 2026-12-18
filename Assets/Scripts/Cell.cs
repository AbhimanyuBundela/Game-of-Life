using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class Cell : MonoBehaviour
{
    public bool isAlive = false;
    public int neighbours = 0;

    private Renderer cellRenderer;

    private void Awake()
    {
        cellRenderer = GetComponent<Renderer>();
    }

    public void SetAlive(bool alive)
    {
        isAlive = alive;

        // Resolve lazily as a defensive fallback if SetAlive is called before Awake.
        if (cellRenderer == null)
        {
            cellRenderer = GetComponent<Renderer>();
        }

        if (cellRenderer != null)
        {
            cellRenderer.enabled = alive;
        }
    }
}
