using UnityEngine;
using UnityEngine.Rendering;

public class PlayerMovement : MonoBehaviour
{
    private PlayerFullness full;

    private PlayerCropInteractor cropInteractor;

    [Header("Move Settings")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Rotate Settings")]
    [SerializeField] private float rotateSpeed = 180f;

    [Header("Components")]
    [SerializeField] private Animator animator;

    private float moveInput;
    private float rotateInput;

    private void Awake()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
        full = GetComponent<PlayerFullness>();
        cropInteractor = GetComponent<PlayerCropInteractor>();
    }

    private void Update()
    {
        InputUpdate();
        Move();
        Rotate();
        UpdateAnimation();
    }

    private void InputUpdate()
    {
        moveInput = Input.GetAxisRaw("Vertical");      // W, S
        rotateInput = Input.GetAxisRaw("Horizontal");  // A, D
    }

    private void Move()
    {
        if (cropInteractor.stop)
        {
            return;
        }

        Vector3 moveDir = transform.forward * moveInput;

        if(moveInput > 0)
        {
            full.AddFullness(-1*Time.deltaTime);
        }

        transform.position += moveDir * (moveSpeed*(1 - (full.CurrentFullness / full.MaxFullness)*0.7f)) * Time.deltaTime;
    }

    private void Rotate()
    {
        transform.Rotate(Vector3.up * rotateInput * rotateSpeed * Time.deltaTime);
    }

    private void UpdateAnimation()
    {
        bool isWalking = moveInput != 0f;

        animator.SetBool("walk", isWalking);
    }

    public void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("door"))
        {
            if (Input.GetKey(KeyCode.E))
            {
                if(full.CurrentFullness >0)
                {
                    GameManager.instance.DoorHp -= 5 * Time.deltaTime;
                    full.AddFullness(-5 * Time.deltaTime);
                    cropInteractor.stop = true;
                }
                else
                {
                    cropInteractor.stop = false;
                }
            }
            else
            {
                cropInteractor.stop = false;
            }
        }
    }
}