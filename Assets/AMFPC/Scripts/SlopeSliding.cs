using UnityEngine;

public class SlopeSliding : MonoBehaviour
{
	[HideInInspector]
	public bool mechanicEnabled = true;

	private PlayerController _playerController;

	private Vector3 _SlopeMoveVector;

	private int _mechanicVectorIndex;

	private void Awake()
	{
		_playerController = GetComponent<PlayerController>();
	}

	private void Start()
	{
		mechanicEnabled = true;
		_mechanicVectorIndex = _playerController.velocityVectorsCount;
		_playerController.velocityVectorsCount++;
	}

	private void Update()
	{
		SetSlopeMoveVector();
	}

	private void SetSlopeMoveVector()
	{
		if (!mechanicEnabled)
		{
			SetVelocityVector(Vector3.zero);
			return;
		}
		if (_playerController.collisions.slopeAngle > _playerController.characterController.slopeLimit)
		{
			Vector3 slopeNormal = _playerController.collisions.slopeNormal;
			Vector3 vector = Vector3.Cross(Vector3.Cross(Vector3.up, slopeNormal), slopeNormal);
			_SlopeMoveVector = Vector3.Lerp(_SlopeMoveVector, vector * 20f, 2f * Time.deltaTime);
			_playerController.playerState.slopeSliding = true;
		}
		else
		{
			_SlopeMoveVector = Vector3.zero;
			_playerController.playerState.slopeSliding = false;
		}
		SetVelocityVector(_SlopeMoveVector);
	}

	public void EnableMovementMechanic(bool value)
	{
		mechanicEnabled = value;
	}

	public void SetVelocityVector(Vector3 vector)
	{
		_playerController.velocities[_mechanicVectorIndex] = vector;
	}
}
