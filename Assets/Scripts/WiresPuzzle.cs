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
    public float espessura = 4f;
    public bool embaralhar = false;       // deixe desmarcado com o seu sprite
    public UnityEvent aoConcluir;

    [Header("Resultado")]
    public TelaResultado telaResultado;
    public float pontuacaoMaxima = 1000f;
    public float tempoIdeal = 10f;        // segundos para ganhar a nota máxima

    private WireConnector origem;
    private RectTransform fioAtual;
    private List<GameObject> fios = new List<GameObject>();
    private int conectados;
    private int tentativas;
    private float inicio;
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
        tentativas = 0;
        inicio = Time.unscaledTime;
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
        inicio = Time.unscaledTime; // o relógio começa quando a tampa abre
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

        tentativas++;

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
            Camera cam = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(containerFios, e.position, cam, out Vector2 fim);
            StartCoroutine(EncolherFio(fioAtual, PosicaoLocal(origem.transform.position), fim));
        }

        fioAtual = null;
        origem = null;
    }

    IEnumerator Concluir()
    {
        // calcula antes da espera, para os 0,5s não entrarem no tempo
        float tempo = Time.unscaledTime - inicio;
        float precisao = (float)esquerda.Length / Mathf.Max(tentativas, esquerda.Length);
        float fatorTempo = Mathf.Clamp(tempoIdeal / Mathf.Max(tempo, 0.01f), 0.1f, 1f);
        int pontuacao = Mathf.RoundToInt(pontuacaoMaxima * precisao * fatorTempo);

        yield return new WaitForSecondsRealtime(0.5f); // realtime porque o timeScale pode estar 0

        aoConcluir.Invoke(); // fecha o puzzle e trava a máquina
        // a tela de resultado vem depois, porque o ConcluirPuzzle volta o timeScale para 1
        if (telaResultado != null) telaResultado.Mostrar(tempo, precisao, pontuacao);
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

    IEnumerator EncolherFio(RectTransform fio, Vector2 origem, Vector2 fim)
    {
        float t = 0f;
        while (t < 1f)
        {
            if (fio == null) yield break;
            t += Time.unscaledDeltaTime * 6f; // unscaled porque o timeScale pode ser 0
            Vector2 ponta = Vector2.Lerp(fim, origem, t);
            DesenharLinha(fio, origem, ponta);
            yield return null;
        }
        fios.Remove(fio.gameObject);
        Destroy(fio.gameObject);
    }
}