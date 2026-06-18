using UnityEngine;
using UnityEngine.SceneManagement;

public class Movimento : MonoBehaviour
{
    private float horizontalInput;
    private Rigidbody2D rb;

    [SerializeField] private float velocidade = 4f;
    [SerializeField] private Transform peDoPersonagem;
    [SerializeField] private LayerMask chaoLayer;
    [SerializeField] private float groundCheckRadius = 0.3f;

    private bool estaNoChao;
    private bool agachando;
    private bool morreu = false;
    private bool invulneravel = false;
    private bool podeTomarDano = false;
    private float tempoInvulneravel = 1f;

    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private int movendoHash = Animator.StringToHash("movendo");
    private int saltandoHash = Animator.StringToHash("saltando");
    private int agachandoHash = Animator.StringToHash("agachando");

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        Invoke("AtivarDano", 1f);
    }

    void AtivarDano()
    {
        podeTomarDano = true;
    }

    void Update()
    {
        if (morreu) return;

        horizontalInput = Input.GetAxisRaw("Horizontal");
        estaNoChao = Physics2D.OverlapCircle(peDoPersonagem.position, groundCheckRadius, chaoLayer);
        agachando = (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S)) && estaNoChao;

        if (agachando) horizontalInput = 0;

        if (Input.GetKeyDown(KeyCode.Space) && estaNoChao && !agachando)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            rb.AddForce(Vector2.up * 10f, ForceMode2D.Impulse);
        }

        animator.SetBool(movendoHash, horizontalInput != 0 && estaNoChao);
        animator.SetBool(saltandoHash, !estaNoChao);
        animator.SetBool(agachandoHash, agachando);

        if (horizontalInput > 0) spriteRenderer.flipX = false;
        else if (horizontalInput < 0) spriteRenderer.flipX = true;
    }

    private void FixedUpdate()
    {
        if (morreu) return;
        float move = horizontalInput * velocidade;
        move = Mathf.Round(move * 16f) / 16f;
        rb.linearVelocity = new Vector2(move, rb.linearVelocity.y);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Morre no espinho
        if (other.CompareTag("Espinho") && !morreu && podeTomarDano)
        {
            Debug.Log(other.name);

            morreu = true;

            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Static;

            animator.SetTrigger("morrer");

            Invoke("PerderVida", 0.8f);
        }

        // Colisão com inimigo
        if (other.CompareTag("Inimigo") && !invulneravel && !morreu && podeTomarDano)
        {
            // Calcula se o personagem está bem acima do inimigo e caindo
            bool pulouEmCima = rb.linearVelocity.y < -0.1f &&
                               transform.position.y > other.transform.position.y + 0.5f;

            if (pulouEmCima)
            {
                // Busca o script no objeto ou no pai
                SapoPatrulha sapo = other.GetComponent<SapoPatrulha>();
                if (sapo == null)
                    sapo = other.GetComponentInParent<SapoPatrulha>();

                if (sapo != null)
                    sapo.Morrer();
                else
                    other.gameObject.SetActive(false);

                // Pequeno pulo ao matar
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 5f);
            }
            else
            {
                TomaDano();
            }
        }
    }

    void TomaDano()
    {
        invulneravel = true;
        if (GerenciadorVidas.instancia != null)
            GerenciadorVidas.instancia.PerderVida();
        else
            SceneManager.LoadScene("Game Over");
        Invoke("RemoverInvulnerabilidade", tempoInvulneravel);
    }

    void RemoverInvulnerabilidade()
    {
        invulneravel = false;
    }

    void PerderVida()
    {
        morreu = false;
        rb.bodyType = RigidbodyType2D.Dynamic;
        if (GerenciadorVidas.instancia != null)
            GerenciadorVidas.instancia.PerderVida();
        else
            SceneManager.LoadScene("Game Over");
    }

    public void TomaDanoExterno()
    {
        if (invulneravel || morreu) return;
        TomaDano();
    }

    private void OnDrawGizmosSelected()
    {
        if (peDoPersonagem != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(peDoPersonagem.position, groundCheckRadius);
        }
    }
}