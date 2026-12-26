using UnityEngine;

public class FirstPersonAim : MonoBehaviour
{
	[Header("Aim Settings")]
	[Range(0f, 180f)]
	public float aimFieldOfView;

	[Range(0f, 10f)]
	public float aimTransitionDuration;

	private float _aimTransitionTimer;

	[HideInInspector]
	public bool isAiming;

	[HideInInspector]
	public bool holdAim;

	[Range(0f, 2f)]
	public float aimSensitivityMultiplier;

	[HideInInspector]
	public bool canAim;

	[HideInInspector]
	public bool sniper;

	public Vector3 aimPosition;

	private Vector3 _initialPosition;

	private Vector3 _targetPosition;

	private ItemManager _itemManager;

	private FirstPersonSway _firstPersonSway;

	private WeaponObject _weaponItem;

	private void Start()
	{
		canAim = true;
		isAiming = false;
		_firstPersonSway = base.transform.GetChild(0).GetComponent<FirstPersonSway>();
		_itemManager = base.transform.parent.GetComponent<ItemManager>();
		_initialPosition = base.transform.localPosition;
		_aimTransitionTimer = aimTransitionDuration;
		_targetPosition = _initialPosition;
		_weaponItem = GetComponent<ItemSettings>().item as WeaponObject;
		if (!holdAim)
		{
			_itemManager.inputManager.onADSInputDown.AddListener(delegate
			{
				SwitchAiming(!isAiming);
			});
		}
	}

	private void Update()
	{
		SetItemPosition();
		AimingTimer();
	}

	private void SetItemPosition()
	{
		_targetPosition = (isAiming ? aimPosition : _initialPosition);
		base.transform.localPosition = Vector3.Lerp(base.transform.localPosition, _targetPosition, 20f * Time.deltaTime);
	}

	private void AimingTimer()
	{
		_aimTransitionTimer -= Time.deltaTime;
		if (_aimTransitionTimer < aimTransitionDuration / 2f)
		{
			_aimTransitionTimer = aimTransitionDuration;
			_itemManager.UIReference.crosshair.SetActive(!isAiming);
			_itemManager.playerController.defaultMovement.forceWalkSpeed = isAiming;
		}
	}

	private void OnDisable()
	{
		_targetPosition = _initialPosition;
		isAiming = false;
		_firstPersonSway.AimSway(isAiming);
		_itemManager.fieldOfView.targetFOV = _itemManager.fieldOfView.initialFOV;
	}

	public void SwitchAiming(bool _aim)
	{
		if (!(!canAim && _aim) && base.gameObject.activeSelf)
		{
			if (_aim)
			{
				_itemManager.audioSource.PlayOneShot(_weaponItem.aimSFX);
			}
			else
			{
				_itemManager.audioSource.PlayOneShot(_weaponItem.cancelAimSFX);
			}
			_aimTransitionTimer = aimTransitionDuration;
			isAiming = _aim;
			_itemManager.firstPersonItemHeadbob.aiming = isAiming;
			_itemManager.cameraLook.sensitivityMultiplier = (isAiming ? aimSensitivityMultiplier : 1f);
			_itemManager.playerController.defaultMovement.canRun = !isAiming;
			_firstPersonSway.AimSway(isAiming);
			_itemManager.fieldOfView.targetFOV = (_aim ? aimFieldOfView : _itemManager.fieldOfView.initialFOV);
		}
	}

	public void ShowFirstPersonItemGFX(bool value)
	{
		if (value)
		{
			_itemManager.secondaryCamera.cullingMask &= ~(1 << LayerMask.NameToLayer("FPS Arms"));
		}
		else
		{
			_itemManager.secondaryCamera.cullingMask |= 1 << LayerMask.NameToLayer("FPS Arms");
		}
	}
}
