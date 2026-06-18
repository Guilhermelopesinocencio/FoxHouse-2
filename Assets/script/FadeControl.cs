using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class FadeControl : MonoBehaviour
{
    public static FadeControl instance;

    Image img;

    private void Awake()
    {
        instance = this;

        img = GetComponent<Image>();
    }

    private void Start()
    {
        StartCoroutine(FadeIn());
    }

    IEnumerator FadeIn()
    {
        float tempo = 1;

        while (tempo > 0)
        {
            tempo -= Time.deltaTime;

            Color c = img.color;
            c.a = tempo;
            img.color = c;

            yield return null;
        }

        Color final = img.color;
        final.a = 0;
        img.color = final;
    }

    public IEnumerator FadeAndLoad(int sceneIndex)
    {
        float tempo = 0;

        while (tempo < 1)
        {
            tempo += Time.deltaTime;

            Color c = img.color;
            c.a = tempo;
            img.color = c;

            yield return null;
        }

        SceneManager.LoadScene(sceneIndex);
    }
}