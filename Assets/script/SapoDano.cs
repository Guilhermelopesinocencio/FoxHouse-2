using UnityEngine;

public class SapoDano : MonoBehaviour
{
    private SapoPatrulha sapoPatrulha;

    void Start()
    {
        sapoPatrulha = GetComponentInParent<SapoPatrulha>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;

        Movimento mov = collision.gameObject.GetComponent<Movimento>();
        Rigidbody2D rbPlayer = collision.gameObject.GetComponent<Rigidbody2D>();

        if (mov == null || rbPlayer == null) return;

        // Verifica se caiu em cima
        bool pulouEmCima = rbPlayer.linearVelocity.y < -0.1f &&
                           collision.transform.position.y > transform.position.y + 0.3f;

        if (pulouEmCima)
        {
            sapoPatrulha.Morrer();
            rbPlayer.linearVelocity = new Vector2(rbPlayer.linearVelocity.x, 5f);
        }
        else
        {
            mov.TomaDanoExterno();
        }
    }
}