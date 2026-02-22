using UnityEngine;
using UnityEngine.UI;

public class ReplaceWardrobeElement : MonoBehaviour
{
    public Image targetImage;

    private Image sourceImage;
    private Button button;

    private void Awake()
    {
        sourceImage = GetComponent<Image>();
        button = GetComponent<Button>();
        button.onClick.AddListener(Replace);
    }

    private void Replace()
    {
        if (targetImage == null) return;

        targetImage.sprite = sourceImage.sprite;
    }
}