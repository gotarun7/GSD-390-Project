using UnityEngine;
using TMPro;

public class BasketController : MonoBehaviour
{
    public float moveSpeed = 10f;
    public int applesToWin = 10;
    public TextMeshProUGUI statusText;

    private int score = 0;
    private bool gameOver = false;

    void Start()
    {
        // Make sure the game runs at normal speed when starting
        Time.timeScale = 1f;

        if (statusText != null)
        {
            statusText.text = "";
        }
    }

    void Update()
    {
        if (gameOver)
        {
            return;
        }

        float horizontalInput = Input.GetAxis("Horizontal");
        transform.Translate(Vector3.right * horizontalInput * moveSpeed * Time.deltaTime);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (gameOver)
        {
            return;
        }

        score++;
        Destroy(collision.gameObject);

        if (score >= applesToWin)
        {
            gameOver = true;
            statusText.text = "You Win!";
            Time.timeScale = 0f;
        }
        else
        {
            statusText.text = "Score " + score;
        }
    }

    // Our ground object will call this method if an apple slips past the basket
    public void TriggerLose()
    {
        if (gameOver)
        {
            return;
        }

        gameOver = true;
        statusText.text = "You Lose!";
        Time.timeScale = 0f;
    }
}