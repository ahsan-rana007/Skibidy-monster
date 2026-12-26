using UnityEngine;

public class TrailFaide : MonoBehaviour
{
	private Color _color;

	private float _speed = 45f;

	private LineRenderer _lineRenderer;

	private void Start()
	{
		_lineRenderer = GetComponent<LineRenderer>();
		_color = _lineRenderer.startColor;
		_color.a = 0f;
		LineRenderer lineRenderer = _lineRenderer;
		Color startColor = (_lineRenderer.endColor = _color);
		lineRenderer.startColor = startColor;
	}

	private void Update()
	{
		_color.a = Mathf.Lerp(_color.a, 0f, Time.deltaTime * _speed);
		LineRenderer lineRenderer = _lineRenderer;
		Color startColor = (_lineRenderer.endColor = _color);
		lineRenderer.startColor = startColor;
	}

	public void SetAlpha(int value)
	{
		_color.a = value;
	}
}
