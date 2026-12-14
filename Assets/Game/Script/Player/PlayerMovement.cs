
using UnityEngine;
using UnityEngine.Rendering;

public class PlayerCharacterMovement : MonoBehaviour
{
    [SerializeField]
    private float _sprintSpeed = 2;

    [SerializeField]
    private float _walkSpeed = 1;
    
    [SerializeField]
    private CharacterController _characterController;

    [SerializeField]
    private float _gravityScale = 1;

    [SerializeField]
    private float _accelertion = 0.5f;

    private Vector3 _movementDirection;

    private Vector3 _velocityXZ;

    private float _velocityY;

    private bool _isGrounded;
    private bool _isSprint;
    public float _currentSpeed = 1;

    public bool IsSprint => _isSprint;

    public bool Enabled {get; private set;} = true;

    public void SetEnabled(bool isEnabled)
    {
        Enabled = isEnabled;
        if (isEnabled == false)
    {
        SetSprint(false);
        _movementDirection = Vector3.zero;
        _velocityXZ = Vector3.zero;
        _currentSpeed = _walkSpeed;
    }
    }

    public void SetMoveDirection(Vector2 inputDirection)
    {
        _movementDirection = new Vector3(inputDirection.x, 0, inputDirection.y);
    }

    public void SetSprint(bool isSprint)
    {
        _isSprint = isSprint;
        if(isSprint == true)
        {
            HUDManager.instance.StaminaUI.SetVisible(true);
        }
    }

    public void Move()
    {
        if (Enabled == true)
        {
            CaculateVelocityY();
            CalculateVelocityXZ();
            Vector3 velocity =  new Vector3(_velocityXZ.x,_velocityY,_velocityXZ.z);
            _characterController.Move(velocity * Time.deltaTime);
        }
        
    }

    private void Awake()
    {
        _currentSpeed = _walkSpeed;
    }
    private void Update()
    {
        CheckisGrounded();
        CalculateAcceleration();
        ResetVelocityY();
        Move();
    }

    private void CheckisGrounded()
    {
        LayerMask groundLayer = LayerMask.GetMask("Ground");
        _isGrounded = Physics.CheckSphere(transform.position, 0.5f, groundLayer);
    }

    private void CalculateAcceleration()
    {
        if (_movementDirection.magnitude > 0.01)
        {
            if (_isSprint)
            {
                _currentSpeed = _currentSpeed + _accelertion * Time.deltaTime;
            }
            else
            {
                _currentSpeed = _currentSpeed - _accelertion * Time.deltaTime;
            }
            _currentSpeed = Mathf.Clamp(_currentSpeed, _walkSpeed, _sprintSpeed);
        }
        else 
        {
            _currentSpeed = 0;
        }
    }

    private void CalculateVelocityXZ()
    {
        Transform cameraTransform = Camera.main.transform;
        Vector3 xDirection = _movementDirection.x * cameraTransform.right;
        Vector3 zDirection = _movementDirection.z * cameraTransform.forward;

        Vector3 Direction = xDirection + zDirection;
        Direction.y = 0;

        if (_movementDirection.magnitude > 0.01f)
        {
            _velocityXZ = Direction.normalized * _currentSpeed;
        }
        else
        {
            _velocityXZ = Vector3.zero;
        }
    }

    private void CaculateVelocityY()
    {
        _velocityY = _velocityY + Physics.gravity.y * _gravityScale * Time.deltaTime;
    }

    private void ResetVelocityY()
    {
        if (_isGrounded == true && _velocityY < 0)
        {
            _velocityY = -2;
        }
    }
}
