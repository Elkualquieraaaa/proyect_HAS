using JetBrains.Annotations;
using System.Collections;
using Unity.Cinemachine;
using Unity.VisualScripting;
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
    private float TransitionTime;
    private float ActualVelocity;
    private bool IsSprinting;

    public bool IsGrounded;

    public BaseState Actualstate;


    [SerializeField] float NormalVelocity;
    [SerializeField] float SprintVelocity;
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
    public LandingState LandingState;
    public RunState Run;
    public FallState Fall;
    public DeadState Dead;
    public AttackState Attack;

    public Animator Animator1 { get => Animator; set => Animator = value; }
    public bool IsGrounded1 { get => IsGrounded; set => IsGrounded = value; }
    public Rigidbody Rigid { get => rigid; set => rigid = value; }
    public float TransitionTime1 { get => TransitionTime; set => TransitionTime = value; }
    public bool IsSprinting1 { get => IsSprinting; set => IsSprinting = value; }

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
        Controls.Player.Sprint.performed += ToggleSprint;
        Controls.Player.Attack.performed += OnAttack;
        Controls.Player.Enable();
    }
    void Start()
    {
        Idle = new IdleState(this);
        Jump = new JumpState(this);
        Walk = new WalkState(this);
        LandingState = new LandingState(this);
        Run = new RunState(this);
        Fall = new FallState(this);
        Dead = new DeadState(this);
        Attack = new AttackState(this);

        ChangeState(Idle, 0.05f);

        ChangeVelocity(NormalVelocity);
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
        Controls.Player.Jump.performed -= OnJump;
        Controls.Player.Attack.performed -= OnAttack;
        Controls.Player.Sprint.performed -= ToggleSprint;
        Controls.Player.Disable();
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

        Vector3 FinalVector = MoveVector * ActualVelocity;

        FinalVector.y = currentvelocityY;

        Rigid.linearVelocity = FinalVector;

        if (MoveVector.sqrMagnitude > 0.001f)
        {
            Quaternion targetrotation = Quaternion.LookRotation(MoveVector);

            transform.rotation = Quaternion.Slerp(transform.rotation, targetrotation, RotationSpeed * Time.deltaTime);
        }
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
            ChangeState(Jump, 0.05f);
        }
    }

    private void OnAttack(InputAction.CallbackContext context)
    {
        if (IsGrounded1 && Actualstate != Attack)
        {
            ChangeState(Attack, 0.05f);
        }
    }

    private void ToggleSprint(InputAction.CallbackContext context)
    {
        IsSprinting1 = !IsSprinting1;

        if (IsSprinting1)
        {
            ChangeVelocity(SprintVelocity);
        }
        else
        {
            ChangeVelocity(NormalVelocity);
        }
    }

    public Vector2 GetMoveVector()
    {
        return MoveVector;
    }

    public void ChangeVelocity(float velocity)
    {
        ActualVelocity = velocity;
    }

    public void ChangeState(BaseState state, float TransitionTime)
    {
        Actualstate = state;
        this.TransitionTime1 = TransitionTime;
        Actualstate.Enter();
        Debug.Log("El estado actual es "+ Actualstate);
    }

    public IEnumerator ResetLandingLayer()
    {
        yield return new WaitUntil(() => Animator1.GetCurrentAnimatorStateInfo(1).IsName("Landing") && Animator1.GetCurrentAnimatorStateInfo(1).normalizedTime >= 1f);

        Animator1.CrossFade("Empty",0,1);
        Animator1.SetLayerWeight(1,0);
    }
}
