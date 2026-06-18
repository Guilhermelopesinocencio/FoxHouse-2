using UnityEngine;
using UnityEngine.SceneManagement;

public class GerenciadorVidas : MonoBehaviour
{
    public static GerenciadorVidas instancia;
    public int vidas = 3;

    private void Awake()
    {
        if (instancia == null)
        {
            instancia = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PerderVida()
    {
        vidas--;

        if (vidas <= 0)
        {
            vidas = 3;
            SceneManager.LoadScene("Game Over");
        }
        else
        {
            // Reinicia a fase atual
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}