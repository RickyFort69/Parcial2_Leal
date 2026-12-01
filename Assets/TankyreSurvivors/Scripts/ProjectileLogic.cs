using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Projectile : MonoBehaviour
{
    float damage;
    int pierceLeft;

    public void Init(float dmg, float speed, float lifetime, int pierce = 0)
    {
        damage = dmg;
        pierceLeft = pierce;
        var rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.linearVelocity = transform.forward * speed;
        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter(Collider other)
    {
        // ignorar al jugador y a cualquier parte del tanque
        if (other.GetComponentInParent<PlayerStats>() != null) return;

        var h = other.GetComponentInParent<Health>();
        if (h != null)
        {
            h.TakeDamage(damage);
            if (pierceLeft > 0) pierceLeft--;
            else Destroy(gameObject);
        }
        else if (other.gameObject.layer == LayerMask.NameToLayer("Wall"))
        {
            Destroy(gameObject);
        }
    }
}