using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;

    public float velocidade = 5f;

    public float limiteEsquerda;
    public float limiteDireita;

    private float posicaoY;

    void Start()
    {
        posicaoY = transform.position.y;
    }

    void LateUpdate()
    {
        float posX = Mathf.Lerp(
            transform.position.x,
            player.position.x,
            velocidade * Time.deltaTime
        );

        // Limita a câmera
        posX = Mathf.Clamp(posX, limiteEsquerda, limiteDireita);

        transform.position = new Vector3(
            posX,
            posicaoY,
            transform.position.z
        );
    }
}