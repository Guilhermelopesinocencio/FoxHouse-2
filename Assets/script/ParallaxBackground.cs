using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    public float scrollSpeed = 0.5f;

    private Vector3 startPos;
    private float spriteWidth;

    void Start()
    {
        startPos = transform.position;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();

        spriteWidth = sr.bounds.size.x;
    }

    void Update()
    {
        transform.position += Vector3.left * scrollSpeed * Time.deltaTime;

        if (transform.position.x <= startPos.x - spriteWidth)
        {
            transform.position += new Vector3(spriteWidth * 2f, 0f, 0f);
        }
    }
}