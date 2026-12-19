using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] Vector2 minBounds = new Vector2(-20f, -20f);
    [SerializeField] Vector2 maxBounds = new Vector2(20f, 20f);

    Rigidbody2D rb;
    SpriteRenderer sr;
    InputAction moveAction;
    Vector2 input;
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        
        moveAction = new InputAction("Move", InputActionType.Value);
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/upArrow")
            .With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/leftArrow")
            .With("Right", "<Keyboard>/rightArrow");
        moveAction.AddBinding("<Gamepad>/leftStick");
    }
    void OnEnable() => moveAction.Enable();
    void OnDisable() => moveAction.Disable();


    // Update is called once per frame
    void Update()
    {
        input = moveAction.ReadValue<Vector2>();
        if (input.sqrMagnitude >1f) input.Normalize();

        if(input.x != 0) sr.flipX = input.x < 0;
    }

    void FixedUpdate()
    {
        rb.linearVelocity = input * moveSpeed;

        Vector2 pos = rb.position;
        pos.x = Mathf.Clamp(pos.x, minBounds.x, maxBounds.x);
        pos.y = Mathf.Clamp(pos.y, minBounds.y, maxBounds.y);
        if (pos != rb.position) rb.position = pos;
    }


}
