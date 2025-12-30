using UnityEngine;
using UnityEngine.InputSystem;

public class ControlManager : MonoBehaviour
{
    PlayerInput playerInput;
    InputAction moveAction;
    public float speed = 5;

    Vector3 moveVec;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerInput = GetComponent<PlayerInput>();
        moveAction = playerInput.actions.FindAction("Move");
    }

    public void MovePlayer()
    {
        Vector2 direction = moveAction.ReadValue<Vector2>();
        moveVec = new Vector3(direction.x, 0, direction.y).normalized;
        transform.position += moveVec * speed * Time.deltaTime;
        transform.LookAt(transform.position + moveVec);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
