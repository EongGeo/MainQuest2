using UnityEngine;

public class Player : MonoBehaviour
{
    private PlayerInput input;
    private PlayerMovement movement;
    private PlayerAnim anim;

    private void Awake()
    {
        input = gameObject.AddComponent<PlayerInput>();
        movement = gameObject.AddComponent<PlayerMovement>();
        anim = gameObject.AddComponent<PlayerAnim>();
    }

    private void Update()
    {
        //작동해라
    }
}

