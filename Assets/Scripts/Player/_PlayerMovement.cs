using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

public class _PlayerMovement : MonoBehaviour
{
    [Header("Action References")]
    [SerializeField] InputActionReference _move;
    [SerializeField] InputActionReference _sprint;
    [SerializeField] InputActionReference _look;
    [SerializeField] InputActionReference _jump;

    [Header("Additional References")]

    public CinemachineCamera _camera;

    [Header("Movement Variables")]

    [SerializeField] float _moveSpeed;
    [SerializeField] float _targetSpeed;
    [SerializeField] float _sprintSpeed;
    [SerializeField] float _walkSpeed;
    [SerializeField] float _currentSprintTime;
    [SerializeField] float _targetTime;
    [SerializeField] float _startSpeed;
    [SerializeField] float _timeToSprint;
    [SerializeField] float _timeToDecay;

    [SerializeField] float _jumpForce;

    [SerializeField] Rigidbody rb;

    bool isLerpSprint;

    Vector3 _moveDirection;

    bool isGrounded;

    Vector3 move;

    [Header("Look Variables")]
    [SerializeField] float _lookSensitivity;
    [SerializeField] float _yRotMax;
    [SerializeField] float _yRotMin;

    float _xRot;
    float _yRot;

    public bool _enableCam;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _enableCam = true;
        isGrounded = true;
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        UpdateCamera();
        if (isLerpSprint)
        {
            _currentSprintTime += Time.deltaTime;
            if (_moveSpeed != _targetSpeed)
            {
                _moveSpeed = Mathf.Lerp(_startSpeed, _targetSpeed, _currentSprintTime / _targetTime);
            }
            else
            {
                _currentSprintTime = 0;
                isLerpSprint = false;
            }
            
        }
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector3(_moveDirection.x * _moveSpeed, rb.linearVelocity.y, _moveDirection.z * _moveSpeed);
    }

    public void OnEnable()
    {
        _move.action.Enable();
        _sprint.action.Enable();
        _look.action.Enable();
        _jump.action.Enable();
        _move.action.performed += OnMove;
        _move.action.canceled += OnMove;
        _sprint.action.performed += Sprint;
        _sprint.action.canceled += Sprint;
        _look.action.performed += OnLook;
        _jump.action.performed += Jump;
    }

    public void OnDisable()
    {
        _move.action.Disable();
        _sprint.action.Disable();
        _look.action.Disable();
        _jump.action.Disable();

        _move.action.performed -= OnMove;
        _move.action.canceled -= OnMove;
        _sprint.action.performed -= Sprint;
        _sprint.action.canceled -= Sprint;
        _look.action.performed -= OnLook;
        _jump.action.performed -= Jump;
    }

    void OnMove(InputAction.CallbackContext obj)
    {
        move = obj.ReadValue<Vector2>(); 
    }

    void UpdateCamera()
    {
        Vector3 right = _camera.transform.right;
        Vector3 forward = _camera.transform.forward;

        right.y = 0;
        forward.y = 0;

        _moveDirection = (move.x * right) + (move.y * forward);
    }

    void Sprint(InputAction.CallbackContext obj)
    {
        if (obj.performed)
        {
            _startSpeed = _moveSpeed;
            _targetSpeed = _sprintSpeed;
            _targetTime = _timeToSprint;
            isLerpSprint = true;
           
        }
        else if (obj.canceled)
        {
            _startSpeed = _moveSpeed;
            _targetSpeed = _walkSpeed;
            _targetTime = _timeToDecay;
            isLerpSprint = true;
            
        }
    }

    void OnLook(InputAction.CallbackContext obj)
    {
        if (_enableCam)
        {
            Vector2 look = obj.ReadValue<Vector2>();

            _xRot += look.x * _lookSensitivity;
            _yRot -= look.y * _lookSensitivity;

            _yRot = Mathf.Clamp(_yRot, _yRotMin, _yRotMax);

            transform.rotation = Quaternion.Euler(0f, _xRot, 0f);

            _camera.transform.localRotation = Quaternion.Euler(_yRot, 0f, 0f);
        }
        
    }

    void Jump(InputAction.CallbackContext obj)
    {
        if (isGrounded)
        {
            rb.AddForce(new Vector3(rb.linearVelocity.x, _jumpForce, rb.linearVelocity.z),ForceMode.Impulse);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.tag == "Ground")
        {
            isGrounded = true;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.transform.tag == "Ground")
        {
            isGrounded = false;
        }
    }
}
