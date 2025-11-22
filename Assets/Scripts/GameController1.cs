using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameController1 : MonoBehaviour
{
    Vector2 startPos;
    SpriteRenderer spriteRenderer;
    bool isRespawning = false; // prevent multiple respawns

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        startPos = transform.position;
    }

    private void Update()
    {
        if (!isRespawning && transform.position.y < -5f) // You can adjust -5f to your game's needs
        {
            Die();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Obstacle"))
        {
            Die();
        }
    }

    void Die()
    {
        StartCoroutine(Respawn(2f));
    }

    IEnumerator Respawn(float duration)
    {
        isRespawning = true;
        spriteRenderer.enabled = false;
        yield return new WaitForSeconds(duration);
        transform.position = startPos;
        spriteRenderer.enabled = true;
        isRespawning = false;
    }
}
