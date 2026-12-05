using System.Collections;
using UnityEngine;

public class AIControllerSimple : MonoBehaviour
{
	[SerializeField]
	private float DetectionRadius = 15; // Detection radius for the player
	[SerializeField]
	private float Speed = 2; // Movement speed
	[SerializeField]
	private int Score = 100; // Score to add when defeated

	[SerializeField]
	private GameObject Projectile; // Missile prefab
	[SerializeField]
	private Transform ShootingPoint; // Location for spawning missiles
	[SerializeField]
	private float MissileSpeed = 12; // Missile speed

    private bool canShoot = true;  // Is this unit able to shoot missile?
    private bool isPlayerTarget = false; // is the player in range?
    private GameManager gameManager;
    private HealthController healthController;

    // Start is called before the first frame update
    void Start()
    {
        gameManager = FindAnyObjectByType<GameManager>();
    }

	private void Awake()
	{
        healthController = GetComponent<HealthController>();
	}

    // Update is called once per frame
    void Update()
    {
        if (healthController.GetHealth() > 0)
        {
            RaycastHit2D[] collisions = Physics2D.CircleCastAll(this.gameObject.transform.position, DetectionRadius, Vector2.zero);

            foreach (RaycastHit2D collision in collisions)
            {
                if (collision.collider.gameObject.tag == "Player")
                {
                    // Go towards the player if detected
                    Vector2 displacement = collision.collider.gameObject.transform.position - this.gameObject.transform.position;

                    Vector3 position = this.gameObject.transform.position;
                    position.x += displacement.normalized.x * Speed * Time.deltaTime;
                    position.y += displacement.normalized.y * Speed * Time.deltaTime;
                    this.gameObject.transform.position = position;

                    float angle = Mathf.Atan2(displacement.y, displacement.x) * Mathf.Rad2Deg - 90;
                    transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
                }
            }

            // Shoot the player if detected
            if (isPlayerTarget)
            {
                Shoot();
            }
        }
    }

    private void Shoot()
	{
        if (canShoot)
        {
            GetComponent<AudioSource>().Play();
            GameObject missile = Instantiate(Projectile, ShootingPoint.position, this.transform.rotation*Quaternion.Euler(180f,0,0));
            Rigidbody2D rb = missile.GetComponent<Rigidbody2D>();
            rb.linearVelocity = MissileSpeed * this.transform.up;

            StartCoroutine(ShootCooldown());
        }
    }

    private IEnumerator ShootCooldown()
	{
        canShoot = false;
        
        yield return new WaitForSeconds(3);
        
        canShoot = true;
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if(collision.gameObject.tag == "Player")
		{
            isPlayerTarget = true;
		}
	}

	private void OnTriggerExit2D(Collider2D collision)
	{
        if (collision.gameObject.tag == "Player")
        {
            isPlayerTarget = false;
        }
    }

    private void OnDestroy()
    {
        if (gameManager != null)
        {
            gameManager.AddScore(Score);
        }
    }
}
