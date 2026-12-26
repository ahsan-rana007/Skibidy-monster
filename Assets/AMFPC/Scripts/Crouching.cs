using UnityEngine;

public class Crouching : MonoBehaviour
{
	public enum CrouchMode
	{
		Hold = 0,
		Toggle = 1
	}

	[HideInInspector]
	public bool mechanicEnabled;

	private PlayerController _playerController;

	public CrouchMode crouchMode;

	[Range(1f, 100f)]
	public float crouchingSpeed;

	[Range(0f, 5f)]
	public float crouchHeight;

	private CharacterController _CC;

	private Collisions _collisions;

	private float _targetHeight;

	private float _refHeight;

	private float _lastRefHeight;

	private float _CCInitialHeight;

	private bool _isCrouching;

	private void Awake()
	{
		_playerController = GetComponent<PlayerController>();
	}

	private void Start()
	{
		mechanicEnabled = true;
		_CC = _playerController.characterController;
		_refHeight = (_CCInitialHeight = (_lastRefHeight = _playerController.CCInitialHeight));
		_collisions = _playerController.collisions;
		_playerController.inputManager.onCrouchInputDown.AddListener(delegate
		{
			Crouch(!_isCrouching);
		});
		GetComponent<HealthManager>().OnDeath.AddListener(delegate
		{
			SetMechanic(false);
		});
		_targetHeight = _playerController.CCInitialHeight;
	}

	private void LateUpdate()
	{
		CancelHoldCrouch();
	}

	private void FixedUpdate()
	{
		ManageCrouching();
	}

	private void ManageCrouching()
	{
		_refHeight = Mathf.Lerp(_refHeight, _targetHeight, crouchingSpeed * Time.deltaTime);
		float num = _refHeight - _lastRefHeight;
		_lastRefHeight = _refHeight;
		_CC.height += num;
		if (_collisions.isGrounded)
		{
			_CC.transform.position = base.transform.position + 0.5f * num * Vector3.up;
		}
	}

	private void CancelHoldCrouch()
	{
		if (crouchMode == CrouchMode.Hold && !_playerController.inputManager.crouch && _isCrouching)
		{
			Crouch(false);
		}
	}

	public void Crouch(bool value)
	{
		if (!mechanicEnabled)
		{
			_targetHeight = _CCInitialHeight;
			_playerController.playerState.crouching = (_isCrouching = false);
			return;
		}
		bool flag = _collisions.aboveDistance >= _CCInitialHeight / 2f + _CC.skinWidth;
		if (!_isCrouching || flag)
		{
			_isCrouching = value;
			_targetHeight = (_isCrouching ? crouchHeight : _CCInitialHeight);
			_playerController.playerState.crouching = _isCrouching;
		}
	}

	public void EnableMovementMechanic(bool value)
	{
		mechanicEnabled = value;
	}

	private void SetMechanic(bool value)
	{
		mechanicEnabled = value;
	}
}
