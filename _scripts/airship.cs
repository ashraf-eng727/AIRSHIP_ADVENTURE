using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;


public class Airship : MonoBehaviour
{
    const int left_button = 0;

    [Header("Movement")]
    [SerializeField] TextMeshPro _scoreText;
    [SerializeField] float _flapForce = 8f;
    [SerializeField] float _rotationMultiplier = 5f;

    [Header("Vertical Limits")]
    [SerializeField] float _maxHeight = 4f;
    [SerializeField] float _minHeight = -4f;
    [SerializeField] GameUIManager uiManager;

    Rigidbody2D rb;
    int _score;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Time.timeScale = 1f;
    }

    void Update()
    {
        // Input
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(left_button))
        {
            Flap();
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            ReloadScene();
        }

        // Rotate based on vertical velocity
        rb.MoveRotation(rb.linearVelocityY * _rotationMultiplier);
    }

    void FixedUpdate()
    {
        // Clamp position without freezing physics
        float clampedY = Mathf.Clamp(transform.position.y, _minHeight, _maxHeight);
        transform.position = new Vector3(transform.position.x, clampedY, transform.position.z);
    }

    void Flap()
    {
        // Prevent flapping above top
        if (transform.position.y >= _maxHeight)
            return;

        rb.linearVelocityY = 0f;
        rb.AddForce(Vector2.up * _flapForce, ForceMode2D.Impulse);
    }

   void OnCollisionEnter2D(Collision2D collision)
{
    uiManager.ShowGameOver();
}

    void OnTriggerEnter2D(Collider2D collision)
    {
        _score=_score+10;
        _scoreText.text = _score.ToString();
    }

    void ReloadScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
