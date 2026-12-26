using System;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class HealthManager : MonoBehaviour
{
	private int _health;

	public int maxHealth;

	public UnityEvent OnDeath;

	public UnityEvent OnDamage;

	public UnityEvent OnRestore;

	public int Health
	{
		get
		{
			return _health;
		}
		set
		{
			if (value < 0)
			{
				_health = 0;
			}
			else
			{
				_health = Mathf.Clamp(value, 0, maxHealth);
			}
		}
	}

	private void Awake()
	{
		Health = maxHealth;
	}

	public void Damage(int amount)
	{
		if (Health > 0)
		{
			Health -= amount;
			if (OnDamage != null)
			{
				OnDamage.Invoke();
			}
			if (Health <= 0 && OnDeath != null)
			{
				OnDeath.Invoke();

				Debug.Log("on death mechanism fixed in script");
				if(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "Game") 
				{
					gameObject.transform.parent.GetComponent<DeathManage>().OnLossPanel();
					gameObject.transform.parent.GetComponent<DeathManage>().OndeathAd();
					gameObject.transform.parent.GetComponent<DeathManage>().toggleInvUI();
				}
			}
		}
	}

    public void Damage(int amount, bool Player)
    {
        if (Health > 0)
        {
            Health -= amount;
            if (OnDamage != null)
            {
                OnDamage.Invoke();
            }
            if (Health <= 0 && OnDeath != null)
            {
                OnDeath.Invoke();

                Debug.Log("on death mechanism fixed in script");
                if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "Game" && Player)
                {
                    gameObject.transform.parent.parent.GetComponent<DeathManage>().OnLossPanel();
                    gameObject.transform.parent.parent.GetComponent<DeathManage>().OndeathAd();
                    gameObject.transform.parent.parent.GetComponent<DeathManage>().toggleInvUI();
                }
            }
        }
    }

    public void RestoreHealth()
	{
		Health = maxHealth;
		OnRestore.Invoke();
	}
}
