using UnityEngine;

public class Plataforma : MonoBehaviour
{
    [SerializeField] private float tempoParaCair = 2f;

    private Rigidbody2D rb;
    private bool caindo = false;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Static;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Player pisa
        if (collision.gameObject.CompareTag("Player") && !caindo)
        {
            caindo = true;
            Invoke("Cair", tempoParaCair);
        }

        // Bate no chão
        if (collision.gameObject.CompareTag("Ground") && caindo)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Bate no espinho
        if (collision.CompareTag("Espinho") && caindo)
        {
            Destroy(gameObject);
        }
    }

    void Cair()
    {
        rb.bodyType = RigidbodyType2D.Dynamic;
    }
}