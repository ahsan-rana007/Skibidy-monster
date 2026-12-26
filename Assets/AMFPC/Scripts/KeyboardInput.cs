using UnityEngine;

public class KeyboardInput : MonoBehaviour
{
	private InputManager _inputManager;

	public Vector2 _moveInput;

	public KeyCode jump;

	public KeyCode crouch;

	public KeyCode reload;

	public KeyCode interact;

	private void Awake()
	{
		_inputManager = base.transform.parent.GetComponent<InputManager>();
	}

	private void Update()
	{
		_moveInput.x = Input.GetAxisRaw("Horizontal");
		_moveInput.y = Input.GetAxisRaw("Vertical");
		_inputManager.moveInput = _moveInput;
		if (Input.GetKeyDown(jump))
		{
			_inputManager.JumpInputDown();
		}
		if (Input.GetKeyUp(jump))
		{
			_inputManager.JumpInputUp();
		}
		if (Input.GetKeyDown(crouch))
		{
			_inputManager.CrouchInputDown();
		}
		if (Input.GetKeyUp(crouch))
		{
			_inputManager.CrouchInputUp();
		}
		if (Input.GetKeyDown(reload))
		{
			_inputManager.ReloadInputDown();
		}
		if (Input.GetKeyUp(reload))
		{
			_inputManager.ReloadInputUp();
		}
		if (Input.GetKeyDown(interact))
		{
			_inputManager.InteractInputDown();
		}
		if (Input.GetKeyUp(interact))
		{
			_inputManager.InteracInputUp();
		}
	}
}
