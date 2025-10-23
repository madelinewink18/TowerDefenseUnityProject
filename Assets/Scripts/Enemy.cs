using UnityEngine;
using UnityEngine.UI;

public class Enemy : MonoBehaviour {

	[Header("Status Effects")]
	public bool isSlowed = false;
	private float slowTimer = 0f;
	private float originalSpeed;
	public float startSpeed = 10f;

	[HideInInspector]
	public float speed;

	public float startHealth = 100;
	private float health;

	public int worth = 50;

	public GameObject deathEffect;

	[Header("Unity Stuff")]
	public Image healthBar;

	private bool isDead = false;

	void Start ()
	{
		speed = startSpeed;
		health = startHealth;
		originalSpeed = speed;
	}

	void Update()
	{
		if (isSlowed)
		{
			slowTimer -= Time.deltaTime; 
			if (slowTimer <= 0f)
			{
				isSlowed = false;
				speed = originalSpeed;
			}
		}
	}

	public void TakeDamage (float amount)
	{
		health -= amount;

		healthBar.fillAmount = health / startHealth;

		if (health <= 0 && !isDead)
		{
			Die();
		}
	}

	public void Slow (float pct)
	{
		speed = startSpeed * (1f - pct);
	}
	
	public void ApplySlow(float slowPercent, float duration)
	{
		if (!isSlowed)
			originalSpeed = speed;

		speed = originalSpeed * (1f - slowPercent);
		isSlowed = true;
		slowTimer = duration;
	}

	void Die ()
	{
		isDead = true;

		PlayerStats.Money += worth;

		GameObject effect = (GameObject)Instantiate(deathEffect, transform.position, Quaternion.identity);
		Destroy(effect, 5f);

		WaveSpawner.EnemiesAlive--;

		Destroy(gameObject);
	}

}
