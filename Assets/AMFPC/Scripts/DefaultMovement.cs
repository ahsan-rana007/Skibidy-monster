using UnityEngine;

public class DefaultMovement : MonoBehaviour
{
	[HideInInspector]
	public bool mechanicEnabled;

	private PlayerController playerController;

	[Range(0f, 35f)]
	public float runSpeed;

	[Range(0f, 35f)]
	public float walkSpeed;

	[Range(0f, 35f)]
	public float strafeSpeed;

	[Range(0f, 35f)]
	public float crouchSpeed;

	[Range(0f, 35f)]
	public float crouchStrafeSpeed;

	[Range(0f, 1f)]
	public float strafeControl;

	[HideInInspector]
	public float speed;

	[HideInInspector]
	public bool forceWalkSpeed;

	[HideInInspector]
	public bool canRun;

	[HideInInspector]
	public bool canDefaultMove;

	[HideInInspector]
	public Vector3 moveDir;

	private Vector3 _moveVector;

	private Vector3 _strafeMoveVector;

	private Vector3 _lastMoveDir;

	private int _mechanicIndex;

	private void Start()
	{
		playerController = GetComponent<PlayerController>();
		mechanicEnabled = (canDefaultMove = (canRun = true));
		_mechanicIndex = playerController.velocityVectorsCount;
		playerController.velocityVectorsCount++;
		playerController.collisions.OnLand += ResetLastMoveVector;
		GetComponent<HealthManager>().OnDeath.AddListener(delegate
		{
			SetMechanic(false);
		});
	}

	private void Update()
	{
		SetMoveVector();
		ManagePlayerSpeed();
		SetStrafeVelocity();
	}

	private void ManagePlayerSpeed()
	{
		Vector2 moveInput = playerController.inputManager.moveInput;
		if (moveInput == Vector2.zero)
		{
			speed = walkSpeed;
			return;
		}
		float num = ((Mathf.Abs(moveInput.x) > moveInput.y) ? walkSpeed : runSpeed);
		num = (forceWalkSpeed ? walkSpeed : num);
		float num2 = (playerController.playerState.crouching ? crouchSpeed : num);
		float num3 = (playerController.playerState.crouching ? crouchStrafeSpeed : strafeSpeed);
		speed = (playerController.collisions.isGrounded ? num2 : num3);
	}

	private void SetMoveVector()
	{
		if (!mechanicEnabled)
		{
			_moveVector = (_strafeMoveVector = Vector3.zero);
			SetVelocityVector(_moveVector);
			return;
		}
		Vector2 moveInput = playerController.inputManager.moveInput;
		moveDir = base.transform.right * moveInput.x + base.transform.forward * moveInput.y;
		if (canDefaultMove)
		{
			if (playerController.collisions.slopeAngle > playerController.characterController.slopeLimit)
			{
				_moveVector = Vector3.ProjectOnPlane(moveDir, Vector3.up).normalized * speed;
			}
			else
			{
				_moveVector = Vector3.ProjectOnPlane(moveDir, playerController.collisions.slopeNormal).normalized * speed;
			}
		}
		else
		{
			_moveVector = Vector3.zero;
		}
		_moveVector = (playerController.collisions.isGrounded ? _moveVector : _strafeMoveVector);
		SetVelocityVector(_moveVector);
	}

	private void SetStrafeVelocity()
	{
		if (playerController.collisions.isGrounded)
		{
			_lastMoveDir = moveDir;
		}
		_lastMoveDir = (_lastMoveDir + moveDir * strafeControl / 10f).normalized;
		_strafeMoveVector = _lastMoveDir * speed;
	}

	private void ResetLastMoveVector()
	{
		_lastMoveDir = Vector3.zero;
	}

	public void SetVelocityVector(Vector3 vector)
	{
		playerController.velocities[_mechanicIndex] = vector;
	}

	private void SetMechanic(bool value)
	{
		mechanicEnabled = value;
	}
}
