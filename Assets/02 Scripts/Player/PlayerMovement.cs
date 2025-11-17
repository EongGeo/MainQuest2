using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 7.0f;
    [SerializeField] private float gravity = -9.8f;
    [SerializeField] private float jumpForce = 10.0f;
    [SerializeField] private float rotationSpeed = 10.0f;

    private CharacterController cc;
    private PlayerInput m_Input;
    private float velocityY = 0f;

    public CharacterController Controller
    {
        get { return cc; }
    }
    private void Awake()
    {
        cc = GetComponent<CharacterController>();
        m_Input = GetComponent<PlayerInput>();
    }
    private void Update()
    {
        Vector3 inputDir = m_Input.InputVector;

        if (IsGrounded())
        {
            if (m_Input.IsJumping)
            {
                velocityY = jumpForce; 
            }
            else
            {
                velocityY = -1f; 
            }
        }
        else
        {
            velocityY += gravity * Time.deltaTime; 
        }

        if (inputDir.magnitude > 0.1f)
        {
            inputDir = inputDir.normalized;

            Quaternion targetRotation = Quaternion.LookRotation(inputDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        Vector3 move = inputDir * moveSpeed;
        move.y = velocityY;

        cc.Move(move * Time.deltaTime);
    }
    public bool IsGrounded()
    {
        if (cc.isGrounded) return true;
        return Physics.Raycast(transform.position + Vector3.up * 0.1f, Vector3.down, 0.26f);
    }
}
