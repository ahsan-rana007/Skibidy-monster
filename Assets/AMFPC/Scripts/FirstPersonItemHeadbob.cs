using System.Collections;
using UnityEngine;

public class FirstPersonItemHeadbob : MonoBehaviour
{
	private PlayerController _playerController;

	private PlayerState _playerState;

	[HideInInspector]
	public bool aiming;

	[HideInInspector]
	public bool playMovementAnimations;

	private Animator _anim;

	private float _jumpClipLength;

	private float _landClipLength;

	private bool _playJumpHeadbob;

	private bool _playLandHeadbob;

	private void Awake()
	{
		_playerController = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
	}

	private void Start()
	{
		_playerState = _playerController.playerState;
		playMovementAnimations = true;
		_anim = GetComponent<Animator>();
		GetAnimationClipsLenght(_anim);
		_playerController.jumping.OnJump += PlayJumpHeadbob;
		_playerController.collisions.OnLand += PlayLandingHeadbob;
	}

	private void Update()
	{
		ManageAnimations();
	}

	private void ManageAnimations()
	{
		if (aiming)
		{
			SetAnimation(0);
		}
		else if (_playLandHeadbob)
		{
			SetAnimation(5);
		}
		else if (_playJumpHeadbob)
		{
			SetAnimation(4);
		}
		else if (!playMovementAnimations)
		{
			SetAnimation(0);
		}
		else if (_playerState.idle || _playerState.inAir || _playerState.climbing || _playerState.sliding)
		{
			SetAnimation(0);
		}
	}

	public void PlayJumpHeadbob()
	{
		if (!aiming)
		{
			StopCoroutine(Jump());
			StartCoroutine(Jump());
			_playJumpHeadbob = true;
		}
	}

	public void PlayLandingHeadbob()
	{
		if (!aiming)
		{
			StopCoroutine(Land());
			StartCoroutine(Land());
			_playLandHeadbob = true;
		}
	}

	private IEnumerator Jump()
	{
		yield return new WaitForSeconds(_jumpClipLength);
		_playJumpHeadbob = false;
	}

	private IEnumerator Land()
	{
		yield return new WaitForSeconds(_landClipLength);
		_playLandHeadbob = false;
	}

	public void GetAnimationClipsLenght(Animator animator)
	{
		AnimationClip[] animationClips = animator.runtimeAnimatorController.animationClips;
		foreach (AnimationClip animationClip in animationClips)
		{
			string text = animationClip.name;
			if (!(text == "Jump"))
			{
				if (text == "Land")
				{
					_landClipLength = animationClip.length;
				}
			}
			else
			{
				_jumpClipLength = animationClip.length;
			}
		}
	}

	private void SetAnimation(int TransitionInt)
	{
		_anim.SetInteger("State", TransitionInt);
	}
}
