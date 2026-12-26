using UnityEngine;

public class CameraLook : MonoBehaviour
{
	private Transform _playerTransform;

	private PlayerController _playerController;

	[HideInInspector]
	public InputManager inputManager;

	[Range(0f, 100f)]
	public float sensitivity;

	[HideInInspector]
	public float sensitivityMultiplier;

	private float _xRotation;

	[HideInInspector]
	public Vector2 rot;

	[HideInInspector]
	public Vector2 additionalRot;

	[HideInInspector]
	public bool canRotateCamera;

	private Transform _cameraPositionReference;

	private void Awake()
	{
		_playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
		_playerController = _playerTransform.gameObject.GetComponent<PlayerController>();
		_cameraPositionReference = _playerTransform.GetComponent<SetCameraReferencePosition>().cameraReference;
		inputManager = _playerController.inputManager;
		_playerTransform.forward = base.transform.parent.transform.forward;
	}

	private void Start()
	{
		sensitivityMultiplier = 1f;
		canRotateCamera = true;
        inputManager = _playerController.inputManager;
    }

	private void Update()
	{
		SetRotationValues();
	}

	private void LateUpdate()
	{
		RotateCamera();
		SetPosition(_cameraPositionReference.position);
	}

	private void SetRotationValues()
	{
		if (canRotateCamera)
		{
			Vector3 vector = inputManager.cameraInput;
			rot.x -= vector.x * (sensitivity * sensitivityMultiplier) * Time.fixedDeltaTime;
			rot.x = Mathf.Clamp(rot.x + additionalRot.x, -90f, 90f);
			rot.y = vector.y * (sensitivity * sensitivityMultiplier) + additionalRot.y;
			_xRotation = base.transform.rotation.x + rot.x;
		}
	}

	private void RotateCamera()
	{
		if (canRotateCamera)
		{
			base.transform.localRotation = Quaternion.Euler(_xRotation, 0f, 0f);
			_playerTransform.Rotate(_playerTransform.up, rot.y * Time.fixedDeltaTime);
			base.transform.parent.parent.Rotate(_playerTransform.up, rot.y * Time.fixedDeltaTime);
		}
	}

	private void SetPosition(Vector3 position)
	{
		base.transform.parent.parent.position = position;
	}
}
