using UnityEngine;
using UnityEngine.UI;

public class DragGhost : MonoBehaviour
{
    public static DragGhost Instance { get; private set; }
    [SerializeField] private Image image;

    private void Awake()
    {
        Instance = this;
        image.raycastTarget = false;
        
    }

    public void Show(Sprite icon, Vector2 pos) { image.sprite = icon; image.enabled = true; Move(pos); }
    public void Move(Vector2 pos) => transform.position = pos;
    public void Hide() => image.enabled = false;
}
