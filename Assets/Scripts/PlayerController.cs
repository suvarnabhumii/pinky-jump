using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 5f;
    public float jumpForce = 10f;
    [Range(0, 1)] public float jumpCutMultiplier = 0.5f;

    [Header("Health & Score")]
    public int score = 0;
    public int lives = 3;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI livesText;

    [Header("Audio Settings")]
    public AudioSource jumpSound;
    public AudioSource coinSound;
    public AudioSource damageSound;
    public AudioSource winSound;

    [Header("Mute Settings")]
    public Image muteButtonImage;
    public Sprite soundOnSprite;
    public Sprite soundOffSprite;
    private bool isMuted = false;

    [Header("Pause Settings")]
    public GameObject pausePanel;
    private bool isPaused = false;

    [Header("Checkpoint Settings")] // Fitur Baru
    public Sprite checkpointActiveSprite;

    [Header("Finish Settings")]
    public GameObject winScreen;
    private bool isFinished = false;
    private Vector3 startPosition;

    [Header("Ground Check")]
    public LayerMask groundLayer;
    public Transform groundCheck;
    public float checkRadius = 0.2f;

    private Rigidbody2D rb;
    private Animator anim;
    private bool isGrounded;
    private bool facingRight = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        // Simpan posisi awal sebagai checkpoint pertama
        startPosition = transform.position;

        UpdateScoreUI();
        UpdateLivesUI();

        if (winScreen != null) winScreen.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);

        Time.timeScale = 1f;
        AudioListener.pause = isMuted;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) ResumeGame();
            else PauseGame();
        }

        if (isFinished || isPaused || rb == null) return;

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer);
        if (anim != null) anim.SetBool("isGrounded", isGrounded);

        float moveInput = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);

        if (anim != null) anim.SetFloat("Speed", Mathf.Abs(moveInput));

        if (moveInput > 0 && !facingRight) Flip();
        else if (moveInput < 0 && facingRight) Flip();

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            if (jumpSound != null) jumpSound.Play();
        }

        if (Input.GetButtonUp("Jump") && rb.linearVelocity.y > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * jumpCutMultiplier);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 1. Ambil Koin/Item
        if (collision.CompareTag("Collectible"))
        {
            score += 1;
            UpdateScoreUI();
            if (coinSound != null) coinSound.Play();
            Destroy(collision.gameObject);
        }

        // 2. Simpan Checkpoint
        if (collision.CompareTag("Checkpoint"))
        {
            startPosition = collision.transform.position;
            Debug.Log("Checkpoint tersimpan!");

            // Ganti visual bendera jika ada sprite-nya
            SpriteRenderer sr = collision.GetComponent<SpriteRenderer>();
            if (sr != null && checkpointActiveSprite != null)
            {
                sr.sprite = checkpointActiveSprite;
            }
        }

        // 3. Garis Finish
        if (collision.CompareTag("Finish") && !isFinished)
        {
            WinGame();
        }

        // 4. Jatuh/Kena Duri
        if (collision.CompareTag("FallZone"))
        {
            TakeDamage();
        }
    }

    // --- LOGIKA MENEMPEL PADA MOVING BLOCK ---
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("MovingBlock"))
        {
            transform.SetParent(collision.transform);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("MovingBlock"))
        {
            transform.SetParent(null);
        }
    }

    public void TakeDamage()
    {
        lives -= 1;
        UpdateLivesUI();

        if (damageSound != null) damageSound.Play();
        if (anim != null) anim.SetTrigger("hit");

        if (lives <= 0)
        {
            RestartLevel();
        }
        else
        {
            // Teleport ke checkpoint terakhir, bukan awal level
            transform.position = startPosition;
            rb.linearVelocity = Vector2.zero;
        }
    }

    // --- SISTEM PAUSE & UI ---
    public void PauseGame()
    {
        isPaused = true;
        if (pausePanel != null) pausePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        isPaused = false;
        if (pausePanel != null) pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void ToggleMute()
    {
        isMuted = !isMuted;
        AudioListener.pause = isMuted;
        if (muteButtonImage != null) muteButtonImage.sprite = isMuted ? soundOffSprite : soundOnSprite;
    }

    void UpdateLivesUI() { if (livesText != null) livesText.text = "Lives: " + lives; }
    void UpdateScoreUI() { if (scoreText != null) scoreText.text = "Score: " + score; }

    public void LoadLevel(int levelIndex) { Time.timeScale = 1f; SceneManager.LoadScene(levelIndex); }
    public void RestartLevel() { Time.timeScale = 1f; SceneManager.LoadScene(SceneManager.GetActiveScene().name); }
    public void GoToHome() { Time.timeScale = 1f; SceneManager.LoadScene("SampleScene"); }

    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    void WinGame()
    {
        isFinished = true;
        if (winSound != null) winSound.Play();
        if (rb != null) { rb.linearVelocity = Vector2.zero; rb.simulated = false; }
        if (anim != null) anim.SetFloat("Speed", 0);
        if (winScreen != null) winScreen.SetActive(true);
    }

    void Flip()
    {
        facingRight = !facingRight;
        Vector3 scaler = transform.localScale;
        scaler.x *= -1;
        transform.localScale = scaler;
    }
}