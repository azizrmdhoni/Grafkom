using UnityEngine;
using TMPro;

public class BombController : MonoBehaviour
{
    public ParticleSystem explosionEffect;
    public GameObject winTextObject; 
    public float explosionRadius = 5f;
    public float explosionForce = 600f;
    private bool hasExploded = false;

    private void OnTriggerEnter(Collider other)
    {
        // Bom meledak jika disentuh oleh Player atau Enemy
        if (!hasExploded && (other.gameObject.CompareTag("Player") || other.gameObject.CompareTag("Enemy")))
        {
            Explode();
        }
    }

    void Explode()
    {
        hasExploded = true;

        // 1. Jalankan efek partikel ledakan
        if (explosionEffect != null)
        {
            explosionEffect.transform.parent = null;
            explosionEffect.Play();
            Destroy(explosionEffect.gameObject, 2f);
        }

        // 2. Deteksi semua objek di dalam radius ledakan
        Collider[] colliders = Physics.OverlapSphere(transform.position, explosionRadius);
        foreach (Collider nearbyObject in colliders)
        {
            // Jika Player terkena ledakan bom -> hancurkan bola Player & tampilkan "You Lose!"
            if (nearbyObject.CompareTag("Player"))
            {
                Destroy(nearbyObject.gameObject);

                if (winTextObject != null)
                {
                    winTextObject.SetActive(true);
                    winTextObject.GetComponent<TextMeshProUGUI>().text = "You Lose!";
                }
            }

            // Jika Enemy terkena ledakan bom -> hancurkan musuh
            if (nearbyObject.CompareTag("Enemy"))
            {
                Destroy(nearbyObject.transform.root.gameObject);
            }

            // Berikan gaya dorong ledakan ke DynamicBox
            Rigidbody rb = nearbyObject.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.AddExplosionForce(explosionForce, transform.position, explosionRadius, 1.5f);
            }
        }

        // 3. Hancurkan objek bom itu sendiri
        Destroy(gameObject);
    }
}