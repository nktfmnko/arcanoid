using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BlockScript : MonoBehaviour
{
    public GameObject textObject;
    Text textComponent;
    public int hitsToDestroy;
    public int points;
    PlayerScript playerScript;

    public bool isMoving = false;
    public float moveSpeed = 2f;
    private int direction = 1;
    private Rigidbody2D rb;

    void Start()
    {
        if (textObject != null)
        {
            textComponent = textObject.GetComponent<Text>();
            textComponent.text = hitsToDestroy.ToString();
        }
        playerScript = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerScript>();
        if (isMoving)
        {
            rb = GetComponent<Rigidbody2D>();            
            direction = Random.Range(0, 2) == 0 ? 1 : -1;
        }
    }

    private void FixedUpdate()
    {
        if (isMoving && rb != null)
        {            
            Vector2 nextPos = rb.position + Vector2.right * direction * moveSpeed * Time.fixedDeltaTime;
            rb.MovePosition(nextPos);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.gameObject.CompareTag("Ball"))
        {
            hitsToDestroy--;
            if (hitsToDestroy <= 0)
            {
                Destroy(gameObject);
                playerScript.BlockDestroyed(points);
            }
            else if (textComponent != null)
            {
                textComponent.text = hitsToDestroy.ToString();
            }
        }        
        else if (isMoving)
        {
            direction *= -1;
        }
    }
}
