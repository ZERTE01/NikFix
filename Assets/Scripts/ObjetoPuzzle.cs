using UnityEngine;

public class ObjetoPuzzle : MonoBehaviour
{
    public GameObject telaPuzzle; // painel do puzzle (UI)

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 posMouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(posMouse, Vector2.zero);

            if (hit.collider != null && hit.collider.gameObject == gameObject)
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

    public void FecharPuzzle()
    {
        telaPuzzle.SetActive(false);
        Time.timeScale = 1f;
    }
}