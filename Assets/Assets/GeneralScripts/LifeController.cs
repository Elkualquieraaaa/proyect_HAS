using UnityEngine;

public class LifeController : MonoBehaviour
{
    [SerializeField] float MaxLife;

    private float ActualLife;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        ActualLife = MaxLife;
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (ActualLife < 0)
        {

        }
    }

    public void ReceiveDamage(float Damage)
    {
        ActualLife -= Damage;
    }

    public void ReceiveCure(float Cure)
    {
        ActualLife += Cure;
    }

    public void Died()
    {
        if (gameObject.transform.TryGetComponent<PlayerController>(out PlayerController controller))
        {
            controller.ChangeState(controller.Dead,0.75f);
        }
    }
}
