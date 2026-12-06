using System.Collections;
using UnityEngine;
[RequireComponent(typeof(Animator))]

[RequireComponent(typeof(BoxCollider2D))]
public class HealthController : MonoBehaviour
{
	[SerializeField]
	private float MaxHealth = 100;
	[SerializeField]
	private Vector3 Offset;
	[SerializeField]
	private AudioSource ExplosionAudio;
	[SerializeField]
	private Color LowColor = new(1,1,1,0);
	[SerializeField]
	private Color HighColor = new(1, 0, 0, 0);
	[SerializeField]
	private SpriteRenderer DamagedBody;

	private float health;
	private Animator animator;

	// Start is called before the first frame update
	void Start()
	{
		health = MaxHealth;
		UpdateHealthValue();
		animator = GetComponent<Animator>();
	}

	private void UpdateHealthValue()
	{
		var color = Color.Lerp(LowColor, HighColor, 1f - health / MaxHealth);
		DamagedBody.color = color;
	}

	public float GetHealth()
	{
		return health;
	}

	public void ApplyDamage(float damage)
	{
		health = Mathf.Clamp(health - damage, 0, MaxHealth);

		UpdateHealthValue();

		if (health <= 0)
		{
			animator.SetBool("Exploding", true);
			StartCoroutine(ExplosionCooldown()); // Play explosion animation and destroy itself
		}
	}

	IEnumerator ExplosionCooldown()
	{
		var collider = GetComponent<BoxCollider2D>();
		collider.isTrigger = true;

		ExplosionAudio.Play();

		yield return new WaitForSeconds(0.8f);
		collider.isTrigger = false;
		Destroy(this.gameObject);
	}
}
