using UnityEngine;
using UnityEngine.InputSystem;

// 1.1 START HERE
public class RotateCamera : MonoBehaviour
{
    public float rotationSpeed;

    private InputAction moveAction;

    void Awake()
    {
        moveAction = InputSystem.actions.FindAction("Move");
    }

    void Update()
    {
        var moveActionValue = moveAction.ReadValue<Vector2>();
        var horizontalInput = moveActionValue.x;
        transform.Rotate(Vector3.up, rotationSpeed * horizontalInput * Time.deltaTime);
    }
}
