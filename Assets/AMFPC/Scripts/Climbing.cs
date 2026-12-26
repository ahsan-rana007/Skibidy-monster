using UnityEngine;

public class Climbing : MonoBehaviour
{
	[HideInInspector]
	public bool mechanicEnabled = true;

	[HideInInspector]
	public bool canClimb;

	private PlayerController _playerController;

	[Range(0f, 35f)]
	public float climbingSpeed;

	public LayerMask climbingLayerMask;

	private PlayerState _playerState;

	private Collisions _collisions;

	private bool _climbing;

	private bool _resetMechanics;

	private bool _managedMechanics;

	private Vector3 _climbingMovement;

	private Vector3 _input;

	private Vector3 _lastMoveDir;

	private int _mechanicIndex;

	private void Awake()
	{
		_playerController = GetComponent<PlayerController>();
		_playerState = _playerController.playerState;
		_collisions = _playerController.collisions;
	}

	private void Start()
	{
		mechanicEnabled = true;
		canClimb = true;
		_collisions.OnLand += ResetClimbingVelocity;
		_mechanicIndex = _playerController.velocityVectorsCount;
		_playerController.velocityVectorsCount++;
	}

	private void Update()
	{
		if (!mechanicEnabled)
		{
			SetVelocityVector(Vector3.zero);
			_climbing = false;
			return;
		}
		SetClimbingMovementVector();
		SetClimbingVelocity();
		ManageMovementMechanics();
		CheckForClimbing();
	}

	private void CheckForClimbing()
	{
		RaycastHit frontHit = _collisions.frontHit;
		bool frontCollision = _collisions.frontCollision;
		bool flag = false;
		if (frontCollision)
		{
			flag = (climbingLayerMask.value & (1 << frontHit.transform.gameObject.layer)) > 0;
		}
		if (frontCollision && flag && canClimb)
		{
			_input = _playerController.inputManager.moveInput;
			Vector3 vector = base.transform.right * _input.x + base.transform.forward * _input.y;
			_lastMoveDir = ((vector != Vector3.zero) ? vector : _lastMoveDir);
			float num = Vector3.Angle(_lastMoveDir, frontHit.normal);
			_climbing = !_playerState.crouching && num > 90f;
		}
		else
		{
			_climbing = false;
		}
	}

	private void SetClimbingMovementVector()
	{
		if (_climbing)
		{
			_input = _playerController.inputManager.moveInput;
			Vector3 vector = Vector3.Cross(_collisions.frontHit.normal, -base.transform.right);
			Vector3 vector2 = base.transform.right * _input.x + vector * _input.y;
			_climbingMovement = Vector3.ClampMagnitude(vector2, 1f) * climbingSpeed;
			_playerController.jumping.jumpDirection = -base.transform.forward + Vector3.up;
		}
	}

	private void SetClimbingVelocity()
	{
		Vector3 velocityVector = (_climbing ? _climbingMovement : Vector3.zero);
		SetVelocityVector(velocityVector);
	}

	private void ManageMovementMechanics()
	{
		if (_climbing && !_managedMechanics)
		{
			_resetMechanics = false;
			_managedMechanics = true;
			_playerController.defaultMovement.mechanicEnabled = false;
			_playerController.slopeSliding.mechanicEnabled = false;
			_playerController.gravity.mechanicEnabled = false;
			_playerController.sliding.mechanicEnabled = false;
			_playerController.jumping.ResetJumping();
			_playerController.jumping.forceJump = true;
			_playerState.climbing = true;
		}
		else if (!_resetMechanics && !_climbing)
		{
			_playerController.defaultMovement.mechanicEnabled = true;
			_playerController.slopeSliding.mechanicEnabled = true;
			_playerController.gravity.mechanicEnabled = true;
			_playerController.sliding.mechanicEnabled = true;
			_playerState.climbing = false;
			_resetMechanics = true;
			_managedMechanics = false;
			_playerController.jumping.jumpDirection = Vector3.up;
			_playerController.jumping.forceJump = false;
		}
	}

	private void ResetClimbingVelocity()
	{
		SetVelocityVector(Vector3.zero);
	}

	public void EnableMovementMechanic(bool value)
	{
		mechanicEnabled = value;
	}

	public void SetVelocityVector(Vector3 vector)
	{
		_playerController.velocities[_mechanicIndex] = vector;
	}
}
