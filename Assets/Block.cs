using UnityEngine;

public class Block : MonoBehaviour
{
    private float timer = 0f;

    private void Update()
    {
        timer += Time.deltaTime;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Only allow collision with player after safeTime
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log($"{gameObject.name} collided with {collision.gameObject.name} at start");

            Time.timeScale = 0f;

            GameManager gm = GameObject.FindFirstObjectByType<GameManager>();
            if (gm != null)
            {
                gm.GameOver();
            }
        }

        // Destroy when hitting ground
        if (collision.gameObject.CompareTag("Ground"))
        {
            Destroy(gameObject);
        }
    }
}