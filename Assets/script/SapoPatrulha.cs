using UnityEngine;
using System.Collections;

public class SapoPatrulha : MonoBehaviour
{
    public float forcaPuloX = 2.5f;
    public float forcaPuloY = 5f;
    public float tempoEntrePulos = 2f;

    public Transform limiteEsquerda;
    public Transform limiteDireita;

    private int direcao = -1;
    private bool estaPulando = false;
    private bool morreu = false;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Animator anim;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        AjustarSprite();
        StartCoroutine(CicloPulo());
    }

    void AjustarSprite()
    {
        sr.flipX = direcao == 1;
    }

    void Update()
    {
        if (morreu) return;

        if (estaPulando && EstaNoChao() && rb.linearVelocity.y <= 0)
        {
            estaPulando = false;
            anim.SetBool("Pulando", false);
        }

        if (!estaPulando && EstaNoChao())
        {
            if (transform.position.x <= limiteEsquerda.position.x && direcao < 0)
                MudarDirecao();
            if (transform.position.x >= limiteDireita.position.x && direcao > 0)
                MudarDirecao();
        }
    }

    IEnumerator CicloPulo()
    {
        while (true)
        {
            yield return new WaitUntil(() => EstaNoChao() && !estaPulando);
            yield return new WaitForSeconds(tempoEntrePulos);
            IniciarPulo();
        }
    }

    void IniciarPulo()
    {
        estaPulando = true;
        anim.SetBool("Pulando", true);
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(new Vector2(direcao * forcaPuloX, forcaPuloY), ForceMode2D.Impulse);
    }

    void MudarDirecao()
    {
        direcao *= -1;
        AjustarSprite();
    }

    bool EstaNoChao()
    {
        return Mathf.Abs(rb.linearVelocity.y) < 0.05f;
    }

    public void Morrer()
    {
        if (morreu) return;
        morreu = true;
        StopAllCoroutines();
        anim.SetTrigger("Morrer");
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;
        foreach (Collider2D col in GetComponents<Collider2D>())
            col.enabled = false;

        // ✅ Busca o MorteInimigo e spawna a fumaça
        MorteInimigo morteEfeito = GetComponent<MorteInimigo>();
        if (morteEfeito != null)
            morteEfeito.SpawnarFumaca(transform.position);

        Destroy(gameObject, 0.6f);
    }
}