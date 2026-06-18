using UnityEngine;

public class MorteInimigo : MonoBehaviour
{
    [SerializeField] private GameObject fumacaPrefab;

    public void SpawnarFumaca(Vector3 posicao)
    {
        Debug.Log("SpawnarFumaca chamado! Prefab: " + fumacaPrefab);
        if (fumacaPrefab != null)
            Instantiate(fumacaPrefab, posicao, Quaternion.identity);
    }
}