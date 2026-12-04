using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Missile : MonoBehaviour
{
    public float Damage = 10; // Damage caused

    // Start is called before the first frame update
    void Start()
    {
        this.transform.Rotate(0, 0, 180);
        StartCoroutine(DoLifetime());
    }

    private IEnumerator DoLifetime()
    {
        yield return new WaitForSeconds(1);

        Destroy(this.gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        GetComponent<BoxCollider2D>().enabled = false;
        HealthController healthController = collision.gameObject.GetComponent<HealthController>();
        if (healthController != null)
        {
            healthController.ApplyDamage(Damage);
        }

        StartCoroutine(Explode());
    }

    private IEnumerator Explode()
	{
        GetComponent<SpriteRenderer>().enabled = false;
        GetComponent<AudioSource>().Play();

        yield return new WaitForSeconds(1);
        Destroy(this.gameObject);
    }
}
