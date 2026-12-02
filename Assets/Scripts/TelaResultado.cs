using TMPro;
using UnityEngine;

public class TelaResultado : MonoBehaviour
{
    public TMP_Text textoTempo;
    public TMP_Text textoPrecisao;
    public TMP_Text textoPontuacao;
    public bool pausarJogo = true; // pausa o jogo enquanto a tela estiver aberta

    public void Mostrar(float tempo, float precisao, int pontuacao)
    {
        int minutos = Mathf.FloorToInt(tempo / 60f);
        int segundos = Mathf.FloorToInt(tempo % 60f);

        textoTempo.text = "Tempo: " + minutos.ToString("00") + ":" + segundos.ToString("00");
        textoPrecisao.text = "Precisão: " + Mathf.RoundToInt(precisao * 100f) + "%";
        textoPontuacao.text = "Pontuação: " + pontuacao;

        gameObject.SetActive(true);
        if (pausarJogo) Time.timeScale = 0f;
    }

    // Ligue no botão Fechar (On Click)
    public void Fechar()
    {
        gameObject.SetActive(false);
        Time.timeScale = 1f;
    }
}