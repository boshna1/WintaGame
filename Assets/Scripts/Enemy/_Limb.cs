using TMPro;
using UnityEngine;
using System.Collections.Generic;

public class _Limb : MonoBehaviour
{

    [SerializeField] float _hp;
    [SerializeField] bool _detachable;
    [SerializeField] bool _lethal;
    _Limb _parent;
    List<_Limb> _children = new List<_Limb>();
    Rigidbody rb;

    [SerializeField] float _armorMitigation;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (transform.parent != null)
        {
            _parent = transform.GetComponentInParent<_Limb>();
            Physics.IgnoreCollision(GetComponent<CapsuleCollider>(), _parent.GetComponent<CapsuleCollider>(),true);
        }
            

        
        if (transform.childCount > 0)
        {
            foreach (Transform child in transform)
            {
                _children.Add(child.GetComponent<_Limb>());
                Physics.IgnoreCollision(GetComponent<CapsuleCollider>(),child.GetComponent<CapsuleCollider>(), true);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Dismember()
    {
        GetComponent<CapsuleCollider>().enabled = false;
        GetComponent<Rigidbody>().useGravity = true;
        if (_children.Count > 0)
        {
            foreach (_Limb limb in _children)
            {
                limb.Dismember();
            }
        }
        
    }

    public void TakeDamage(float dmg)
    {
        _hp -= (Mathf.Clamp((dmg - _armorMitigation),0,500));
        if (_hp < 0)
            Dismember();
    }

}
