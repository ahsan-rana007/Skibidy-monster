using UnityEngine;

public class PlayerState : MonoBehaviour
{
	private PlayerController _playerController;

	[HideInInspector]
	public bool idle;

	[HideInInspector]
	public bool walking;

	[HideInInspector]
	public bool running;

	[HideInInspector]
	public bool slopeSliding;

	[HideInInspector]
	public bool sliding;

	[HideInInspector]
	public bool climbing;

	[HideInInspector]
	public bool crouching;

	[HideInInspector]
	public bool inAir;

	private void Awake()
	{
		_playerController = GetComponent<PlayerController>();
	}

	private void Update()
	{
		if (sliding || climbing || slopeSliding)
		{
			inAir = false;
			idle = false;
			running = false;
			walking = false;
			return;
		}
		Vector2 zero = Vector2.zero;
		zero.x = Mathf.Abs(_playerController.playerVelocity.x);
		zero.y = Mathf.Abs(_playerController.playerVelocity.z);
		float speed = _playerController.defaultMovement.speed;
		float walkSpeed = _playerController.defaultMovement.walkSpeed;
		float runSpeed = _playerController.defaultMovement.runSpeed;
		if (_playerController.collisions.isGrounded && Mathf.Round(zero.magnitude) >= _playerController.defaultMovement.walkSpeed)
		{
			idle = false;
			inAir = false;
			if (speed == walkSpeed)
			{
				walking = true;
				running = false;
			}
			else if (speed == runSpeed)
			{
				running = true;
				walking = false;
			}
		}
		else
		{
			if (!_playerController.collisions.isGrounded)
			{
				idle = false;
				inAir = true;
			}
			else
			{
				idle = true;
				inAir = false;
			}
			running = false;
			walking = false;
		}
	}
}
