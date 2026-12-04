using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MissileSpecial : MonoBehaviour
{
    public float Damage = 50; // Damage caused
    public float Range = 4; // Radius of the explosion
    public float LifeSpan = 1; // Time that the missile will be active until explosion
    public ParticleSystem Explosion; // Particle system to show when exploding

    // Start is called before the first frame update
    void Start()
    {
        this.transform.Rotate(0, 0, 180);
        StartCoroutine(DoLifetime());
    }

    private IEnumerator DoLifetime()
    {
        yield return new WaitForSeconds(LifeSpan);

        Destroy(this.gameObject);
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        GetComponent<BoxCollider2D>().enabled = false;
        Collider2D[] colliders = Physics2D.OverlapCircleAll(this.transform.position, Range);

        // Every object with a healthController will be damaged with the same amount
        foreach (Collider2D collider in colliders)
        {
            HealthController healthController = collider.gameObject.GetComponent<HealthController>();

            if (healthController != null)
            {
                healthController.ApplyDamage(Damage);
            }
        }

        StartCoroutine(Explode());
    }

    private IEnumerator Explode()
    {
        GetComponent<SpriteRenderer>().enabled = false;
        Explosion.Play();
        GetComponent<AudioSource>().Play();

        yield return new WaitForSeconds(1);

        Destroy(this.gameObject);
    }
}
