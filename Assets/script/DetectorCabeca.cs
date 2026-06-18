using UnityEngine;

public class DetectorCabeca : MonoBehaviour
{
    private SapoPatrulha sapo;

    void Start()
    {
        sapo = GetComponentInParent<SapoPatrulha>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            sapo.Morrer();

            // quique do player
            Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 10f);
        }
    }
}