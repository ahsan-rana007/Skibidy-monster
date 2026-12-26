using UnityEngine;

public class DamageManager : MonoBehaviour
{
	private PlayerController _playerController;

	private HealthManager healthManager;

	[Range(0f, 100f)]
	public int fallDamage;

	[Range(0f, 100f)]
	public int fallDamageHeightThreshold;

	private void Awake()
	{
		healthManager = GetComponent<HealthManager>();
		_playerController = GetComponent<PlayerController>();
	}

	private void Start()
	{
		_playerController.collisions.onFall.AddListener(FallDamagePlayer);
	}

	public void FallDamagePlayer(float _fallHeight)
	{
		if (_fallHeight >= (float)fallDamageHeightThreshold)
		{
			healthManager.Damage(fallDamage, true);
		}
	}
}
