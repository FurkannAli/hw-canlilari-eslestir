using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DraggableEntity : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private HintController hintController;

    private RectTransform rectTransform;
    private Canvas canvas;
    private Image image;
    private Vector2 startPosition;

    private string correctCategory;
    private string hintMessage;
    private GameBoard board;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        image = GetComponent<Image>();
    }

    // GameBoard her yeni varlıkta bunu çağırır
    public void Setup(EntityData data, GameBoard gameBoard)
    {
        correctCategory = data.category;
        hintMessage = data.hint;
        board = gameBoard;

        rectTransform.anchoredPosition = Vector2.zero;
        gameObject.SetActive(true);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        startPosition = rectTransform.anchoredPosition;
        image.raycastTarget = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        image.raycastTarget = true;

        CategoryBox target = FindCategoryUnderPointer(eventData);

        if (AudioManager.Instance != null) AudioManager.Instance.PlayCorrect();

        if (target != null && target.CategoryName == correctCategory)
        {
            if (hintController != null)
            {
                hintController.Hide();
            }

            gameObject.SetActive(false);
            board.OnCorrect();
        }
        else
        {
            if (AudioManager.Instance != null) AudioManager.Instance.PlayWrong();

            rectTransform.anchoredPosition = startPosition;
            board.OnWrong();

            if (hintController != null)
            {
                hintController.Show(hintMessage);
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
}