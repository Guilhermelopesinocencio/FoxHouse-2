using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Controla o fluxo do menu principal:
///   Estado 0 → Tela de Título (logo animado)
///   Estado 1 → Painel de Controles/Objetivo (pressiona Enter novamente para jogar)
/// </summary>
public class MainMenuController : MonoBehaviour
{
    // ────────────────────────────────────────────────────────────────
    // Referências — arraste os objetos no Inspector
    // ────────────────────────────────────────────────────────────────
    [Header("Painéis")]
    [Tooltip("GameObject com o logo/título do jogo")]
    public GameObject titlePanel;

    [Tooltip("GameObject com o painel de controles e objetivo")]
    public GameObject controlsPanel;

    [Header("Animação do Logo")]
    [Tooltip("Velocidade do efeito de flutuação (bob) do logo")]
    public float bobSpeed = 1.5f;

    [Tooltip("Altura do efeito de flutuação do logo")]
    public float bobAmount = 0.2f;

    [Tooltip("Velocidade de fade-in do logo ao iniciar")]
    public float fadeInDuration = 1f;

    [Header("Cena do Jogo")]
    [Tooltip("Nome exato da cena do jogo (Build Settings)")]
    public string gameSceneName = "Game";

    [Header("Texto PRESS ENTER (opcional)")]
    [Tooltip("Objeto do texto 'PRESS ENTER' para piscar")]
    public GameObject pressEnterText;

    [Tooltip("Velocidade do pisca-pisca do texto")]
    public float blinkSpeed = 0.6f;

    // ────────────────────────────────────────────────────────────────
    // Variáveis internas
    // ────────────────────────────────────────────────────────────────
    private int menuState = 0;          // 0 = título, 1 = controles
    private Vector3 logoStartPos;
    private bool canInput = false;      // bloqueia input durante animações
    private CanvasGroup logoCanvasGroup;

    // ────────────────────────────────────────────────────────────────
    void Start()
    {
        // Garante estado inicial
        if (titlePanel != null)
        {
            titlePanel.SetActive(true);
            logoCanvasGroup = titlePanel.GetComponent<CanvasGroup>();
            if (logoCanvasGroup == null)
                logoCanvasGroup = titlePanel.AddComponent<CanvasGroup>();

            logoStartPos = titlePanel.transform.position;
        }

        if (controlsPanel != null)
            controlsPanel.SetActive(false);

        // Fade-in do logo
        StartCoroutine(FadeInLogo());

        // Pisca-pisca do "PRESS ENTER"
        if (pressEnterText != null)
            StartCoroutine(BlinkText());
    }

    // ────────────────────────────────────────────────────────────────
    void Update()
    {
        if (!canInput) return;

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            HandleEnterPress();
        }
    }

    // ────────────────────────────────────────────────────────────────
    // Logo flutua suavemente (efeito "bob")
    // ────────────────────────────────────────────────────────────────
    void LateUpdate()
    {
        if (titlePanel == null || !titlePanel.activeSelf) return;

        float newY = logoStartPos.y + Mathf.Sin(Time.time * bobSpeed) * bobAmount;
        titlePanel.transform.position = new Vector3(logoStartPos.x, newY, logoStartPos.z);
    }

    // ────────────────────────────────────────────────────────────────
    // Lógica de estado ao apertar Enter
    // ────────────────────────────────────────────────────────────────
    void HandleEnterPress()
    {
        if (menuState == 0)
        {
            // Vai para a tela de controles
            menuState = 1;
            StartCoroutine(TransitionToControls());
        }
        else if (menuState == 1)
        {
            // Inicia o jogo
            StartCoroutine(StartGame());
        }
    }

    // ────────────────────────────────────────────────────────────────
    // Transição: Título → Controles
    // ────────────────────────────────────────────────────────────────
    IEnumerator TransitionToControls()
    {
        canInput = false;

        // Fade-out do título
        yield return StartCoroutine(FadeCanvas(logoCanvasGroup, 1f, 0f, 0.4f));
        titlePanel.SetActive(false);

        // Slide-in do painel de controles
        controlsPanel.SetActive(true);
        yield return StartCoroutine(SlideInPanel(controlsPanel));

        canInput = true;
    }

    // ────────────────────────────────────────────────────────────────
    // Animação: Fade-in do logo no início
    // ────────────────────────────────────────────────────────────────
    IEnumerator FadeInLogo()
    {
        canInput = false;

        if (logoCanvasGroup != null)
        {
            logoCanvasGroup.alpha = 0f;
            yield return StartCoroutine(FadeCanvas(logoCanvasGroup, 0f, 1f, fadeInDuration));
        }
        else
        {
            yield return new WaitForSeconds(fadeInDuration);
        }

        canInput = true;
    }

    // ────────────────────────────────────────────────────────────────
    // Animação: Painel de controles desliza de baixo para cima
    // ────────────────────────────────────────────────────────────────
    IEnumerator SlideInPanel(GameObject panel)
    {
        RectTransform rt = panel.GetComponent<RectTransform>();
        if (rt == null) yield break;

        CanvasGroup cg = panel.GetComponent<CanvasGroup>();
        if (cg == null) cg = panel.AddComponent<CanvasGroup>();

        Vector2 endPos = rt.anchoredPosition;
        Vector2 startPos = endPos + new Vector2(0, -300f); // vem de baixo

        float duration = 0.5f;
        float elapsed = 0f;
        cg.alpha = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);
            rt.anchoredPosition = Vector2.Lerp(startPos, endPos, t);
            cg.alpha = t;
            yield return null;
        }

        rt.anchoredPosition = endPos;
        cg.alpha = 1f;
    }

    // ────────────────────────────────────────────────────────────────
    // Utilitário: Fade de canvas
    // ────────────────────────────────────────────────────────────────
    IEnumerator FadeCanvas(CanvasGroup cg, float from, float to, float duration)
    {
        if (cg == null) yield break;

        float elapsed = 0f;
        cg.alpha = from;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            cg.alpha = Mathf.Lerp(from, to, elapsed / duration);
            yield return null;
        }

        cg.alpha = to;
    }

    // ────────────────────────────────────────────────────────────────
    // Pisca-pisca do texto "PRESS ENTER"
    // ────────────────────────────────────────────────────────────────
    IEnumerator BlinkText()
    {
        while (true)
        {
            if (pressEnterText != null)
                pressEnterText.SetActive(!pressEnterText.activeSelf);
            yield return new WaitForSeconds(blinkSpeed);
        }
    }

    // ────────────────────────────────────────────────────────────────
    // Carrega a cena do jogo com pequeno delay
    // ────────────────────────────────────────────────────────────────
    IEnumerator StartGame()
    {
        canInput = false;

        // Fade-out geral (opcional — adicione um CanvasGroup na raiz do Canvas)
        yield return new WaitForSeconds(0.2f);

        SceneManager.LoadScene(gameSceneName);
    }
}