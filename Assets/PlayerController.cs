using UnityEngine;
using UnityEngine.InputSystem; // new Input System

public class PlayerController : MonoBehaviour
{
    public float speed = 8f;
    private Animator anim;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        float move = 0f;

        // Keyboard movement
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) move = -1f;
        else if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) move = 1f;

        // Move the player
        transform.Translate(Vector2.right * move * speed * Time.deltaTime);

        // Set animation
        anim.SetFloat("Speed", Mathf.Abs(move));

        // Flip sprite
        spriteRenderer.flipX = move < 0;
    }
}