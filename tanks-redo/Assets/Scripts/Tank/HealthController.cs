using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HealthController : MonoBehaviour
{
    public float MaxHealth = 100; // Maximum health the unit can have
    public Slider HealthSlider; // Health bar UI object
    public Color Low; // Color that represents 0 health
    public Color High; // Color that represents MaxHealth health
    public Vector3 Offset; // Offset of the health bar from the center of the owner
    public AudioSource ExplosionAudio; // Audio to play when the unit dies

    private float health; // Current health
    private Animator animator; // Unit's animation controller

    // Start is called before the first frame update
    void Start()
    {
        health = MaxHealth;
        HealthSlider.maxValue = MaxHealth;
        UpdateHealthBarValue();
        animator = GetComponent<Animator>();
    }

    private void UpdateHealthBarValue()
    {
        HealthSlider.gameObject.SetActive(health > 0);
        HealthSlider.value = health;
        HealthSlider.fillRect.GetComponentInChildren<Image>().color = Color.Lerp(Low, High, HealthSlider.normalizedValue);
    }

    public float GetHealth()
	{
        return health;
	}

    public void ApplyDamage(float damage)
    {
        health = Mathf.Clamp(health - damage, 0, MaxHealth);

        UpdateHealthBarValue();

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

    // Update is called once per frame
    void Update()
    {
        if (HealthSlider != null)
        {
            HealthSlider.transform.position = Camera.main.WorldToScreenPoint(gameObject.transform.position + Offset);
        }
    }
}
