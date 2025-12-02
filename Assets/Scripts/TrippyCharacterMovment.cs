using UnityEngine;

public class TrippyCharacterMovment : MonoBehaviour
{
    public LayerMask jumpableGround;

    public enum MovementState { idle, running, jumping, falling }
    public MovementState state;

    private Animator _animator;
    private Rigidbody2D _rb;
    private SpriteRenderer _spriteRenderer;
    private PolygonCollider2D _collider;

    float dirX = 0;

    [SerializeField] private float moveSpeed;
    [SerializeField] private float jumpForce;
    [SerializeField] private bool useDownArrowToJump = true;

    private static bool isControlsFlipped = true; 


    void Start()
    {
         _animator = GetComponent<Animator>();
        _rb = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _collider = GetComponent<PolygonCollider2D>();
    }

    void Update()
    {
        if (GameManager.instance.IsGameRunning == false)
        {
            return;
        }

        dirX = Input.GetAxisRaw("Horizontal");

        if (isControlsFlipped)
        {
            dirX = -dirX;
        }

        _rb.linearVelocity = new Vector2(dirX * moveSpeed, _rb.linearVelocity.y);

         if ((Input.GetKeyDown(KeyCode.Space) ||
            (!isControlsFlipped && Input.GetKeyDown(KeyCode.UpArrow)) ||
            (isControlsFlipped && Input.GetKeyDown(KeyCode.DownArrow))) && IsGrounded())
        {
           float jumpDirection = GravityManager.instance.gravityFlipped ? -1f : 1f;
           _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, jumpForce * jumpDirection);
           
           GetComponent<CharacterSoundManager>().PlayJump();
        }


        UpdateAnimationState();
    }

    void UpdateAnimationState()
    {
        if (dirX > 0f)
        {
            _spriteRenderer.flipX = false;
            state = MovementState.running;
        }
        else if (dirX < 0f)
        {
            _spriteRenderer.flipX = true;
            state = MovementState.running;
        }
        else
        {
            state = MovementState.idle;
        }

        float vertical = _rb.linearVelocity.y;
        if (GravityManager.instance.gravityFlipped)
        {
            if (vertical < -0.1f)
                state = MovementState.jumping;
            else if (vertical > 0.1f)
                state = MovementState.falling;
        }
        else
        {
            if (vertical > 0.1f)
                state = MovementState.jumping;
            else if (vertical < -0.1f)
                state = MovementState.falling;
        }


        _animator.SetInteger("state", (int)state);
    }

    bool IsGrounded()
    {
        Vector2 castDirection = GravityManager.instance.gravityFlipped ? Vector2.up : Vector2.down;

        return Physics2D.BoxCast(_collider.bounds.center, _collider.bounds.size, 0f, castDirection, 0.1f, jumpableGround);
    }


    public static void ToggleControls()
    {
        isControlsFlipped = !isControlsFlipped; 
    }
}
