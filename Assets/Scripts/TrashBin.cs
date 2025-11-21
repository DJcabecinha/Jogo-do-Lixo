using UnityEngine;
using UnityEngine.EventSystems;

public class TrashBin : MonoBehaviour, IDropHandler
{
    public string acceptedTag;

    public GameManager gameManagerRef;

    public void OnDrop(PointerEventData eventData)
    {
        GameObject draggedObject = eventData.pointerDrag;

        if (draggedObject != null && draggedObject.CompareTag(acceptedTag))
        {
            Destroy(draggedObject);
            gameManagerRef.UpdateScore(true);
        }
        else
        {
            Destroy(draggedObject);
            gameManagerRef.UpdateScore(false);
        }
    }
}

