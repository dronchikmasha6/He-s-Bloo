using UnityEngine;

public class HoverOutlineManager : MonoBehaviour
{
    private DraggableItem currentHoveredItem = null;
    private DraggableItem draggedItem = null;

    void Update()
    {
        if (GameManager.Instance.currentState != GameState.Playing)
        {
            ClearHover();
            return;
        }

        if (draggedItem != null)
        {
            if (Input.GetMouseButtonUp(0))
            {
                draggedItem.StopDrag();
                draggedItem = null;
            }
            return;
        }

        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        RaycastHit2D[] hits = Physics2D.RaycastAll(mousePos, Vector2.zero);

        DraggableItem topItem = null;
        int highestSortingOrder = -9999;

        foreach (var hit in hits)
        {
            DraggableItem item = hit.collider.GetComponentInParent<DraggableItem>();
            if (item != null)
            {
                SpriteRenderer sr = item.GetComponent<SpriteRenderer>();
                if (sr != null && sr.sortingOrder > highestSortingOrder)
                {
                    highestSortingOrder = sr.sortingOrder;
                    topItem = item;
                }
            }
        }

        if (topItem != currentHoveredItem)
        {
            ClearHover();
            currentHoveredItem = topItem;

            if (currentHoveredItem != null)
            {
                currentHoveredItem.SetOutline(true);
                if (UIManager.Instance != null && currentHoveredItem.itemData != null)
                    UIManager.Instance.ShowTooltip(currentHoveredItem.itemData.itemName);
            }
        }

        if (Input.GetMouseButtonDown(0) && currentHoveredItem != null)
        {
            draggedItem = currentHoveredItem;
            draggedItem.StartDrag();
            ClearHover();
        }
    }

    private void ClearHover()
    {
        if (currentHoveredItem != null)
        {
            currentHoveredItem.SetOutline(false);
            currentHoveredItem = null;
        }
        if (UIManager.Instance != null) UIManager.Instance.HideTooltip();
    }
}