using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    [SerializeField] private KeyCode forwardKey = KeyCode.W;
    [SerializeField] private KeyCode backKey = KeyCode.S;
    [SerializeField] private KeyCode leftKey = KeyCode.A;
    [SerializeField] private KeyCode rightKey = KeyCode.D;
    [SerializeField] private KeyCode jumpKey = KeyCode.J;

    private Vector3 inputVector;
    private float xInput;
    private float zInput;
    private bool isJumping;

    public Vector3 InputVector
    {
        get { return inputVector; }
    }
    public bool IsJumping
    {
        get { return isJumping; }
    }
    private void Update()
    {
        xInput = 0;
        zInput = 0;
        isJumping = false;

        if (Input.GetKey(forwardKey)) zInput++;
        if (Input.GetKey(backKey)) zInput--;
        if (Input.GetKey(leftKey)) xInput--;
        if (Input.GetKey(rightKey)) xInput++;
        if (Input.GetKey(jumpKey)) isJumping = true;

        inputVector = new Vector3(xInput, 0f, zInput);
    }
}
