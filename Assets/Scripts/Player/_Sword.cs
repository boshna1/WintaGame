using UnityEngine;

public class _Sword : MonoBehaviour
{

    [SerializeField] float _dmg;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.CompareTag("EnemyLimb"))
        {
            other.transform.GetComponent<_Limb>().TakeDamage(_dmg);
        }
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.transform.CompareTag("EnemyLimb"))
        {
            other.transform.GetComponent<_Limb>().TakeDamage(_dmg);
        }
    }
}
