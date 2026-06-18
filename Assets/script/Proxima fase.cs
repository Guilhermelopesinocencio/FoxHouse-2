using UnityEngine;
using UnityEngine.SceneManagement;

public class Proximafase : MonoBehaviour
{
    bool carregando = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !carregando)
        {
            carregando = true;

            StartCoroutine(
                FadeControl.instance.FadeAndLoad(
                    SceneManager.GetActiveScene().buildIndex + 1
                )
            );
        }
    }
}