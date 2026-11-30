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
    [SerializeField] private GameObject bonusPrefab;
    PlayerScript playerScript;
    private bool destroyed;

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
            if (destroyed)
                return;

            hitsToDestroy--;
            if (hitsToDestroy <= 0)
            {
                destroyed = true;
                if (bonusPrefab != null)
                {
                    var bonus = Instantiate(bonusPrefab, transform.position, Quaternion.identity);
                    bonus.AddComponent<BonusBase>().Initialize(playerScript);
                }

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
