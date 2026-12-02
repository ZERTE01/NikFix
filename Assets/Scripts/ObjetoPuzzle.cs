using UnityEngine;

public class ObjetoPuzzle : MonoBehaviour
{
    public GameObject telaPuzzle; // painel do puzzle (UI)
    public bool resolvido;        // vira true quando o puzzle é concluído

    private Collider2D col;

    void Awake()
    {
        col = GetComponent<Collider2D>();
    }

    void Update()
    {
        if (resolvido) return;                 // já concluído: não abre mais
        if (telaPuzzle.activeSelf) return;     // já está aberto

        if (Input.GetMouseButtonDown(0))
        {
            Vector2 posMouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            // checa só o collider desta máquina (funciona mesmo com Is Trigger)
            if (col != null && col.OverlapPoint(posMouse))
            {
                AbrirPuzzle();
            }
        }
    }

    void AbrirPuzzle()
    {
        telaPuzzle.SetActive(true);
        Time.timeScale = 0f; // pausa o jogo (opcional)
    }

    // Botão Exit: fecha sem concluir
    public void FecharPuzzle()
    {
        telaPuzzle.SetActive(false);
        Time.timeScale = 1f;
    }

    // Ligue no "Ao Concluir" do WiresPuzzle: trava a máquina e fecha
    public void ConcluirPuzzle()
    {
        resolvido = true;
        FecharPuzzle();
    }
}