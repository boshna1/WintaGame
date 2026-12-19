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

    Vector2 mousePos;
    Vector3 worldPos;

    [SerializeField] float _reach;

    Vector3 _tempPos;
    Vector3 _tempPos2;
    Vector3 _tempPos3;

    [Header("Other References")]
    [SerializeField] _PlayerMovement _pm;
    [SerializeField] Camera _cam;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        CalculateMosue();
    }

     void OnEnable()
    {
        _lightAttack.action.Enable();
        _enableManual.action.Enable();
        _heavyAttack.action.Enable();
        _enableManual.action.performed += EnableManual;
    }

     void OnDisable()
    {
        _lightAttack.action.Disable();
        _enableManual.action.Disable();
        _heavyAttack.action.Disable();
        _enableManual.action.performed -= EnableManual;
    }

    void EnableManual(InputAction.CallbackContext obj)
    {
        _isManual = !_isManual;
        _pm._enableCam = !_isManual;
        if (_isManual)
        {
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
