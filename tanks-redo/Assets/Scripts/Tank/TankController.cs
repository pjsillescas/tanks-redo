using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TankController : MonoBehaviour
{
    public GameObject Camera; // Game Camera
    public GameObject Projectile; // Missile prefab
    public GameObject Special; // Special missile prefab
    public Transform ShootingPoint; // Spawn point for missiles
    public MovementController movementControllerPrefab; // input controller (player, AI)
    public float Speed = 5; // Movement speed
    public int Score = 100; // Score added when the tank is defeated
    public float MissileSpeed = 20;
    public float SpecialSpeed = 12;

    private MovementController controller; // Input controller instance
    private float horizontal = 0; // Horizontal movement impulse, positive to the right, negative for the left
    private float vertical = 0; // Vertical movement impulse, positive to go up, negative to go down
    private bool shoot = false; // Shoot regular missile?
    private bool shootSpecial = false; // Shoot special missile?
    private int numSpecials = 0; // Number of special missiles
    private GameManager gameManager;
    private Animator animator;
    private HealthController healthController;

    // Start is called before the first frame update
    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();

        if (movementControllerPrefab != null)
        {
            controller = Instantiate<MovementController>(movementControllerPrefab);

            gameManager.RegisterController(controller);
        }

        animator = GetComponent<Animator>();
        updateAnimation();
    }

	private void Awake()
	{
        healthController = GetComponent<HealthController>();
	}

	private void updateAnimation()
    {
        animator.SetInteger("NumSpecials", numSpecials);
    }
    
    public void UpdateInputs(float horizontal, float vertical, bool shoot, bool shootSpecial)
    {
        this.horizontal = horizontal;
        this.vertical = vertical;
        this.shoot = shoot;
        this.shootSpecial = shootSpecial;
    }

    public void AddSpecial(int specialsToAdd)
    {
        numSpecials += specialsToAdd;
        updateAnimation();
        gameManager.AddSpecials(specialsToAdd);
    }

    // Update is called once per frame
    void Update()
    {
        if (healthController.GetHealth() > 0)
        {
            if (controller != null)
            {
                controller.UpdateMovement(this);
            }

            Vector3 pos = this.transform.position;
            pos.x += horizontal * Speed * Time.deltaTime;
            pos.y += vertical * Speed * Time.deltaTime;

            this.transform.position = pos;
            if (Camera != null)
            {
                Camera.transform.position = new Vector3(pos.x, pos.y, Camera.transform.position.z);
            }

            updateRotation();

            if (shoot)
            {
                // Shoot missile
                GetComponent<AudioSource>().Play();
                GameObject missile = Instantiate(Projectile, ShootingPoint.position, this.transform.rotation);
                Rigidbody2D rb = missile.GetComponent<Rigidbody2D>();
                rb.linearVelocity = MissileSpeed * -this.transform.up;
            }

            if (shootSpecial)
            {
                if (numSpecials > 0)
                {
                    // Shoot special missile if owning any
                    GetComponent<AudioSource>().Play();
                    GameObject missileSpecial = Instantiate(Special, ShootingPoint.position, this.transform.rotation);
                    Rigidbody2D rb = missileSpecial.GetComponent<Rigidbody2D>();
                    rb.linearVelocity = SpecialSpeed * -this.transform.up;
                    numSpecials--;
                    updateAnimation();
                }
            }
        }
    }

    private void updateRotation()
    {
        // make the sprite look to the movement direction
        float hrotation = (horizontal == 0) ? 0 : Mathf.Sign(horizontal);
        float vrotation = (vertical == 0) ? 0 : -Mathf.Sign(vertical);

        // (hrotation,vrotation) is the movement direction
        if (hrotation != 0 || vrotation != 0)
        {
            Vector3 orientation = (new Vector3(hrotation,vrotation,0)).normalized;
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
