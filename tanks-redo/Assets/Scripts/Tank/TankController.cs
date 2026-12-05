using UnityEngine;
[RequireComponent(typeof(Animator))]

[RequireComponent(typeof(HealthController))]
[RequireComponent(typeof(AudioSource))]
public class TankController : MonoBehaviour
{
	[SerializeField]
	private GameObject Camera; // Game Camera
	[SerializeField]
	private GameObject Projectile; // Missile prefab
	[SerializeField]
	private GameObject Special; // Special missile prefab
	[SerializeField]
	private Transform ShootingPoint; // Spawn point for missiles
	[SerializeField]
	private MovementController movementControllerPrefab; // input controller (player, AI)
	[SerializeField]
	private float Speed = 5; // Movement speed
	[SerializeField]
	private int Score = 100; // Score added when the tank is defeated
	[SerializeField]
	private float MissileSpeed = 20;
	[SerializeField]
	private float SpecialSpeed = 12;

	private MovementController controller; // Input controller instance
	private int numSpecials = 0; // Number of special missiles
	private GameManager gameManager;
	private Animator animator;
	private HealthController healthController;

	// Start is called before the first frame update
	void Start()
	{
		gameManager = FindAnyObjectByType<GameManager>();

		if (movementControllerPrefab != null)
		{
			controller = Instantiate(movementControllerPrefab).GetComponent<MovementController>();
			if (controller != null)
			{
				controller.SetTank(this);
			}
		}

		animator = GetComponent<Animator>();
		UpdateAnimation();
	}

	private void Awake()
	{
		healthController = GetComponent<HealthController>();
	}

	private void UpdateAnimation()
	{
		animator.SetInteger("NumSpecials", numSpecials);
	}

	public void UpdateInputs(float horizontal, float vertical, bool shoot, bool shootSpecial)
	{
		if (healthController.GetHealth() > 0)
		{
			Vector3 pos = this.transform.position;
			pos.x += horizontal * Speed * Time.deltaTime;
			pos.y += vertical * Speed * Time.deltaTime;

			this.transform.position = pos;
			if (Camera != null)
			{
				Camera.transform.position = new Vector3(pos.x, pos.y, Camera.transform.position.z);
			}

			UpdateRotation(horizontal, vertical);

			if (shoot)
			{
				// Shoot missile
				GetComponent<AudioSource>().Play();
				var rotation = this.transform.rotation;
				GameObject missile = Instantiate(Projectile, ShootingPoint.position, rotation * Quaternion.Euler(180f, 0, 0));
				Rigidbody2D rb = missile.GetComponent<Rigidbody2D>();
				rb.linearVelocity = MissileSpeed * this.transform.up;
			}

			if (shootSpecial)
			{
				if (numSpecials > 0)
				{
					// Shoot special missile if owning any
					GetComponent<AudioSource>().Play();
					GameObject missileSpecial = Instantiate(Special, ShootingPoint.position, this.transform.rotation * Quaternion.Euler(180f, 0, 0));
					Rigidbody2D rb = missileSpecial.GetComponent<Rigidbody2D>();
					rb.linearVelocity = SpecialSpeed * this.transform.up;
					numSpecials--;
					UpdateAnimation();
				}
			}
		}
	}

	public void AddSpecial(int specialsToAdd)
	{
		numSpecials += specialsToAdd;
		UpdateAnimation();
		gameManager.AddSpecials(specialsToAdd);
	}

	private void UpdateRotation(float horizontal, float vertical)
	{
		// make the sprite look to the movement direction
		float hrotation = (horizontal == 0) ? 0 : - Mathf.Sign(horizontal);
		float vrotation = (vertical == 0) ? 0 : Mathf.Sign(vertical);

		// (hrotation,vrotation) is the movement direction
		if (hrotation != 0 || vrotation != 0)
		{
			Vector3 orientation = (new Vector3(hrotation, vrotation, 0)).normalized;
			float angle = (orientation.magnitude > 0) ? Mathf.Atan2(orientation.x, orientation.y) * Mathf.Rad2Deg : 0;

			this.transform.rotation = Quaternion.Euler(0, 0, angle); // Rotate to face the movement direction
		}
	}

	private void OnDestroy()
	{
		if (gameManager != null)
		{
			gameManager.AddScore(Score);

			if (gameObject.tag == "Player")
			{
				gameManager.ShowGameOverMenu();
			}
		}

		if (controller != null)
		{
			Destroy(controller.gameObject);
		}
	}
}
