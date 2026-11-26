using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class WiresPuzzle : MonoBehaviour
{
    public WireConnector[] esquerda;
    public WireConnector[] direita;
    public RectTransform containerFios;   // objeto vazio ATRÁS dos conectores
    public GameObject tampa;              // tampa que cobre os fios
    public float espessura = 12f;
    public bool embaralhar = false;       // deixe desmarcado com o seu sprite
    public UnityEvent aoConcluir;

    private WireConnector origem;
    private RectTransform fioAtual;
    private List<GameObject> fios = new List<GameObject>();
    private int conectados;
    private Canvas canvas;

    void Awake()
    {
        canvas = GetComponentInParent<Canvas>();
    }

    void OnEnable()
    {
        ResetarPuzzle();
    }

    void ResetarPuzzle()
    {
        foreach (var f in fios) if (f != null) Destroy(f);
        fios.Clear();
        conectados = 0;
        origem = null;
        fioAtual = null;

        if (embaralhar)
        {
            for (int i = direita.Length - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                Color temp = direita[i].cor;
                direita[i].cor = direita[j].cor;
                direita[j].cor = temp;
            }
        }

        foreach (var c in esquerda) { c.conectado = false; c.AtualizarCor(); }
        foreach (var c in direita) { c.conectado = false; c.AtualizarCor(); }

        if (tampa != null) tampa.SetActive(true);
    }

    // Ligue no botão da tampa (On Click)
    public void AbrirTampa()
    {
        tampa.SetActive(false);
    }

    public void IniciarFio(WireConnector c)
    {
        origem = c;
        fioAtual = CriarLinha(c.cor);
        Vector2 p = PosicaoLocal(c.transform.position);
        DesenharLinha(fioAtual, p, p);
    }

    public void AtualizarFio(Vector2 posTela)
    {
        if (fioAtual == null) return;

        Camera cam = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(containerFios, posTela, cam, out Vector2 local);
        DesenharLinha(fioAtual, PosicaoLocal(origem.transform.position), local);
    }

    public void SoltarFio(PointerEventData e)
    {
        if (fioAtual == null) return;

        WireConnector alvo = null;
        var resultados = new List<RaycastResult>();
        EventSystem.current.RaycastAll(e, resultados);

        foreach (var r in resultados)
        {
            var c = r.gameObject.GetComponent<WireConnector>();
            if (c != null && !c.ladoEsquerdo && !c.conectado && c.cor == origem.cor)
            {
                alvo = c;
                break;
            }
        }

        if (alvo != null)
        {
            DesenharLinha(fioAtual, PosicaoLocal(origem.transform.position), PosicaoLocal(alvo.transform.position));
            origem.conectado = true;
            alvo.conectado = true;
            conectados++;

            if (conectados >= esquerda.Length) StartCoroutine(Concluir());
        }
        else
        {
            fios.Remove(fioAtual.gameObject);
            Destroy(fioAtual.gameObject);
        }

        fioAtual = null;
        origem = null;
    }

    IEnumerator Concluir()
    {
        yield return new WaitForSecondsRealtime(0.5f); // realtime porque o timeScale pode estar 0
        aoConcluir.Invoke();
    }

    RectTransform CriarLinha(Color cor)
    {
        var go = new GameObject("Fio", typeof(Image));
        go.transform.SetParent(containerFios, false);

        var img = go.GetComponent<Image>();
        img.color = cor;
        img.raycastTarget = false;

        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0f, 0.5f);

        fios.Add(go);
        return rt;
    }

    void DesenharLinha(RectTransform rt, Vector2 a, Vector2 b)
    {
        Vector2 dir = b - a;
        rt.localPosition = a;
        rt.sizeDelta = new Vector2(dir.magnitude, espessura);
        rt.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);
    }

    Vector2 PosicaoLocal(Vector3 posMundo)
    {
        return containerFios.InverseTransformPoint(posMundo);
    }
}