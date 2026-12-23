using UnityEngine;
using UnityEngine.UI;

public class DragGhost : MonoBehaviour
{
    public static DragGhost Instance { get; private set; }
    [SerializeField] private Image image;
    [SerializeField] private Image background;

    [SerializeField] private Color neutral;
    [SerializeField] private Color approved;
    [SerializeField] private Color denied;
    [SerializeField] private ItemSO item;

    public ItemSO Item => item;

    private void Awake()
    {
        Instance = this;
        image.raycastTarget = false;
        background.raycastTarget = false;
        neutral = background.color;
    }

    public void Show(Sprite icon, Vector2 pos, ItemSO item) { image.sprite = icon; image.enabled = true; background.enabled = true; Move(pos); this.item = item; }
    public void Move(Vector2 pos) => transform.position = pos;
    public void Hide() { image.enabled = false; background.enabled = false; item = null; }

    public void SetVisualApproved()
    {
        background.color = approved;
    }

    public void SetVisualDenied()
    {
        background.color = denied;
    }

    public void ResetVisual()
    {
        background.color = neutral;
    }
}
