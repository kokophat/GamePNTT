using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;

    private Rigidbody2D rb;
    private Animator anim;

    private Vector2 movement;
    private Vector2 lastMove = Vector2.down;

    private float interactRadius = 1f;
    public LayerMask npcLayerMask;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        HandleInput();
        HandleAnimation();

        if (Input.GetKeyDown(KeyCode.E))
        {
            Collider2D hit = Physics2D.OverlapCircle(transform.position, interactRadius, npcLayerMask);
            if (hit != null)
            {
                NPCQuestGiver npc = hit.GetComponent<NPCQuestGiver>();
                if (npc != null)
                {
                    npc.Interact();
                    QuestUIManager.Instance.RefreshQuestUI();
                }
            }
        }
    }

    void FixedUpdate()
    {
        Move();
    }

    // ================= INPUT =================
    void HandleInput()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        movement = movement.normalized;

        if (movement != Vector2.zero)
        {
            lastMove = movement;
        }
    }

    // ================= MOVE =================
    void Move()
    {
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
    }

    // ================= ANIMATION =================
    void HandleAnimation()
    {
        bool isMoving = movement != Vector2.zero;

        anim.SetBool("isMoving", isMoving);

        if (isMoving)
        {
            anim.SetFloat("MoveX", movement.x);
            anim.SetFloat("MoveY", movement.y);
        }
        else
        {
            // Idle giữ hướng cuối
            anim.SetFloat("MoveX", lastMove.x);
            anim.SetFloat("MoveY", lastMove.y);
        }
    }
}