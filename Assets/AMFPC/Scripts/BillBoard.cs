using UnityEngine;

public class BillBoard : MonoBehaviour
{
	private Transform _cameraTransform;

	private void Awake()
	{
		_cameraTransform = Camera.main.transform;
	}

	private void LateUpdate()
	{
		base.transform.LookAt(base.transform.position + _cameraTransform.forward);
	}
}
