using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class WireConnector : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public bool ladoEsquerdo;
    public Color cor = Color.red;

    [HideInInspector] public bool conectado;

    private WiresPuzzle puzzle;

    void Awake()
    {
        puzzle = GetComponentInParent<WiresPuzzle>();
        AtualizarCor();
    }

    public void AtualizarCor()
    {
        GetComponent<Image>().color = cor;
    }

    public void OnBeginDrag(PointerEventData e)
    {
        if (ladoEsquerdo && !conectado) puzzle.IniciarFio(this);
    }

    public void OnDrag(PointerEventData e)
    {
        puzzle.AtualizarFio(e.position);
    }

    public void OnEndDrag(PointerEventData e)
    {
        puzzle.SoltarFio(e);
    }
}