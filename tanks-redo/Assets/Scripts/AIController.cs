using UnityEngine;

public class AIController : MovementController
{
	[SerializeField]
	private float DetectionRadius = 7;
	[SerializeField]
	private float Dumping = 1;

	private TankController tank;

	// Start is called before the first frame update
	void Start()
	{
		tank = null;
	}

	public override void SetTank(TankController tank)
	{
		this.tank = tank;
	}

	public override void UpdateMovement()
	{
		RaycastHit2D[] collisions = Physics2D.CircleCastAll(tank.gameObject.transform.position, DetectionRadius, Vector2.zero);

		float horizontal = 0;
		float vertical = 0;
		bool shoot = false;
		bool shootSpecial = false;
		foreach (RaycastHit2D collision in collisions)
		{
			if (collision.collider.CompareTag("Player"))
			{
				//Debug.Log("Detectado");

				Vector2 axis = -tank.transform.right;
				Vector2 displacement = collision.collider.gameObject.transform.position - tank.transform.position;
				float cos = Vector2.Dot(displacement.normalized, axis);
				horizontal = cos * Dumping;
				vertical = Mathf.Sqrt(1 - cos * cos) * Dumping;
				//vertical = -Mathf.Sin(Mathf.Acos(cos)) * Dumping;
				Debug.Log(collision.collider.gameObject.transform.position + " -- " + tank.transform.position + " -- " + displacement + " => " + horizontal + "," + vertical + " [" + cos + "]" + axis);
			}
		}

		tank.UpdateInputs(horizontal, vertical, shoot, shootSpecial);
	}

	// Update is called once per frame
	void Update()
	{
		UpdateMovement();
	}
}
