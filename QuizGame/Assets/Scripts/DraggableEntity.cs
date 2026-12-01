using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class DraggableEntity : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private string correctCategory;

    private RectTransform rectTransform;
    private Canvas canvas;
    private Vector2 startPosition;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        startPosition = rectTransform.anchoredPosition;
    }

    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        CategoryBox target = FindCategoryUnderPointer(eventData);

        if (target != null && target.CategoryName == correctCategory)
        {
            Debug.Log("Doğru!");
            gameObject.SetActive(false);
            if (hintController != null)
            {
                hintController.Hide();
            }
        }
        else
        {
            rectTransform.anchoredPosition = startPosition;
            if (hintController != null)
            {
                hintController.Show(hintText);
            }
        }
    }

    private CategoryBox FindCategoryUnderPointer(PointerEventData eventData)
    {
        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        foreach (RaycastResult result in results)
        {
            CategoryBox box = result.gameObject.GetComponent<CategoryBox>();
            if (box != null)
            {
                return box;
            }
        }

        return null;
    }

    [SerializeField] private HintController hintController;
    [SerializeField] private string hintText;
}