using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerScript : MonoBehaviour
{
    private Camera mainCamera;
    private Rigidbody2D rb;
    private float distanceToCamera;
    const int maxLevel = 30;
    public GameDataScript gameData;
    static bool gameStarted = false;

    static Collider2D[] colliders = new Collider2D[50];
    static ContactFilter2D contactFilter = new ContactFilter2D();

    AudioSource audioSrc;
    public AudioClip pointSound;
    private Coroutine levelCompletionCheck;

    int requiredPointsToBall
    {
        get { return 400 + (level - 1) * 20; }
    }

    [Range(1, maxLevel)]    
    public int level = 1;
    public float ballVelocityMult = 0.02f;
    public GameObject bluePrefab;
    public GameObject redPrefab;
    public GameObject greenPrefab;
    public GameObject yellowPrefab;
    public GameObject ballPrefab;
    public GameObject movingYellowPrefab;
    public GameObject movingBluePrefab;

    [SerializeField] private Collider2D leftWall;
    [SerializeField] private Collider2D rightWall;
    [SerializeField] private Collider2D topWall;


    void Start()
    {
        Cursor.visible = false;
        mainCamera = Camera.main;

        rb = GetComponent<Rigidbody2D>();
        audioSrc = Camera.main.GetComponent<AudioSource>();

        if (mainCamera != null)
        {
            distanceToCamera = Mathf.Abs(mainCamera.transform.position.z - transform.position.z);
        }

        if (!gameStarted)
        {
            gameStarted = true;
            if (gameData.resetOnStart)
                gameData.Load();
        }
        level = gameData.level;
        SetMusic();
        StartLevel();
    }

    void FixedUpdate()
    {
        if (mainCamera == null || rb == null) return;

        Vector3 mouseScreenPos = Input.mousePosition;
        mouseScreenPos.z = distanceToCamera;
        Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(mouseScreenPos);

        Vector2 targetPosition = new Vector2(mouseWorldPos.x, rb.position.y);
        rb.MovePosition(targetPosition);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            gameData.music = !gameData.music;
            SetMusic();
        }
        if (Input.GetKeyDown(KeyCode.S))
            gameData.sound = !gameData.sound;

        if (Input.GetButtonDown("Pause"))
            if (Time.timeScale > 0)
                Time.timeScale = 0;
            else
                Time.timeScale = 1;

        if (Input.GetKeyDown(KeyCode.N))
        {
            gameData.Reset();
            SceneManager.LoadScene("MainScene");
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
    }

    IEnumerator BallDestroyedCoroutine()
    {
        yield return new WaitForSeconds(0.1f);
        if (GameObject.FindGameObjectsWithTag("Ball").Length == 0)
            if (gameData.balls > 0)
                CreateBalls();
            else
            {
                gameData.Reset();
                SceneManager.LoadScene("MainScene");
            }
    }

    public void BallDestroyed()
    {
        gameData.balls--;
        StartCoroutine(BallDestroyedCoroutine());
    }

    IEnumerator BlockDestroyedCoroutine()
    {
        yield return new WaitForSeconds(0.1f);
        if (GameObject.FindWithTag("Block") != null)
        {
            levelCompletionCheck = null;
            yield break;
        }

        while (GameObject.FindWithTag("Bonus") != null)
            yield return null;

        if (level < maxLevel)
            gameData.level++;
        SceneManager.LoadScene("MainScene");
    }

    IEnumerator BlockDestroyedCoroutine2()
    {
        for (int i = 0; i < 10; i++)
        {
            yield return new WaitForSeconds(0.2f);
            audioSrc.PlayOneShot(pointSound, 5);
        }
    }

    public void BlockDestroyed(int points)
    {
        gameData.points += points;
        if (gameData.sound)
            audioSrc.PlayOneShot(pointSound, 5);

        gameData.pointsToBall += points;
        if (gameData.pointsToBall >= requiredPointsToBall)
        {
            gameData.balls++;
            gameData.pointsToBall -= requiredPointsToBall;
            if (gameData.sound)
                StartCoroutine(BlockDestroyedCoroutine2());
        }

        if (levelCompletionCheck == null)
            levelCompletionCheck = StartCoroutine(BlockDestroyedCoroutine());
    }

    void CreateBlocks(GameObject prefab, Rect spawnArea, int count, int maxCount)
    {
        var box = prefab.GetComponent<BoxCollider2D>();
        Vector2 scale = prefab.transform.localScale;
        Vector2 size = Vector2.Scale(box.size, new Vector2(Mathf.Abs(scale.x), Mathf.Abs(scale.y)));
        Vector2 offset = Vector2.Scale(box.offset, scale);
        Vector2 halfSize = size * 0.5f;
        float minX = spawnArea.xMin + halfSize.x - offset.x;
        float maxX = spawnArea.xMax - halfSize.x - offset.x;
        float maxY = spawnArea.yMax - halfSize.y - offset.y;
        if (minX > maxX || spawnArea.yMin > maxY)
            return;

        if (count > maxCount)
            count = maxCount;
        for (int i = 0; i < count; i++)
            for (int k = 0; k < 20; k++)
            {
                var position = new Vector2(Random.Range(minX, maxX), Random.Range(spawnArea.yMin, maxY));
                if (Physics2D.OverlapBox(position + offset, size, 0f, contactFilter.NoFilter(), colliders) != 0)
                    continue;

                Instantiate(prefab, position, Quaternion.identity);
                break;
            }
    }

    void CreateBalls()
    {
        int count = 2;
        if (gameData.balls == 1)
            count = 1;
        for (int i = 0; i < count; i++)
        {
            var obj = Instantiate(ballPrefab);
            var ball = obj.GetComponent<BallScript>();
            ball.ballInitialForce += new Vector2(10 * i, 0);
            ball.ballInitialForce *= 1 + level * ballVelocityMult;
        }
    }

    void StartLevel()
    {
        SetBackground();
        SetBackground();
        const float wallClearance = 0.1f;
        var spawnArea = Rect.MinMaxRect(
            leftWall.bounds.max.x + wallClearance,
            0f,
            rightWall.bounds.min.x - wallClearance,
            topWall.bounds.min.y - wallClearance);
        CreateBlocks(bluePrefab, spawnArea, level, 8);
        CreateBlocks(movingBluePrefab, spawnArea, level, 2);
        CreateBlocks(redPrefab, spawnArea, 1 + level, 10);
        CreateBlocks(greenPrefab, spawnArea, 1 + level, 12);
        CreateBlocks(yellowPrefab, spawnArea, 2 + level, 15);
        CreateBlocks(movingYellowPrefab, spawnArea, level, 3);
        CreateBalls();       
    }
    void SetBackground()
    {
        var bg = GameObject.Find("Background").GetComponent<SpriteRenderer>();
        bg.sprite = Resources.Load(level.ToString("d2"),
        typeof(Sprite)) as Sprite;
    }

    void SetMusic()
    {
        if (gameData.music)
            audioSrc.Play();
        else
            audioSrc.Stop();
    }

    void OnApplicationQuit()
    {
        gameData.Save();
    }

    string OnOff(bool boolVal)
    {
        return boolVal ? "on" : "off";
    }

    void OnGUI()
    {
        GUI.Label(new Rect(5, 4, Screen.width - 10, 100),
        string.Format(
        "<color=yellow><size=30>Level <b>{0}</b> Balls <b>{1}</b>" +
        " Score <b>{2}</b></size></color>",
        gameData.level, gameData.balls, gameData.points));

        GUIStyle style = new GUIStyle();
        style.alignment = TextAnchor.UpperRight;
        GUI.Label(new Rect(5, 10, Screen.width - 10, 100),
        string.Format(
        "<color=yellow><size=20><color=white>Space</color>-pause {0}" +
        " <color=white>N</color>-new" +
        " <color=white>J</color>-jump" +
        " <color=white>M</color>-music {1}" +
        " <color=white>S</color>-sound {2}" +
        " <color=white>Esc</color>-exit</size></color>",
        OnOff(Time.timeScale > 0), OnOff(!gameData.music),
        OnOff(!gameData.sound)), style);
    }
}
