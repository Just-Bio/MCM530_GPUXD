using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterEffects : MonoBehaviour
{
	public Material brakeLights;
	public AudioClip skidClip;
	public AudioClip engineClip;
	public TrailRenderer[] tireMarks;
	public ParticleSystem[] smoke;
	public ParticleSystem[] nitrus;
	public ParticleSystem[] lightning;
	
	//public GameObject lights;
	private PlayerMovement player;
	private InputManager inputManag;
	private bool smokeFlag = false;
	private bool tireMarksFlag;
	public float engineSFXCooldown;
	private bool engineCooldown;

	private void Start()
	{
		if (gameObject.tag == "AI") return;
		player = GetComponent<PlayerMovement>();
		inputManag = GetComponent<InputManager>();
		if (!player.isHumanoid)
		{
			stopEmitter();
			activateSmoke(false);
		}

	}

	private void FixedUpdate()
	{
		if (gameObject.tag == "AI") return;
		if (player.isHumanoid)
		{
			activateLightning();
			return;
		}
		//playEngine();
		chectDrift();
		//activateSmoke();
		// activateLights();
		
	}
	private void playEngine()
	{
		if (engineSFXCooldown <= 0) { engineCooldown = true; }
		if (player.speedinKPH >= 1 && engineCooldown)
		{
			AudioManager.instance.PlaySoundFXClip(engineClip, transform, 0.25f, false);
			engineSFXCooldown = engineClip.length;
			engineCooldown = false;
		}
		engineSFXCooldown -= Time.deltaTime;
	}
	private void activateLightning()
	{
		for (int i = 0; i < lightning.Length; i++)
		{
			var emission = lightning[i].emission;
			emission.rateOverTime = (int)player.speedinKPH;
		}
	}
	public void activateSmoke(bool playSmoke)
	{
		for (int i = 0; i < smoke.Length; i++)
		{
			if (playSmoke)
			{
				var emission = smoke[i].emission;
				emission.rateOverTime = ((int)player.speedinKPH * 2 >= 100) ? (int)player.speedinKPH * 2 : 2000;
				smoke[i].Play();
				smokeFlag = true;
			}
			if (!playSmoke)
			{
				smoke[i].Stop();
				smokeFlag = false;
			}
		}

		if (smokeFlag)
		{
			for (int i = 0; i < smoke.Length; i++)
			{
				var emission = smoke[i].emission;
				emission.rateOverTime = ((int)player.speedinKPH * 10 <= 100) ? (int)player.speedinKPH * 10 : 2000;
			}
		}
	}
	private void chectDrift()
	{
		if (inputManag.brake) startEmitter();
		else stopEmitter();
	}
	public void toggleBoostEmitter(bool boostOn)
	{
		for (int i = 0; i < nitrus.Length; i++)
		{
			if (boostOn)
			{
				var emission = nitrus[i].emission;
				emission.rateOverTime = ((int)player.speedinKPH * 2 >= 100) ? (int)player.speedinKPH * 2 : 2000;
				nitrus[i].Play();
			}
			if (!boostOn)
			{
				nitrus[i].Stop();
			}
		}
	}

	private void startEmitter()
	{
		if (tireMarksFlag) return;
		foreach (TrailRenderer T in tireMarks)
		{
			T.emitting = true;
		}
		AudioManager.instance.PlaySoundFXClip(skidClip, transform, 1f, false);
		tireMarksFlag = true;
	}
	private void stopEmitter()
	{
		if (!tireMarksFlag) return;
		foreach (TrailRenderer T in tireMarks)
		{
			T.emitting = false;
		}
		tireMarksFlag = false;
	}
}
