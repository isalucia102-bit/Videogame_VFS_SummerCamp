using System;
using Unity.VisualScripting;
using UnityEngine;



public class PlayerControler : MonoBehaviour
{
    private Rigidbody _rb;
    private Camera _mainCam;
    private Vector3 _aimPoint;
    private float _currentSpeed;

    [SerializeField] private InputReader _input;
    [SerializeField] private float _moveSpeed = 4f;
    [SerializeField] private float _groundPlaneHeigth;
    [SerializeField] private Transform _aimPivot;
    [SerializeField] private float _aimShooting = 10f;

    [SerializeField] private Animator _animator;
    private float  _runSpeed;

    [SerializeField] private PlayerDash _dash;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb = GetComponent<Rigidbody>();       
        _rb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezeRotationY;
        _rb.interpolation = RigidbodyInterpolation.Interpolate;
        _mainCam = Camera.main;
        
    }

    // Update is called once per frame
    void Update()
    {

        UpdateAmigo();

    }

    private void FixedUpdate()
    {
        UpdateMovement();
    }

    private void UpdateAmigo()
    {
        
        Vector2 mousePos = _input.MousePosition;
        Ray ray = _mainCam.ScreenPointToRay(new Vector3(mousePos.x, mousePos.y, 0f));

        Plane ground = new Plane(Vector3.up, new Vector3(0f, _groundPlaneHeigth,0f));

        if (ground.Raycast(ray, out float distance))
        {
            _aimPoint = ray.GetPoint(distance);
        }
        

        Vector3 lookDir = _aimPoint - _aimPivot.position;
        lookDir.y = 0f;


        if (lookDir.magnitude > 0.01f)
        { 
            Quaternion targetRotation = Quaternion.LookRotation(lookDir);
            _aimPivot.rotation = Quaternion.Slerp(_aimPivot.rotation, targetRotation, _aimShooting * Time.deltaTime);
        }
    }
    private void UpdateMovement()
    {
        if (_dash != null && _dash.IsDashing) return;

        Vector2 rawInputs = _input.Move;
        Vector3 InputDir = new Vector3(rawInputs.x, 0f, rawInputs.y);
        MoveDirection = InputDir;
        if (_mainCam != null)
        {
            Vector3 camForward = _mainCam.transform.forward;
            Vector3 camRigth = _mainCam.transform.right;

            camForward.y = 0f;
            camRigth.y = 0f;


            camForward.Normalize();
            camRigth.Normalize();

            InputDir = camForward * rawInputs.y + camRigth * rawInputs.x;
        }
        InputDir.Normalize();
        float currentSpeed = _moveSpeed;
        if (_input.Sprint) currentSpeed = _runSpeed;
        _animator.SetBool("isrunning", _input.Sprint);




        _rb.linearVelocity = InputDir * _moveSpeed;
        Vector3 velAct = _animator.velocity;
        _animator.SetFloat("Blend", _rb.linearVelocity.magnitude / _moveSpeed); // 


    }

       

    public Vector3 AimPoint => _aimPoint;
        public Vector3 AimDirection => (_aimPoint - transform.position).normalized;
        public Vector3 MoveDirection { get; private set; }
        public float CurrentSpeed => _currentSpeed;
}
