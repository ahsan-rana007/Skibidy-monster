using UnityEngine;
using UnityEngine.Events;

public class InputManager : MonoBehaviour
{
	public UnityEvent onJumpInputDown;

	public UnityEvent onJumpInputUp;

	[HideInInspector]
	public bool jump;

	public UnityEvent onCrouchInputDown;

	public UnityEvent onCrouchInputUp;

	[HideInInspector]
	public bool crouch;

	public UnityEvent onInteractInputDown;

	public UnityEvent onInteractInputUp;

	[HideInInspector]
	public bool interact;

	public UnityEvent onFireInputDown;

	public UnityEvent onFireInputUp;

	[HideInInspector]
	public bool fire;

	public UnityEvent onADSInputDown;

	public UnityEvent onADSInputUp;

	[HideInInspector]
	public bool aim;

	public UnityEvent toggleInventoryUI;

	public UnityEvent onReloadInputDown;

	public UnityEvent onReloadInputUp;

	[HideInInspector]
	public bool reload;

	[HideInInspector]
	public Vector2 moveInput;

	[HideInInspector]
	public Vector2 cameraInput;

	public void ADSInputDown()
	{
		onADSInputDown.Invoke();
		aim = true;
	}

	public void ADSInputUp()
	{
		onADSInputUp.Invoke();
		aim = false;
	}

	public void ReloadInputDown()
	{
		onReloadInputDown.Invoke();
		reload = true;
	}

	public void ReloadInputUp()
	{
		onReloadInputUp.Invoke();
		reload = false;
	}

	public void FireInputDown()
	{
		onFireInputDown.Invoke();
		fire = true;
	}

	public void FireInputUp()
	{
		onFireInputUp.Invoke();
		fire = false;
	}

	public void InteractInputDown()
	{
		onInteractInputDown.Invoke();
		interact = true;
	}

	public void InteracInputUp()
	{
		onInteractInputUp.Invoke();
		interact = false;
	}

	public void CrouchInputDown()
	{
		onCrouchInputDown.Invoke();
		crouch = true;
	}

	public void CrouchInputUp()
	{
		onCrouchInputUp.Invoke();
		crouch = false;
	}

	public void JumpInputDown()
	{
		onJumpInputDown.Invoke();
		jump = true;
	}

	public void JumpInputUp()
	{
		onJumpInputUp.Invoke();
		jump = false;
	}

	public void ToggleInventoryUI()
	{
		toggleInventoryUI.Invoke();
	}
}
