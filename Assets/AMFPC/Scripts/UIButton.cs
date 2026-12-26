using UnityEngine;
using UnityEngine.EventSystems;

public class UIButton : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
{
	public ButtonDown OnButtonDown;

	public ButtonUp OnButtonUp;

	[HideInInspector]
	public bool PointerDown;

	[HideInInspector]
	public bool PointerUp;

	public void OnPointerDown(PointerEventData eventData)
	{
		if (OnButtonDown != null)
		{
			OnButtonDown.Invoke();
		}
		PointerDown = true;
		PointerUp = false;
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		if (OnButtonUp != null)
		{
			OnButtonUp.Invoke();
		}
		PointerDown = false;
		PointerUp = true;
	}
}
