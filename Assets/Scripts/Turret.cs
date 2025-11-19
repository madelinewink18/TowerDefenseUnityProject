using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public enum TowerType { Damage, Supply, Money, Medical }

public class Turret : MonoBehaviour
{

	private Transform target;
	private Enemy targetEnemy;

	[Header("General")] public float range = 15f;

	[Header("Use Bullets (default)")] public GameObject bulletPrefab;
	public float fireRate = 1f;
	private float fireCountdown = 0f;

	[Header("Use Laser")] public bool useLaser = false;

	public int damageOverTime = 30;
	public float slowAmount = .5f;

	public LineRenderer lineRenderer;
	public ParticleSystem impactEffect;
	public Light impactLight;

	[Header("Unity Setup Fields")] public string enemyTag = "Enemy";

	public Transform partToRotate;
	public float turnSpeed = 10f;

	public Transform firePoint;

	[Header("Tower Info")] public TowerType towerType;

	[Header("Base Stats")] public float baseDamage = 10f;
	public float baseFireRate = 1f;
	public float buffRadius = 15f;

	[Header("Visual Buff Indicator")]
	public ParticleSystem buffParticles;
	
	[HideInInspector] public float currentDamage;
	[HideInInspector] public float currentFireRate;

	private List<Turret> nearbyTowers = new List<Turret>();

	// Use this for initialization
	void Start()
	{
		InvokeRepeating("UpdateTarget", 0f, 0.5f);
		currentDamage = baseDamage;
		currentFireRate = baseFireRate;
		InvokeRepeating(nameof(UpdateNearbyTowers), 0f, 1f);
	}

	void UpdateNearbyTowers()
	{
		nearbyTowers.Clear();
		foreach (Turret t in FindObjectsOfType<Turret>())
		{
			if (t != this && Vector3.Distance(transform.position, t.transform.position) <= buffRadius)
			{
				nearbyTowers.Add(t);
			}
		}
 		Debug.Log($"{towerType} tower found {nearbyTowers.Count} nearby towers");
		ApplyBuffs();
	}

	void ApplyBuffs()
	{
		// Reset to base values
		currentDamage = baseDamage;
		currentFireRate = baseFireRate;

		Color buffColor = Color.white;
		bool hasBuff = false;

		foreach (Turret t in nearbyTowers)
		{
			// 🔹 Basic buffs
			if (t.towerType == TowerType.Supply)
			{
				currentFireRate *= 1.2f;
				buffColor = Color.cyan;
				hasBuff = true;
			}
			if (t.towerType == TowerType.Damage)
			{
				currentDamage *= 1.2f;
				buffColor = Color.red;
				hasBuff = true;
			}
			if (t.towerType == TowerType.Money)
			{
				buffColor = Color.yellow;
				hasBuff = true;
			}
			if (t.towerType == TowerType.Medical)
			{
				buffColor = Color.green;
				hasBuff = true;
			}

			// 🔹 Pair bonuses
			if ((towerType == TowerType.Damage && t.towerType == TowerType.Supply) ||
			    (towerType == TowerType.Supply && t.towerType == TowerType.Damage))
			{
				currentFireRate *= 1.25f; // Efficient Fire Support synergy
			}
		}

		// 🔹 Handle particle effects
		if (buffParticles != null)
		{
			var main = buffParticles.main;
			main.startColor = hasBuff ? buffColor : Color.white;

			if (hasBuff && !buffParticles.isPlaying)
				buffParticles.Play();
			else if (!hasBuff && buffParticles.isPlaying)
				buffParticles.Stop();
		}
	}

	void UpdateTarget()
	{
		GameObject[] enemies = GameObject.FindGameObjectsWithTag(enemyTag);
		float shortestDistance = Mathf.Infinity;
		GameObject nearestEnemy = null;
		foreach (GameObject enemy in enemies)
		{
			float distanceToEnemy = Vector3.Distance(transform.position, enemy.transform.position);
			if (distanceToEnemy < shortestDistance)
			{
				shortestDistance = distanceToEnemy;
				nearestEnemy = enemy;
			}
		}

		if (nearestEnemy != null && shortestDistance <= range)
		{
			target = nearestEnemy.transform;
			targetEnemy = nearestEnemy.GetComponent<Enemy>();
		}
		else
		{
			target = null;
		}

	}

	// Update is called once per frame
	void Update()
	{
		if (target == null)
		{
			if (useLaser)
			{
				if (lineRenderer.enabled)
				{
					lineRenderer.enabled = false;
					impactEffect.Stop();
					impactLight.enabled = false;
				}
			}

			return;
		}

		LockOnTarget();

		if (useLaser)
		{
			Laser();
		}
		else
		{
			if (fireCountdown <= 0f)
			{
				Shoot();
				fireCountdown = 1f / currentFireRate;
			}

			fireCountdown -= Time.deltaTime;
		}

	}

	void LockOnTarget()
	{
		Vector3 dir = target.position - transform.position;
		Quaternion lookRotation = Quaternion.LookRotation(dir);
		Vector3 rotation = Quaternion.Lerp(partToRotate.rotation, lookRotation, Time.deltaTime * turnSpeed).eulerAngles;
		partToRotate.rotation = Quaternion.Euler(0f, rotation.y, 0f);
	}

	void Laser()
	{
		targetEnemy.TakeDamage((int)damageOverTime * Time.deltaTime);
		targetEnemy.Slow(slowAmount);

		if (!lineRenderer.enabled)
		{
			lineRenderer.enabled = true;
			impactEffect.Play();
			impactLight.enabled = true;
		}

		lineRenderer.SetPosition(0, firePoint.position);
		lineRenderer.SetPosition(1, target.position);

		Vector3 dir = firePoint.position - target.position;

		impactEffect.transform.position = target.position + dir.normalized;

		impactEffect.transform.rotation = Quaternion.LookRotation(dir);
	}

	void Shoot()
	{
		GameObject bulletGO = (GameObject)Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
		Bullet bullet = bulletGO.GetComponent<Bullet>();

		if (bullet != null)
		{
			bullet.Seek(target);

			// Pass the current (buffed) damage value to the bullet
			bullet.damage = currentDamage;
		}

		// Reset fire countdown using current fire rate
		fireCountdown = 1f / currentFireRate;
	}

	void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(transform.position, range);
		
		Gizmos.color = Color.cyan;
		Gizmos.DrawWireSphere(transform.position, buffRadius);
	}

	void OnGUI()
	{
		Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position);
		GUI.Label(new Rect(screenPos.x, Screen.height - screenPos.y, 200, 20),
			$"{towerType}: Dmg {currentDamage:F1} | FR {currentFireRate:F2}");
	}
}

	