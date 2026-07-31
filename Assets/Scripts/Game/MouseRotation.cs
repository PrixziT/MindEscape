using UnityEngine;

public class MouseRotation : MonoBehaviour
{
    public float rotationSpeed = 10f;
    public bool resetOnDisable = true;

    private Quaternion _initialRotation;
    private Vector3 _lastMousePosition;
    private bool _isDragging = false;

    private void Awake()
    {
        _initialRotation = transform.rotation;
    }

    private void OnDisable()
    {
        _isDragging = false;

        if (resetOnDisable)
            transform.rotation = _initialRotation;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0)) // Left mouse button pressed
        {
            _isDragging = true;
            _lastMousePosition = Input.mousePosition;
        }
        else if (Input.GetMouseButtonUp(0)) // Left mouse button released
        {
            _isDragging = false;
        }

        if (_isDragging)
        {
            Vector3 delta = Input.mousePosition - _lastMousePosition;
            float rotationX = delta.y * rotationSpeed * Time.deltaTime;
            float rotationY = -delta.x * rotationSpeed * Time.deltaTime;

            transform.Rotate(Vector3.right, rotationX, Space.World);
            transform.Rotate(Vector3.up, rotationY, Space.World);

            _lastMousePosition = Input.mousePosition;
        }
    }
}
