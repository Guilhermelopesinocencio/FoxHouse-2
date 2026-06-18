using System.Collections;
using UnityEngine;

/// <summary>
/// Anexe esse script direto no objeto de texto que você quer piscar.
/// Funciona independente — não precisa de referências externas.
/// </summary>
public class BlinkText : MonoBehaviour
{
    [Tooltip("Velocidade do pisca-pisca em segundos")]
    public float blinkSpeed = 0.5f;

    void Start()
    {
        StartCoroutine(Blink());
    }

    IEnumerator Blink()
    {
        while (true)
        {
            gameObject.SetActive(false);
            yield return new WaitForSeconds(blinkSpeed);
            gameObject.SetActive(true);
            yield return new WaitForSeconds(blinkSpeed);
        }
    }
}