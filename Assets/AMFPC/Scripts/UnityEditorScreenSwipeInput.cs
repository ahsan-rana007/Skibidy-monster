using UnityEngine;

public class UnityEditorScreenSwipeInput : MonoBehaviour
{
	private InputManager _inputManager;

	private Vector3 _lastPos;

	private Vector3 _deltaPos;

	[Range(0f, 2f)]
	public float sensitivity;

	private bool _mouseOverUI;

	private void Awake()
	{
		_inputManager = GetComponent<InputManager>();
	}

	private void Update()
	{
	}
}
