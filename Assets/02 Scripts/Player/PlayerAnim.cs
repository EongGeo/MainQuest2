using UnityEngine;

public class PlayerAnim : MonoBehaviour
{
    private PlayerInput m_Input;
    private PlayerMovement m_Movement;

    private Animator anim;

    private static readonly int speedHash = Animator.StringToHash("Speed");
    private static readonly int isJumpingHash = Animator.StringToHash("IsJumping");

    private void Awake()
    {
        m_Input = GetComponent<PlayerInput>();
        m_Movement = GetComponent<PlayerMovement>();
        anim = GetComponent<Animator>();
    }
    private void Update()
    {
        float speed = Mathf.Abs(m_Input.InputVector.x) + Mathf.Abs(m_Input.InputVector.z);
        bool jumpPlaying = m_Input.IsJumping && !m_Movement.IsGrounded();

        anim.SetFloat(speedHash, speed);
        anim.SetBool(isJumpingHash, jumpPlaying);
    }
}
