
using UnityEngine;

public class GitFileSelection : MonoBehaviour
{
    [Header("File Renderer")]
    public Renderer fileRenderer;

    [Header("Selection Colors")]
    public Color normalColor = new Color(1f, 0.55f, 0f);
    public Color selectedColor = Color.green;

    private Material fileMaterial;
    private bool isSelected = false;

    void Start()
    {
        if (fileRenderer != null)
        {
            fileMaterial = fileRenderer.material;
            fileMaterial.color = normalColor;
        }
    }

    public void SelectFile()
    {
        if (fileMaterial == null)
            return;

        isSelected = !isSelected;

        if (isSelected)
        {
            fileMaterial.color = selectedColor;
            Debug.Log("Modified File Selected!");
        }
        else
        {
            fileMaterial.color = normalColor;
            Debug.Log("Modified File Deselected!");
        }
    }

    void OnMouseDown()
    {
        SelectFile();
    }
}
