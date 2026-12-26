using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class EnemyController : MonoBehaviour, IDamageable
{
	public Animator animator;

	public Transform[] wanderPoints;

	public float respawnTime;

	private float _currentRespawnTimer;

	private NavMeshAgent _agent;

	private Vector3 _distination;

	private bool generatedPoint;

	private bool _distinationSet;

	private float _targetDistance;

	[HideInInspector]
	public bool dead;

	private EnemyStats enemyStats;

	private HealthManager healthManager;

	private Rigidbody[] rigidBodies;

	private Collider[] colliders;
	Transform playerController;
	bool IsDamge,OneTimePlayerGet,IsAttack;

	public float AttackTime;

	private void Awake()
	{
		rigidBodies = animator.gameObject.GetComponentsInChildren<Rigidbody>();
		colliders = animator.gameObject.GetComponentsInChildren<Collider>();
		SetRagdoll(false);
		
		
	}

	private void Start()
	{
		float Size = Random.Range(0.10f,0.29f);
		transform.localScale = Vector3.one * Size;

		enemyStats = GetComponent<EnemyStats>();
		healthManager = GetComponent<HealthManager>();
		_agent = GetComponent<NavMeshAgent>();
		_currentRespawnTimer = respawnTime;
		playerController = GameObject.FindGameObjectWithTag("Player").transform;
		healthManager.maxHealth = (int)(Size * 1000);
		healthManager.Health = (int)(Size * 1000);
	}

	private void Update()
	{
		if (!dead && !IsDamge)
		{
			Chase();
		}
		else if(!dead && IsDamge)
		{
			_agent.SetDestination(playerController.position);

			_targetDistance = Vector3.Distance(playerController.position, base.transform.position);

			

			if(_targetDistance < 5f)
			{
				Debug.Log("GetAngry");
				_agent.isStopped = true;
				if(!OneTimePlayerGet)
				{
					IsAttack = true;
					Debug.Log("AttackNow");
					StartCoroutine(IsAttacking());
					OneTimePlayerGet = true;
				}
			}
			else if (IsAttack)
			{
				_agent.isStopped = false;
			}
			

		}

		RespawnTimer();
	}

	

	IEnumerator IsAttacking()
    {
        while (_agent.isStopped && IsAttack	)
        {
           	yield return new WaitForSeconds(AttackTime);
        	animator.Play("Attack"); 
			Debug.Log("Attack");
        }

		OneTimePlayerGet = false;
		IsAttack = false;
		Debug.Log("WalkAgain");
        
    }


	public void Chase()
	{
		
		if (generatedPoint)
		{
			_targetDistance = Vector3.Distance(_distination, base.transform.position);
			if (!_distinationSet)
			{
				_agent.destination = _distination;
				_distinationSet = true;
			}
			if (_targetDistance < 2f)
			{
				generatedPoint = false;
			}
		}
		else
		{
			GenerateDestinationPoint();
		}
	}

	public void GenerateDestinationPoint()
	{
		if (!generatedPoint)
		{
			int num = Random.Range(0, wanderPoints.Length - 1);
			_distination = wanderPoints[num].position;
			generatedPoint = true;
			_distinationSet = false;
		}
	}

	public void KillEnemy()
	{
		IsAttack = false;
		_agent.destination = base.transform.position;
		dead = true;
		GetComponent<CapsuleCollider>().enabled = false;
		SetRagdoll(true);
		animator.Play("Disaper");
	}

	public void RespawnEnemy()
	{
		IsDamge  = false;
		animator.enabled = true;
		SetRagdoll(false);
		dead = false;
		healthManager.RestoreHealth();
		generatedPoint = false;
		base.transform.position = wanderPoints[Random.Range(0, wanderPoints.Length)].position;
		GetComponent<CapsuleCollider>().enabled = true;
		healthManager.RestoreHealth();
		enemyStats.UpdateEnemyHealthUI();
	}

	private void RespawnTimer()
	{
		if (dead)
		{
			_currentRespawnTimer -= Time.deltaTime;
			if (_currentRespawnTimer <= 0f)
			{
				RespawnEnemy();
				_currentRespawnTimer = respawnTime;
			}
		}
	}

	public void Damage(int value)
	{
		healthManager.Damage(value, false);
		IsDamge = true;
	}

	private void SetRagdoll(bool value)
	{
		Rigidbody[] array = rigidBodies;
		foreach (Rigidbody rigidbody in array)
		{
			if (value)
			{
				rigidbody.isKinematic = false;
			}
			else
			{
				rigidbody.isKinematic = true;
			}
		}
		Collider[] array2 = colliders;
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].enabled = value;
		}
	}
}
