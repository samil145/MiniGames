using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class ShapeBehavior : MonoBehaviour
{
    public string shapeName;
    public Color shapeColor;
    public bool isCorrectTarget = false;

    private float fallSpeed = 2f;
    private SpriteRenderer sr;
    private BoxCollider2D col;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<BoxCollider2D>();
    }

    void Update()
    {
        transform.position -= new Vector3(0, fallSpeed * Time.deltaTime, 0);

        if (transform.position.y < -6f)
        {
            if (isCorrectTarget && !GameManager.Instance.IsGameOver)
            {
                GameManager.Instance.TriggerGameOver();
            }

            Destroy(gameObject);
        }
    }

    public void Init(Sprite sprite, string shape, Color color, float speed, bool isTarget)
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<BoxCollider2D>();

        sr.sprite = sprite;
        sr.color = color;
        shapeName = shape;
        shapeColor = color;
        fallSpeed = speed;
        isCorrectTarget = isTarget;

        col.size = sprite.bounds.size;
        col.offset = sprite.bounds.center;
    }

    void OnMouseDown()
    {
        GameManager.Instance.CheckSelection(this);
    }
}
