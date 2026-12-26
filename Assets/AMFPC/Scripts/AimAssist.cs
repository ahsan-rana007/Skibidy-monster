using UnityEngine;

public class AimAssist : MonoBehaviour
{
	[Range(0f, 2f)]
	public float radius;

	private bool _targetDetected;

	private Transform _target;

	private CameraLook cameraLook;

	private float xAngle;

	private float yAngle;

	[Range(0f, 100f)]
	public float strength;

	private Vector2 _targetRot;

	private void Start()
	{
		cameraLook = GetComponent<CameraLook>();
	}

	private void Update()
	{
		SetAimAssistValues();
		SetTargetRotationValues();
	}

	private void FixedUpdate()
	{
		RaycastAimAssistSphere();
	}

	public void RaycastAimAssistSphere()
	{
		RaycastHit hitInfo;
		if (!Physics.SphereCast(base.transform.position, radius, base.transform.forward, out hitInfo, 99f))
		{
			_targetDetected = false;
			return;
		}
		_targetDetected = hitInfo.transform.gameObject.GetComponent<AimAssistTarget>();
		if (_targetDetected)
		{
			_target = hitInfo.transform.gameObject.GetComponent<AimAssistTarget>().target;
		}
	}

	private void SetAimAssistValues()
	{
		Vector3 vector = (_targetDetected ? (_target.position - base.transform.position) : base.transform.forward);
		Vector3 vector2 = Vector3.ProjectOnPlane(vector, base.transform.up);
		Vector3 vector3 = Vector3.ProjectOnPlane(vector, base.transform.right);
		xAngle = 0f - Vector3.Angle(vector2, base.transform.forward);
		yAngle = Vector3.Angle(vector3, base.transform.forward);
		Vector3 vector4 = Vector3.ProjectOnPlane(vector2, base.transform.forward);
		Vector3 vector5 = Vector3.ProjectOnPlane(vector3, base.transform.forward);
		if (Vector3.Dot(vector4.normalized, base.transform.right) > 0f)
		{
			xAngle = 0f - xAngle;
		}
		if (Vector3.Dot(vector5.normalized, base.transform.up) < 0f)
		{
			yAngle = 0f - yAngle;
		}
	}

	private void SetTargetRotationValues()
	{
		if (_targetDetected)
		{
			_targetRot.x = (0f - yAngle / 5f) * strength * Time.fixedDeltaTime;
			_targetRot.y = xAngle * 15f * strength * Time.fixedDeltaTime;
			cameraLook.additionalRot = _targetRot;
		}
		else
		{
			cameraLook.additionalRot = Vector3.zero;
		}
	}
}
