using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.InputSystem;

public class _ManualSwing : MonoBehaviour
{
    [Header("Input References")]
    [SerializeField] InputActionReference _lightAttack;
    [SerializeField] InputActionReference _heavyAttack;
    [SerializeField] InputActionReference _enableManual;

    [Header("Manual Swing Variables")]

    [SerializeField] GameObject _armBase;
    [SerializeField] GameObject _lArm;
    [SerializeField] GameObject _rArm;
    [SerializeField] GameObject _sword;
    Vector3 _swordPoint;

    [SerializeField] GameObject _handle1;
    [SerializeField] GameObject _handle2;

    bool _isManual;
    bool _isSwinging;
    bool _isThrusting;
    bool _updateArms;

    Vector2 mousePos;
    Vector3 worldPos;

    [SerializeField] float _reach;

    Vector3 _tempPos;
    Vector3 _tempPos2;
    Vector3 _tempPos3;

    [SerializeField] Vector3 _targetPos;
    Vector3 _currentPos;
    [SerializeField] Vector3 _swordPos;

    [SerializeField] Vector3 _antiVector;

    [Header("Other References")]
    [SerializeField] _PlayerMovement _pm;
    [SerializeField] Camera _cam;

    float _currentTime;
    [SerializeField] float _lightSwingDuration;
    [SerializeField] float _heavySwingDuration;
    float _targetDuration;

    bool _canSwing;

    Quaternion _startRot;
    Quaternion _currentRot;

    Quaternion _targetRot;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        CalculateMosue();
        if (_isSwinging)
        {
            Swinging();
        }
        if (_isThrusting)
        {
            Thrusting();
        }
    }

     void OnEnable()
    {
        _lightAttack.action.Enable();
        _enableManual.action.Enable();
        _heavyAttack.action.Enable();
        _enableManual.action.performed += EnableManual;
        _lightAttack.action.performed += OnAttack;
        _heavyAttack.action.performed += OnAttack;
    }

     void OnDisable()
    {
        _lightAttack.action.Disable();
        _enableManual.action.Disable();
        _heavyAttack.action.Disable();
        _enableManual.action.performed -= EnableManual;
        _lightAttack.action.performed -= OnAttack;
        _heavyAttack.action.performed -= OnAttack;
    }

    void EnableManual(InputAction.CallbackContext obj)
    {
        _isManual = !_isManual;
        _pm._enableCam = !_isManual;
        if (_isManual)
        {
            _updateArms = true;
            _tempPos = _lArm.transform.position;
            _tempPos2 = _rArm.transform.position;
            _tempPos3 = _sword.transform.position;
            _lArm.transform.parent = _handle1.transform;
            _rArm.transform.parent = _handle2.transform;
            _lArm.transform.position = _handle1.transform.position;
            _rArm.transform.position = _handle2.transform.position;
        }
        else
        {
            _lArm.transform.parent = _lArm.transform.parent.parent.parent;
            _rArm.transform.parent = _rArm.transform.parent.parent.parent;
            _lArm.transform.position = _tempPos;
            _rArm.transform.position = _tempPos2;
            _lArm.transform.localScale = new Vector3(0.257f, 0.257f, 0.257f);
            _lArm.transform.localScale = new Vector3(0.257f, 0.257f, 0.257f);
            _sword.transform.localRotation = Quaternion.Euler(0, 0, 0);
            _sword.transform.position = _tempPos3;
        }
    }

    void CalculateMosue()
    {
        mousePos = Mouse.current.position.ReadValue();
        worldPos = Camera.main.ScreenToWorldPoint(mousePos);

        Ray ray = _cam.ScreenPointToRay(mousePos);

        Debug.DrawRay(ray.origin, ray.direction * _reach, Color.green);
        if (_isManual)
        {
            UpdateArms(ray);
        }
        
    }

    void UpdateArms(Ray ray)
    {
        if (_updateArms)
        {
            _swordPoint = mousePos - new Vector2(Screen.width / 2, Screen.height / 2);
            float xAngle = 1 - _swordPoint.magnitude / new Vector2(Screen.width / 2, Screen.height / 2).magnitude;
            float angle = Mathf.Atan2(_swordPoint.y, _swordPoint.x) * Mathf.Rad2Deg;
            if (_swordPoint.magnitude < 160)
            {
                _sword.transform.localRotation = Quaternion.Euler(90 * xAngle, 0, 0);
            }
            else
            {
                _sword.transform.localRotation = Quaternion.Euler(65 * xAngle, 0, angle + 270);
            }

            _sword.transform.position = ray.origin + ray.direction * _reach;
        }
        
    }

    void OnAttack(InputAction.CallbackContext obj)
    {
        _updateArms = false;

        _currentPos = _sword.transform.position;
        

        if (_swordPoint.magnitude < 160)
        {
            _isThrusting = true;
            _targetPos = _currentPos + _cam.transform.forward * _reach;
        }
        else if (_swordPoint.magnitude > 160)
        {
            _isSwinging = true;
            _antiVector = _handle2.transform.position - _handle1.transform.position;

            _targetPos = _currentPos + _antiVector * 7.5f;

            _startRot = _sword.transform.rotation;
            _targetRot = _sword.transform.rotation * Quaternion.Euler(-180,0,0);

        }

        if (obj.action == _lightAttack.action)
        {  
            _targetDuration = _lightSwingDuration;
            _currentTime = 0;
        }
        else if (obj.action == _heavyAttack.action)
        {
            _targetDuration = _heavySwingDuration;
            _currentTime = 0;
        }
    }

    void Thrusting()
    {
        if (_isThrusting)
        {
            _currentTime += Time.deltaTime;
            if (_currentTime < _targetDuration)
            {
                _swordPos = Vector3.Lerp(_currentPos, _targetPos, _currentTime / _targetDuration);
                _sword.transform.position = _swordPos;
                
            }
            else if (_currentTime >= _targetDuration)
            {
                _isThrusting = false;
                _canSwing = false;
            }
        }
    }

    void Swinging()
    {
        if (_isSwinging)
        {
            _currentTime += Time.deltaTime;
            if (_currentTime < _targetDuration)
            {
                _swordPos = Vector3.Lerp(_currentPos, _targetPos, _currentTime / _targetDuration);
                _sword.transform.position = _swordPos;
                _currentRot = Quaternion.Lerp(_startRot, _targetRot, _currentTime / _targetDuration);
                _sword.transform.rotation = _currentRot;
            }
            else if (_currentTime >= _targetDuration)
            {
                _isSwinging = false;
                _canSwing = false;
            }
        }
                    
    }
}
