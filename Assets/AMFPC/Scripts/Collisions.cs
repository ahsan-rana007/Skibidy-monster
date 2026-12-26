using UnityEngine;

public class Collisions : MonoBehaviour
{
	public delegate void landing();

	private PlayerController _playerController;

	public LayerMask groundLayer;

	public LayerMask ignoredLayers;

	[HideInInspector]
	public bool isGrounded;

	[HideInInspector]
	public bool frontCollision;

	[HideInInspector]
	public bool aboveCollision;

	[HideInInspector]
	public bool DownCollision;

	[HideInInspector]
	public float slopeAngle;

	[HideInInspector]
	public float slopeAngle1;

	[HideInInspector]
	public float aboveDistance;

	[HideInInspector]
	public Vector3 slopeNormal;

	public RaycastHit frontHit;

	public RaycastHit aboveHit;

	public RaycastHit downHit;

	public RaycastHit downLineHit;

	public RaycastHit groundHit;

	private float _lastYPos;

	private float _initialHeight;

	private bool _landed;

	private bool _fallingStarted;

	public FallEvent onFall;

	private Vector3 _castPos;

	private CharacterController _CC;

	public event landing OnLand;

	private void Awake()
	{
		_playerController = GetComponent<PlayerController>();
	}

	private void Start()
	{
		_CC = _playerController.characterController;
		_initialHeight = _CC.height;
	}

	private void Update()
	{
		SetSphereCastPosition();
		CheckIfGrounded();
		GetGroundSlopeAngle();
		CheckFrontCollision();
		SphereCastAbove();
		CheckIfLanded();
		LineCastDown();
	}

	private void CheckIfGrounded()
	{
		float maxDistance = _CC.height / 2f - _CC.radius + _CC.skinWidth * 2f;
		isGrounded = Physics.SphereCast(_castPos, _CC.radius, Vector3.down, out groundHit, maxDistance, groundLayer);
	}

	private void GetGroundSlopeAngle()
	{
		float maxDistance = _CC.skinWidth * 2f + _CC.height;
		Physics.SphereCast(_castPos, _CC.radius, Vector3.down, out downHit, maxDistance, groundLayer);
		slopeAngle = Vector3.Angle(Vector3.up, downHit.normal);
		slopeNormal = downHit.normal;
	}

	private void SetSphereCastPosition()
	{
		_castPos = base.transform.position;
	}

	private void CheckFrontCollision()
	{
		Vector3 origin = _castPos - (_CC.height / 2f - _CC.radius) * Vector3.up;
		float maxDistance = _CC.radius / 2f;
		frontCollision = Physics.SphereCast(origin, _CC.radius, base.transform.forward, out frontHit, maxDistance, ~(int)ignoredLayers);
	}

	private void SphereCastAbove()
	{
		float maxDistance = (_initialHeight + _CC.skinWidth) * 2f;
		Physics.SphereCast(_castPos, _CC.radius, Vector3.up, out aboveHit, maxDistance, ~(int)ignoredLayers);
		aboveDistance = (aboveHit.point - base.transform.position).magnitude - (_CC.height / 2f + _CC.skinWidth);
	}

	private void LineCastDown()
	{
		float maxDistance = (_initialHeight + _CC.skinWidth) * 2f;
		Physics.Raycast(_castPos, Vector3.down, out downLineHit, maxDistance, ~(int)ignoredLayers);
		slopeAngle1 = Vector3.Angle(Vector3.up, downLineHit.normal);
	}

	private void CheckIfLanded()
	{
		if (!_fallingStarted && !isGrounded && _playerController.playerVelocity.y < 0f)
		{
			_lastYPos = base.transform.position.y;
			_fallingStarted = true;
		}
		if (isGrounded && !_landed)
		{
			_fallingStarted = false;
			_landed = true;
			if (base.transform.position.y < _lastYPos)
			{
				float arg = Mathf.Abs(base.transform.position.y - _lastYPos);
				this.OnLand();
				FallEvent fallEvent = onFall;
				if (fallEvent != null)
				{
					fallEvent.Invoke(arg);
				}
			}
			_lastYPos = base.transform.position.y;
		}
		else if (!isGrounded)
		{
			_landed = false;
		}
	}
}
