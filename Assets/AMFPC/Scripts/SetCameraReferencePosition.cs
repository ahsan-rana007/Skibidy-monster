using UnityEngine;

public class SetCameraReferencePosition : MonoBehaviour
{
	private PlayerController _playerController;

	public Transform cameraReference;

	private CharacterController _CC;

	private void Awake()
	{
		_playerController = GetComponent<PlayerController>();
	}

	private void Start()
	{
		_CC = _playerController.characterController;
	}

	private void Update()
	{
		SetPosition();
	}

	private void SetPosition()
	{
		Vector3 b = base.transform.position + Vector3.up * (_CC.height / 2f - 0.1f);
		cameraReference.position = Vector3.Lerp(cameraReference.position, b, 25f * Time.deltaTime);
	}
}
