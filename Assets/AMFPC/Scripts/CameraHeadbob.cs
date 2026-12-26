using System.Collections;
using UnityEngine;

public class CameraHeadbob : MonoBehaviour
{
	private PlayerController _playerController;

	private PlayerState _playerState;

	private Animator _headbobAnimator;

	private bool _playJumpHeadbob;

	private bool _playLandingHeadbob;

	private float _jumpAnimationLength;

	private float _landAnimationLength;

	private void Awake()
	{
		_playerController = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
	}

	private void Start()
	{
		_headbobAnimator = GetComponent<Animator>();
		_playerState = _playerController.playerState;
		GetAnimationClipsLength();
		_playerController.jumping.OnJump += PlayJumpHeadbob;
		_playerController.collisions.OnLand += PlayLandingHeadbob;
	}

	private void Update()
	{
		ManageHeadbobAnimations();
	}

	private void ManageHeadbobAnimations()
	{
		if (!_playJumpHeadbob && !_playLandingHeadbob)
		{
			if (_playerState.idle || _playerState.inAir || _playerState.climbing || _playerState.sliding)
			{
				_headbobAnimator.SetInteger("State", 0);
			}
			if (_playerState.walking)
			{
				_headbobAnimator.SetInteger("State", 1);
			}
			if (_playerState.running)
			{
				_headbobAnimator.SetInteger("State", 2);
			}
		}
		else if (!_playLandingHeadbob)
		{
			_headbobAnimator.SetInteger("State", 3);
		}
		else
		{
			_headbobAnimator.SetInteger("State", 4);
			_playJumpHeadbob = false;
		}
	}

	public void PlayJumpHeadbob()
	{
		StopCoroutine(Jump());
		StartCoroutine(Jump());
		_playJumpHeadbob = true;
	}

	public void PlayLandingHeadbob()
	{
		StopCoroutine(Land());
		StartCoroutine(Land());
		_playLandingHeadbob = true;
	}

	private IEnumerator Jump()
	{
		yield return new WaitForSeconds(_jumpAnimationLength);
		_playJumpHeadbob = false;
	}

	private IEnumerator Land()
	{
		yield return new WaitForSeconds(_landAnimationLength);
		_playLandingHeadbob = false;
	}

	public void GetAnimationClipsLength()
	{
		AnimationClip[] animationClips = _headbobAnimator.runtimeAnimatorController.animationClips;
		foreach (AnimationClip animationClip in animationClips)
		{
			string text = animationClip.name;
			if (!(text == "JumpHeadbob"))
			{
				if (text == "LandHeadbob")
				{
					_landAnimationLength = animationClip.length;
				}
			}
			else
			{
				_jumpAnimationLength = animationClip.length;
			}
		}
	}
}
