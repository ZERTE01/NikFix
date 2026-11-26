using UnityEngine;

public class Penis : MonoBehaviour
{
    public float velocidade = 5f;

    private Rigidbody2D rb;
    private float movimento;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        Debug.Log("Update rodando");

        if (Input.GetKey(KeyCode.D)) Debug.Log("Apertou D");
        movimento = 0f;
        if (Input.GetKey(KeyCode.A)) movimento = -1f;
        if (Input.GetKey(KeyCode.D)) movimento = 1f;

        // Vira o sprite conforme a direção
        if (movimento > 0) transform.localScale = new Vector3(1, 1, 1);
        else if (movimento < 0) transform.localScale = new Vector3(-1, 1, 1);
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(movimento * velocidade, rb.linearVelocity.y);
    }
}