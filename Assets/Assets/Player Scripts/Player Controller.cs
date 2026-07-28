using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class PlayerController : MonoBehaviour
{
    private InputSystem_Actions Controls;

    private Rigidbody rigid;
    private Collider Collider;
    private Vector2 MoveVector;
    private Animator Animator;
    public bool IsGrounded;

    public BaseState Actualstate;


    [SerializeField] float Velocity;
    [SerializeField] float RotationSpeed;
    [SerializeField] float JumpForce;
    [SerializeField] LayerMask GroundMask;
    [SerializeField] Transform Detector;
    [SerializeField] float Distance;
    [SerializeField] CinemachineCamera Camera;

    //States

    public IdleState Idle;
    public JumpState Jump;
    public WalkState Walk;

    public Animator Animator1 { get => Animator; set => Animator = value; }
    public bool IsGrounded1 { get => IsGrounded; set => IsGrounded = value; }
    public Rigidbody Rigid { get => rigid; set => rigid = value; }

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        Controls = new InputSystem_Actions();
    }
    private void OnEnable()
    {
        Rigid = GetComponent<Rigidbody>();
        Collider = GetComponent<Collider>();
        Animator1 = GetComponent<Animator>();

        Controls.Player.Jump.performed += OnJump;
        Controls.Player.Enable();
    }
    void Start()
    {
        Idle = new IdleState(this);
        Jump = new JumpState(this);
        Walk = new WalkState(this);

        ChangeState(Idle);
    }

    void Update()
    {
        IsGrounded1 = Physics.Raycast(Detector.position, Vector3.down, Distance);

        MoveVector = Controls.Player.Move.ReadValue<Vector2>();

        Actualstate.Update();

    }

    private void FixedUpdate()
    {
        Actualstate.Fixed();
    }

    private void OnDisable()
    {
        Controls.Player.Disable();
        Controls.Player.Jump.performed -= OnJump;
    }

    public void MovePlayer(Vector2 Vector)
    {
        Vector3 forward = Camera.transform.forward;
        Vector3 right = Camera.transform.right;
        
        forward.y = 0;
        right.y = 0; 

        forward.Normalize();
        right.Normalize();

        float currentvelocityY = Rigid.linearVelocity.y;

        Vector3 MoveVector = (forward * Vector.y + right * Vector.x);

        Vector3 FinalVector = MoveVector * Velocity;

        FinalVector.y = currentvelocityY;

        Rigid.linearVelocity = FinalVector;

        Quaternion targetrotation = Quaternion.LookRotation(MoveVector);

        transform.rotation = Quaternion.Slerp(transform.rotation,targetrotation, RotationSpeed * Time.deltaTime);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;

        Gizmos.DrawRay(Detector.position, Vector3.down * Distance);
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        if (IsGrounded1)
        {
            Rigid.AddForce(Vector3.up * JumpForce, ForceMode.Impulse);
            ChangeState(Jump);
        }
    }

    public Vector2 GetMoveVector()
    {
        return MoveVector;
    }

    public void ChangeState(BaseState state)
    {
        Actualstate = state;
        Actualstate.Enter();
    }
}
