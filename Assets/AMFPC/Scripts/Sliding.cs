using UnityEngine;
using UnityEngine.Events;

public class Sliding : MonoBehaviour
{
	[HideInInspector]
	public bool mechanicEnabled = true;

	private PlayerController _playerController;

	private InputManager _inputManager;

	[Range(0f, 35f)]
	public float slidingVelocity;

	[Range(0f, 35f)]
	public float slideDuration;

	[Range(0f, 35f)]
	public float slidingSpeedThreshold;

	[Range(0f, 35f)]
	public float timeBetweenSlides;

	public bool endOfSlideCancelsCrouch;

	private PlayerState _playerState;

	private Collisions _collisions;

	private bool _slide;

	private bool _reset;

	private float _slideDuration;

	private float _slideTimer;

	private Vector3 _slideDirection;

	private int _mechanicIndex;

	public UnityEvent OnSlide;

	private void Awake()
	{
		_playerController = GetComponent<PlayerController>();
		_playerState = _playerController.playerState;
		_collisions = _playerController.collisions;
		_playerController.collisions.OnLand += CancelSlide;
	}

	private void Start()
	{
		mechanicEnabled = true;
		_inputManager = _playerController.inputManager;
		_slideDuration = slideDuration;
		_inputManager.onCrouchInputDown.AddListener(CheckForSlide);
		_mechanicIndex = _playerController.velocityVectorsCount;
		_playerController.velocityVectorsCount++;
	}

	private void Update()
	{
		if (!mechanicEnabled)
		{
			SetVelocityVector(Vector3.zero);
			return;
		}
		GetSlidingDirection();
		SlidingTimer();
		ManageDefaultMovement();
		CheckFrontCollisionWhileSliding();
		Slide();
	}

	private void Slide()
	{
		if (_slideTimer < timeBetweenSlides)
		{
			_slideTimer += Time.deltaTime;
		}
		if (_slide)
		{
			Vector3 velocityVector = _slideDirection * slidingVelocity * (_slideDuration / slideDuration);
			SetVelocityVector(velocityVector);
		}
	}

	private void SlidingTimer()
	{
		if (!_slide)
		{
			_playerState.sliding = false;
		}
		else if (_collisions.isGrounded)
		{
			if (_playerState.crouching)
			{
				_slideDuration -= Time.deltaTime;
				_playerState.sliding = true;
			}
			else
			{
				_slideDuration = 0f;
			}
			if (_slideDuration <= 0f)
			{
				CancelSlide();
			}
		}
	}

	private void CheckForSlide()
	{
		if (mechanicEnabled && !_slide && !_collisions.frontCollision && _slideTimer >= timeBetweenSlides)
		{
			_slideTimer = 0f;
			_slide = Vector3.ProjectOnPlane(_playerController.playerVelocity, Vector3.up).magnitude > slidingSpeedThreshold && _collisions.isGrounded;
			if (_slide)
			{
				OnSlide.Invoke();
			}
		}
	}

	private void GetSlidingDirection()
	{
		if (_inputManager.moveInput != Vector2.zero && !_slide)
		{
			Vector2 moveInput = _playerController.inputManager.moveInput;
			_slideDirection = (base.transform.right * moveInput.x + base.transform.forward * moveInput.y).normalized;
		}
	}

	private void ManageDefaultMovement()
	{
		if (_slide)
		{
			_reset = false;
			_playerController.defaultMovement.mechanicEnabled = false;
		}
		else if (!_reset)
		{
			_reset = true;
			_playerController.defaultMovement.mechanicEnabled = true;
		}
	}

	private void CheckFrontCollisionWhileSliding()
	{
		if (_collisions.frontCollision && _slide)
		{
			CancelSlide();
		}
	}

	public void CancelSlide()
	{
		_slide = false;
		_playerState.sliding = false;
		_slideDuration = slideDuration;
		if (_playerState.crouching && endOfSlideCancelsCrouch)
		{
			_playerController.crouching.Crouch(false);
		}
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
