using UnityEngine;
using UnityEngine.EventSystems;

public class HoverScaleUIButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private float scaleUp = 1.2f;   // phóng to bao nhiêu lần
    [SerializeField] private float tweenTime = 0.2f; // thời gian tween
    private Vector3 originalScale;

    void Start()
    {
        originalScale = transform.localScale;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (CompareTag("Button"))
        {
            LeanTween.scale(gameObject, originalScale * scaleUp, tweenTime).setEaseOutBack();
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (CompareTag("Button"))
        {
            LeanTween.scale(gameObject, originalScale, tweenTime).setEaseInBack();
        }
    }
}
