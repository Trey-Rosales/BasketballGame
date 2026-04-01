using UnityEngine;
using TMPro;

public class BasketballGame2D : MonoBehaviour
{
    public Rigidbody2D rb;
    public Rigidbody2D rbDefense;
    public Transform spawnPoint;
    public Transform hoop;

    public TMP_Text shotText;
    public TMP_Text scoreText;

    private float power = 6f;
    private float angle = 70f;

    private int score = 0;
    //private Vector3 defenderStartPos;

    private float defenderMoveSpeed = 5f;

    void Start()
    {
        ResetBall();
        UpdateScoreUI();
        //defenderStartPos = rbDefense.transform.position;
    }

    void Update()
    {
        HandleInput();
        MoveDefenderManual();
        UpdateUI();

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Shoot();
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            ResetBall();
        }
    }

    void HandleInput()
    {
        if (Input.GetKey(KeyCode.W))
            angle += 3f * Time.deltaTime;

        if (Input.GetKey(KeyCode.S))
            angle -= 3f * Time.deltaTime;

        if (Input.GetKey(KeyCode.D))
            power += 1f * Time.deltaTime;

        if (Input.GetKey(KeyCode.A))
            power -= 1f * Time.deltaTime;

        power = Mathf.Clamp(power, 1f, 10f);
        angle = Mathf.Clamp(angle, 0f, 90f);
    }

    void MoveDefenderManual()
    {
        Vector2 move = Vector2.zero;

        if (Input.GetKey(KeyCode.UpArrow))
            move.y += 1;

        if (Input.GetKey(KeyCode.DownArrow))
            move.y -= 1;

        // if (Input.GetKey(KeyCode.RightArrow))
        //     move.x += 1;

        // if (Input.GetKey(KeyCode.LeftArrow))
        //     move.x -= 1;

        rbDefense.linearVelocity = move.normalized * defenderMoveSpeed;
    }

    void Shoot()
    {
        float radians = angle * Mathf.Deg2Rad;

        Vector2 force = new Vector2(
            Mathf.Cos(radians),
            Mathf.Sin(radians)
        ) * power * 2f;

        rb.linearVelocity = Vector2.zero;

        transform.position = spawnPoint.position;

        rb.AddForce(force, ForceMode2D.Impulse);
    }

    public void AddScore()
    {
        score++;
        UpdateScoreUI();

        Invoke(nameof(ResetAfterShot), 1.5f);
    }

    void ResetAfterShot()
    {
        ResetBall();
        //ResetDefense();
    }

    void ResetBall()
    {
        rb.linearVelocity = Vector2.zero;
        transform.position = spawnPoint.position;
    }

    // void ResetDefense()
    // {
    //     rbDefense.linearVelocity = Vector2.zero;
    //     rbDefense.position = defenderStartPos;
    //     rbDefense.rotation = 0f;
    // }

    void UpdateUI()
    {
        shotText.text =
            $"Power: {power:F1}\n" +
            $"Angle: {angle:F1}";
    }

    void UpdateScoreUI()
    {
        scoreText.text = $"Score: {score}";
    }
}