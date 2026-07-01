using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private InputSystem_Actions Controls;
    
    private Rigidbody rigid;
    private Collider Collider;
    private Vector2 MoveVector;


    [SerializeField] float Velocity;
    [SerializeField] float JumpForce;
    [SerializeField] LayerMask GroundMask;
    [SerializeField] Transform Detector;
    [SerializeField] float Distance;
    [SerializeField] bool IsGrounded; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        Controls = new InputSystem_Actions();
    }
    private void OnEnable()
    {
        rigid = GetComponent<Rigidbody>();
        Collider = GetComponent<Collider>();
        Controls.Player.Enable();
    }
    void Start()
    {

    }

    void Update()
    {
        IsGrounded = Physics.Raycast(Detector.position,Vector3.down,Distance);

        MoveVector = Controls.Player.Move.ReadValue<Vector2>();

        MovePlayer(MoveVector);
    }

    private void OnDisable()
    {
        Controls.Player.Disable();
    }

    public void MovePlayer(Vector2 Vector)
    {
        Vector3 Horizontal = new Vector3(Vector.x*Velocity*Time.deltaTime,0,Vector.y*Velocity*Time.deltaTime);

        rigid.MovePosition(rigid.position+Horizontal);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;

        Gizmos.DrawRay(Detector.position,Vector3.down*Distance);
    }
}
