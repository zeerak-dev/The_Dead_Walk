using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float damage = 25f; // Bullet damage amount

    private void OnCollisionEnter(Collision objectWeHit)
    {
        // Check if hit a zombie
        if (objectWeHit.gameObject.CompareTag("Zombie"))
        {
            print("Hit zombie: " + objectWeHit.gameObject.name);

            // Get Zombie script and deal damage
            ZombieHealth enemy = objectWeHit.gameObject.GetComponent<ZombieHealth>(); 
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }

            createBulletImpactEffect(objectWeHit);
            Destroy(gameObject);
            return;
        }

        if (objectWeHit.gameObject.CompareTag("Target"))
        {
            print("hit " + objectWeHit.gameObject.name + "!");
            createBulletImpactEffect(objectWeHit);
            Destroy(gameObject);
            return;
        }

        if (objectWeHit.gameObject.CompareTag("Wall"))
        {
            print("hit a wall");
            createBulletImpactEffect(objectWeHit);
            Destroy(gameObject);
            return;
        }
    }

    void createBulletImpactEffect(Collision objectWeHit)
    {
        if (GlobalReferences.Instance == null || GlobalReferences.Instance.bulletImpactEffectPrefab == null)
            return;

        ContactPoint contact = objectWeHit.contacts[0];
        GameObject hole = Instantiate(GlobalReferences.Instance.bulletImpactEffectPrefab, contact.point, Quaternion.LookRotation(contact.normal));

        hole.transform.SetParent(objectWeHit.gameObject.transform);
    }
}
