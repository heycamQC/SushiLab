
using UnityEngine;
using System.Collections;

public class SushiPiece : MonoBehaviour
{
    public TowerGameController gameController;
    public TowerSpawner spawner;

    private Rigidbody2D rb;
    private Collider2D pieceCollider;

    private bool hasDropped = false;
    private bool hasScored = false;
    private bool checking = false;

    // Para identificar la primera pieza
    private bool isFirstPiece = false;

    private float supportHeight;
    private float settledHeight;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        pieceCollider = GetComponent<Collider2D>();
    }

    public void Initialize(
        TowerGameController controller,
        TowerSpawner towerSpawner,
        float currentSupportHeight)
    {
        gameController = controller;
        spawner = towerSpawner;
        supportHeight = currentSupportHeight;

        // La primera pieza es la unica que puede
        // tocar la plataforma sin perder.
        isFirstPiece = gameController.score == 0;
    }

    public void SetDropped()
    {
        hasDropped = true;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!hasDropped || gameController == null ||
            gameController.gameOver)
            return;

        // Si toca la plataforma y no es la primera,
        // termina el juego inmediatamente.
        if (collision.gameObject.CompareTag("Platform"))
        {
            if (!isFirstPiece)
            {
                Debug.Log(
                    "GAME OVER: una pieza toco la plataforma."
                );

                gameController.GameOver();
            }
        }
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (!hasDropped || gameController == null ||
            gameController.gameOver)
            return;

        bool touchingPlatform =
            collision.gameObject.CompareTag("Platform");

        bool touchingSushi =
            collision.gameObject.CompareTag("Sushi");

        // Seguridad por si el contacto ya existia.
        if (touchingPlatform && !isFirstPiece)
        {
            gameController.GameOver();
            return;
        }

        if (hasScored || checking)
            return;

        if (touchingPlatform || touchingSushi)
        {
            StartCoroutine(CheckStability());
        }
    }

    IEnumerator CheckStability()
    {
        checking = true;

        yield return new WaitForSeconds(0.4f);

        if (gameController.gameOver)
        {
            checking = false;
            yield break;
        }

        if (rb.linearVelocity.magnitude < 0.65f &&
            Mathf.Abs(rb.angularVelocity) < 35f)
        {
            hasScored = true;
            settledHeight = transform.position.y;

            gameController.AddPoint(
                pieceCollider.bounds.max.y
            );

            spawner.PieceSettled();
        }

        checking = false;
    }

    void Update()
    {
        if (!hasDropped || gameController == null ||
            gameController.gameOver)
            return;

        // Detectar piezas que salen por los lados.
        if (Mathf.Abs(transform.position.x) > 4f)
        {
            gameController.GameOver();
            return;
        }

        if (!hasScored)
        {
            // Si una pieza cae demasiado
            // por debajo del soporte.
            if (transform.position.y < supportHeight - 2.2f)
            {
                gameController.GameOver();
            }
        }
        else
        {
            // Si una pieza que ya sumo puntos
            // se cae de la torre.
            if (transform.position.y < settledHeight - 2f)
            {
                gameController.GameOver();
            }
        }
    }
}
