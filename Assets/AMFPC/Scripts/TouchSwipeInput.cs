using UnityEngine;

public class TouchSwipeInput : MonoBehaviour
{
	private Vector2 input = Vector2.zero;

	public Touch mytouch;

	public Touch nullTouch;

	private int cameraControlAreaTouchId;

	private InputManager _inputManager;

	public float Horizontal
	{
		get
		{
			return input.y;
		}
	}

	public float Vertical
	{
		get
		{
			return input.x;
		}
	}

	private void Awake()
	{
		
	}

	private void Start()
	{
		cameraControlAreaTouchId = -1;
		Input.multiTouchEnabled = true;
		nullTouch = default(Touch);
        _inputManager = base.transform.parent.GetComponent<InputManager>();
    }

	void inputMana()
	{
        //_inputManager = base.transform.parent.GetComponent<InputManager>();
    }

	private void Update()
	{
		GetTouchInput();
		_inputManager.cameraInput = input;
	}

	private void GetTouchInput()
	{
		Touch[] touches = Input.touches;
		for (int i = 0; i < touches.Length; i++)
		{
			Touch touch = touches[i];
			if (touch.phase == TouchPhase.Began && cameraControlAreaTouchId == -1 && touch.position.x >= (float)(Screen.width / 2))
			{
				cameraControlAreaTouchId = touch.fingerId;
				mytouch = touch;
			}
			if (touch.phase == TouchPhase.Moved && touch.fingerId == cameraControlAreaTouchId)
			{
				mytouch = touch;
			}
			if (touch.phase == TouchPhase.Ended && touch.fingerId == cameraControlAreaTouchId)
			{
				cameraControlAreaTouchId = -1;
				mytouch = nullTouch;
			}
			if (touch.phase == TouchPhase.Stationary && touch.position.x >= (float)(Screen.width / 2))
			{
				mytouch = nullTouch;
			}
		}
		input.y = Mathf.Lerp(input.y, mytouch.deltaPosition.x, 25f * Time.deltaTime);
		input.x = Mathf.Lerp(input.x, mytouch.deltaPosition.y, 25f * Time.deltaTime);
	}
}
