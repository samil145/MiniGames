using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameObject shapePrefab;
    public List<Sprite> shapeSprites;
    public RectTransform spawnArea;
    public TextMeshProUGUI instructionText;
    public CanvasGroup instructionGroup;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highestScoreText;
    public GameObject gameOverPanel;

    private Dictionary<string, Sprite> shapeDict = new Dictionary<string, Sprite>();
    private string[] shapeNames = { "Dairelere", "Hilallere", "Kalplere", "Beşgenlere", "Karelere", "Yıldızlara", "Üçgenlere" };

    private Dictionary<string, Color> colorDict = new Dictionary<string, Color>()
    {
        { "Kırmızı",    new Color(0.6f, 0f, 0f) },
        { "Yeşil",  new Color(0f, 0.5f, 0f) },
        { "Mavi",   new Color(0f, 0f, 0.6f) },
        { "Sarı", new Color(0.6f, 0.6f, 0f) }
    };

    private List<string> colorNames;

    private string currentTargetShape;
    private Color currentTargetColor;
    private string currentTargetColorName;

    private int score = 0;
    private int highestScore = 0;
    private int waveIndex = 0;
    private bool gameOver = false;

    private List<GameObject> activeShapes = new List<GameObject>();
    public bool IsGameOver => gameOver;

    void Awake()
    {
        if (Instance == null) Instance = this;

        for (int i = 0; i < shapeNames.Length; i++)
        {
            shapeDict[shapeNames[i]] = shapeSprites[i];
        }

        colorNames = new List<string>(colorDict.Keys);
    }

    void Start()
    {
        highestScore = PlayerPrefs.GetInt("HighestScore", 0);
        highestScoreText.text = $"En Yüksek Skor: {highestScore}";
        score = 0;
        scoreText.text = $"Skor: {score}";
        StartCoroutine(GameLoop());
    }

    IEnumerator GameLoop()
    {
        while (!gameOver)
        {
            waveIndex++;
            SetupNewWave();
            yield return FadeInstruction(true);
            yield return new WaitForSeconds(1.5f);
            yield return FadeInstruction(false);

            yield return SpawnWave();

            yield return new WaitForSeconds(1.5f);
        }
    }

    void SetupNewWave()
    {
        currentTargetShape = shapeNames[Random.Range(0, shapeNames.Length)];
        currentTargetColorName = colorNames[Random.Range(0, colorNames.Count)];
        currentTargetColor = colorDict[currentTargetColorName];

        instructionText.text = $"Tüm {currentTargetColorName} {currentTargetShape} dokun";
    }

    IEnumerator SpawnWave()
    {
        int shapeCount = 6 + waveIndex;
        float spawnDelay = Mathf.Max(0.3f, 1.2f - waveIndex * 0.1f);
        int correctShapeIndex = Random.Range(0, shapeCount);

        for (int i = 0; i < shapeCount; i++)
        {
            string shape;
            Color color;
            string colorName;
            bool isTarget = false;

            if (i == correctShapeIndex)
            {
                shape = currentTargetShape;
                color = currentTargetColor;
                colorName = currentTargetColorName;
                isTarget = true;
            }
            else
            {
                shape = shapeNames[Random.Range(0, shapeNames.Length)];
                colorName = colorNames[Random.Range(0, colorNames.Count)];
                color = colorDict[colorName];
            }

            SpawnShape(shape, color, isTarget);
            yield return new WaitForSeconds(spawnDelay);
        }
    }

    void SpawnShape(string shape, Color color, bool isTarget)
    {
        Vector2 spawnPos = GetRandomSpawnPosition();
        GameObject go = Instantiate(shapePrefab, spawnPos, Quaternion.identity);
        activeShapes.Add(go);

        ShapeBehavior sb = go.GetComponent<ShapeBehavior>();
        sb.Init(shapeDict[shape], shape, color, 2f + waveIndex * 0.3f, isTarget);
    }

    Vector2 GetRandomSpawnPosition()
    {
        Rect rect = spawnArea.rect;
        float localX = Random.Range(rect.xMin, rect.xMax);
        float localY = rect.yMax;

        Vector2 localPoint = new Vector2(localX, localY);
        Vector2 worldPos = spawnArea.TransformPoint(localPoint);
        return new Vector3(worldPos.x, worldPos.y, 0);
    }

    public void CheckSelection(ShapeBehavior tapped)
    {
        if (gameOver) return;

        bool correct = tapped.shapeName == currentTargetShape && tapped.shapeColor == currentTargetColor;
        Destroy(tapped.gameObject);

        if (correct)
        {
            score++;
            scoreText.text = $"Skor: {score}";

            if (score > highestScore)
            {
                highestScore = score;
                highestScoreText.text = $"En Yüksek Skor: {highestScore}";
                PlayerPrefs.SetInt("HighestScore", highestScore);
            }
        }
        else
        {
            TriggerGameOver();
        }
    }

    public void TriggerGameOver()
    {
        gameOver = true;
        instructionGroup.alpha = 0f;
        gameOverPanel.SetActive(true);

        foreach (GameObject shape in activeShapes)
        {
            if (shape != null)
                Destroy(shape);
        }

        activeShapes.Clear();
        StopAllCoroutines();
    }

    IEnumerator FadeInstruction(bool fadeIn)
    {
        float time = 0f;
        float duration = 0.4f;
        float start = fadeIn ? 0 : 1;
        float end = fadeIn ? 1 : 0;

        while (time < duration)
        {
            float alpha = Mathf.Lerp(start, end, time / duration);
            instructionGroup.alpha = alpha;
            time += Time.deltaTime;
            yield return null;
        }

        instructionGroup.alpha = end;
    }

    public void RestartGame()
    {
        PlayerPrefs.Save();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ExitGame()
    {
        PlayerPrefs.Save(); // make sure scores or settings are saved
        Application.Quit();

    #if UNITY_EDITOR
    // This only works in the editor to simulate quit
        UnityEditor.EditorApplication.isPlaying = false;
    #endif
    }
}

