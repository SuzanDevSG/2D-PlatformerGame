using UnityEngine;
public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer spriteRenderer;
    private BoxCollider2D boxcoll;

    [SerializeField]private float speed = 5f;
    [SerializeField]private float jumpForce = 10f;
    [SerializeField]private LayerMask Ground;
    
    private Vector2 Axis;
    private enum MovementCondition { Idle, Running, Fall, Jump} ;
    

    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        boxcoll = GetComponent<BoxCollider2D>();

    }

    void FixedUpdate()
    {
        Axis.x = Input.GetAxisRaw("Horizontal");
        Axis.y = Input.GetAxisRaw("Jump");


        // Movement
        rb.velocity = new Vector2(Axis.x * speed,rb.velocity.y);

        // Jump
        if (IsGrounded())
        {
            //rb.AddForce(Vector3.up * jumpForce * Axis.y, ForceMode2D.Impulse);
            rb.velocity = new Vector2(rb.velocity.x, Axis.y * jumpForce);
        }
        
        if(transform.position.y < -3f)
        {
            FindObjectOfType<LevelManager>().Restart();
        }
        // Debug.Log(Axis.x);
        // Debug.Log(Axis.y);



        UpdateAnimation();


    }
    void UpdateAnimation()
    {
        MovementCondition State;
        if(Axis.x > 0)
        {
            State = MovementCondition.Running;
            spriteRenderer.flipX =false ;
        }
        
        else if(Axis.x < 0)
        {
            State = MovementCondition.Running;
            spriteRenderer.flipX =true ;
        }
        else{
            State = MovementCondition.Idle;
        }

        if(rb.velocity.y > .1f)
            State = MovementCondition.Jump;
        else if(rb.velocity.y < -.1f)
            State = MovementCondition.Fall;
        

        anim.SetInteger("State",(int)State);
        

    }

    private bool IsGrounded()
    {
        Debug.Log("is grounded");
        return Physics2D.BoxCast(boxcoll.bounds.center,boxcoll.bounds.size,0f,Vector2.down,.01f,Ground);
    }

}