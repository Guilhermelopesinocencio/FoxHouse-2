using UnityEngine;

public class MostrarTitulo : MonoBehaviour
{
    public GameObject textFase2;

    void Start()
    {
        textFase2.SetActive(true);
        Invoke("EsconderTexto", 3f);
    }

    void EsconderTexto()
    {
        textFase2.SetActive(false);
    }
}