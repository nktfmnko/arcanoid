using UnityEngine;
using UnityEngine.UI;

public class BonusBase : MonoBehaviour
{
    public string bonusText = "+100";
    public Color backgroundColor = Color.yellow;
    public Color textColor = Color.black;

    private const float FallSpeed = 2f;
    private PlayerScript player;
    private bool collected;

    public void Initialize(PlayerScript playerScript)
    {
        player = playerScript;
    }

    private void Start()
    {
        GetComponent<SpriteRenderer>().color = backgroundColor;
        var label = GetComponentInChildren<Text>();
        label.text = bonusText;
        label.color = textColor;

        GetComponent<Rigidbody2D>().velocity = Vector2.down * FallSpeed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected)
            return;

        if (other.gameObject == player.gameObject)
        {
            collected = true;
            BonusActivate();
            Destroy(gameObject);
        }
        else if (other.gameObject.layer == LayerMask.NameToLayer("BottomWall"))
        {
            Destroy(gameObject);
        }
    }

    public virtual void BonusActivate()
    {
        player.gameData.points += 100;
    }
}
