using UnityEngine;
using UnityEngine.UI;

public class UICoracoes : MonoBehaviour
{
    public Image[] coracoes; // arrasta os 3 corações aqui

    void Update()
    {
        if (GerenciadorVidas.instancia == null) return;

        for (int i = 0; i < coracoes.Length; i++)
        {
            if (i < GerenciadorVidas.instancia.vidas)
                coracoes[i].gameObject.SetActive(true);  // mostra
            else
                coracoes[i].gameObject.SetActive(false); // esconde
        }
    }
}