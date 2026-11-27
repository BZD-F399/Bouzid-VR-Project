using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class ProjectileBullet : MonoBehaviour
{
    public float lifetime = 4f;
    public GameObject impactEffectPrefab;

    private Rigidbody rb;
    private bool hasCollided;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Launch(Vector3 direction, float speed)
    {
        rb.linearVelocity = direction.normalized * speed;
        Destroy(gameObject, lifetime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (hasCollided)
            return;

        Debug.Log(collision.gameObject.name + " Bullt hit this object");

        hasCollided = true;

        ContactPoint contact = collision.GetContact(0);
        ShootingTarget target = collision.collider.GetComponentInParent<ShootingTarget>();

        if (target != null)
            target.RegisterHit(contact.point);

        if (impactEffectPrefab != null)
        {
            GameObject effect = Instantiate(
                impactEffectPrefab,
                contact.point,
                Quaternion.LookRotation(contact.normal));

            Destroy(effect, 2f);
        }

        Destroy(gameObject);
    }
}
