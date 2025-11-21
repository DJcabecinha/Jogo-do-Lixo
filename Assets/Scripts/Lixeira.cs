using UnityEngine;
using UnityEngine.EventSystems;

public class Lixeira : MonoBehaviour, IDropHandler
{
    public string tipoLixo;
    public GameManager gameManager;

    public void OnDrop(PointerEventData eventData)
    {
        GameObject objeto = eventData.pointerDrag;

        if (objeto != null && objeto.CompareTag(tipoLixo))
        {
            Destroy(objeto);
            gameManager.UpdatePontuacao(true);
        }
        else
        {
            Destroy(objeto);
            gameManager.UpdatePontuacao(false);
        }
    }
}

