using UnityEngine;

public class Jumping : MonoBehaviour
{
	public delegate void PlayerJump();

	[HideInInspector]
	public bool mechanicEnabled = true;

	private PlayerController _playerController;

	[Range(0f, 25f)]
	public int airJumps;

	[Range(0f, 50f)]
	public float jumpVelocity;

	public bool jumpWhileCrouching;

	[HideInInspector]
	public Vector3 jumpDirection;

	[HideInInspector]
	public bool forceJump;

	private int _mechanicIndex;

	private Vector3 _jumpVector;

	private int _airJumps;

	private CharacterController _CC;

	public event PlayerJump OnJump;

	private void Awake()
	{
		_playerController = GetComponent<PlayerController>();
		_CC = _playerController.characterController;
	}

	private void Start()
	{
		jumpDirection = Vector3.up;
		mechanicEnabled = true;
		_playerController.inputManager.onJumpInputDown.AddListener(Jump);
		_mechanicIndex = _playerController.velocityVectorsCount;
		_playerController.velocityVectorsCount++;
		_airJumps = airJumps;
		GetComponent<HealthManager>().OnDeath.AddListener(delegate
		{
			SetMechanic(false);
		});
		_playerController.collisions.OnLand += ResetJumping;
	}

	public void Jump()
	{
		if (!mechanicEnabled)
		{
			SetVelocityVector(_jumpVector);
			return;
		}
		float num = _playerController.CCInitialHeight / 2f + _CC.skinWidth;
		bool flag = _playerController.collisions.aboveDistance >= num;
		if ((jumpWhileCrouching && _playerController.playerState.crouching) || !_playerController.playerState.crouching)
		{
			if ((_playerController.collisions.isGrounded && flag) || forceJump)
			{
				_jumpVector = jumpVelocity * jumpDirection;
				SetVelocityVector(_jumpVector);
				this.OnJump();
			}
			else if (_airJumps > 0 && flag)
			{
				_playerController.gravity.ResetGravity();
				_jumpVector = jumpVelocity * jumpDirection;
				SetVelocityVector(_jumpVector);
				_airJumps--;
				this.OnJump();
			}
		}
	}

	public void ResetJumping()
	{
		_jumpVector = Vector3.zero;
		_airJumps = airJumps;
		SetVelocityVector(_jumpVector);
	}

	public void SetVelocityVector(Vector3 vector)
	{
		_playerController.velocities[_mechanicIndex] = vector;
	}

	private void SetMechanic(bool value)
	{
		mechanicEnabled = value;
	}
}
