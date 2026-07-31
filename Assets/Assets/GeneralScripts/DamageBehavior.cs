using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public class DamageBehavior : MonoBehaviour
{
    [SerializeField] float Damage;

    private Collider Collider;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Collider = GetComponent<Collider>();

        Collider.isTrigger = true;
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void GiveDamage(LifeController life)
    {
        life.ReceiveDamage(Damage);

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<LifeController>(out LifeController life))
        {
            GiveDamage(life);
        }
    }
}
