using UnityEngine;

public class FumacaFX : MonoBehaviour
{
    [SerializeField] private Sprite[] frames;
    [SerializeField] private float fps = 12f;

    private SpriteRenderer sr;
    private int frameAtual = 0;
    private float timer = 0f;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        float duracao = frames.Length / fps;
        Destroy(gameObject, duracao);
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= 1f / fps)
        {
            timer = 0f;
            if (frameAtual < frames.Length)
            {
                sr.sprite = frames[frameAtual];
                frameAtual++;
            }
        }
    }
}