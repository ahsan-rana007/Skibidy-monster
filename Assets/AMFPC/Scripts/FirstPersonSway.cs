using UnityEngine;

public class FirstPersonSway : MonoBehaviour
{
	private InputManager _inputManager;

	[Range(0f, 10f)]
	public float swayAmount;

	[Range(0f, 10f)]
	public float rotationClamp;

	[Range(0f, 10f)]
	public float lerpSpeed;

	[Range(0f, 1f)]
	public float aimSwayMultiplier;

	private float swayMultiplier;

	private Vector2 _targetRot;

	[Range(0f, 1f)]
	public float xSwayMultiplier;

	[Range(0f, 1f)]
	public float ySwayMultiplier;

	[Range(0f, 1f)]
	public float zSwayMultiplier;


	private void Start()
	{
		swayMultiplier = 1f;
        _inputManager = base.transform.parent.parent.GetComponent<ItemManager>().inputManager;
        //Invoke("inputMana", 0.5f);
	}

	void inputMana()
	{
        _inputManager = base.transform.parent.parent.GetComponent<ItemManager>().inputManager;
    }

	private void Update()
	{
		SetTargetRotations();
		Rotate(_targetRot);
	}

	private void SetTargetRotations()
	{
		float y = _inputManager.cameraInput.y;
		float x = _inputManager.cameraInput.x;
		Vector2 zero = Vector2.zero;
		zero.x = swayAmount * x * swayMultiplier;
		zero.y = swayAmount * y * swayMultiplier;
		zero = Vector2.ClampMagnitude(zero, rotationClamp);
		_targetRot = Vector2.Lerp(_targetRot, zero, lerpSpeed * Time.deltaTime);
	}

	public void AimSway(bool value)
	{
		swayMultiplier = (value ? aimSwayMultiplier : 1f);
	}

	private void Rotate(Vector2 _rot)
	{
		base.transform.localRotation = Quaternion.Euler((0f - _rot.x) * xSwayMultiplier, _rot.y * ySwayMultiplier, _rot.y * zSwayMultiplier);
	}
}
