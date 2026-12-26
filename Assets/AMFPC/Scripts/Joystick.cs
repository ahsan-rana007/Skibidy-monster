using UnityEngine;
using UnityEngine.EventSystems;

public class Joystick : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IDragHandler, IPointerUpHandler
{
	private InputManager _inputManager;

	[SerializeField]
	private float _handleRange = 1f;

	private RectTransform _background;

	private RectTransform _handle;

	private Canvas _canvas;

	private Camera _camera;

	private Vector2 _input = Vector2.zero;

	public float Horizontal
	{
		get
		{
			return _input.x;
		}
	}

	public float Vertical
	{
		get
		{
			return _input.y;
		}
	}

	public float HandleRange
	{
		get
		{
			return _handleRange;
		}
		set
		{
			_handleRange = Mathf.Abs(value);
		}
	}

	private void Awake()
	{
		_inputManager = GameObject.FindGameObjectWithTag("InputManager").GetComponent<InputManager>();
	}

	private void Start()
	{
		_background = GetComponent<RectTransform>();
		_handle = base.transform.GetChild(0).GetComponent<RectTransform>();
		HandleRange = _handleRange;
		_canvas = GetComponentInParent<Canvas>();
		Vector2 vector = new Vector2(0.5f, 0.5f);
		_background.pivot = vector;
		_handle.anchorMin = vector;
		_handle.anchorMax = vector;
		_handle.pivot = vector;
		_handle.anchoredPosition = Vector2.zero;
	}

	private void Update()
	{
		Vector2 zero = Vector2.zero;
		zero.x = Horizontal;
		zero.y = Vertical;
		_inputManager.moveInput = zero;
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		OnDrag(eventData);
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		_input = Vector2.zero;
		_handle.anchoredPosition = Vector2.zero;
	}

	public void OnDrag(PointerEventData eventData)
	{
		_camera = null;
		if (_canvas.renderMode == RenderMode.ScreenSpaceCamera)
		{
			_camera = _canvas.worldCamera;
		}
		Vector2 vector = RectTransformUtility.WorldToScreenPoint(_camera, _background.position);
		Vector2 vector2 = _background.sizeDelta / 2f;
		_input = (eventData.position - vector) / (vector2 * _canvas.scaleFactor);
		HandleInput(_input.magnitude, _input.normalized);
		_handle.anchoredPosition = _input * vector2 * _handleRange;
	}

	private void HandleInput(float magnitude, Vector2 normalised)
	{
		if (magnitude > 1f)
		{
			_input = normalised;
		}
	}
}
