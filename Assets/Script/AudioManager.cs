using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
	public static AudioManager instance;
    [SerializeField]    private AudioSource soundFXObject;
	[SerializeField] private AudioSource uiSFXObject;

	private void Awake()
	{
		if(instance == null)
		{
			instance = this;
		}
	}
	public void PlaySoundFXClip(AudioClip audioClip, Transform spawnTransform,float volume, bool isUI)
	{
		if (!isUI) 
		{ 
			AudioSource audioSource = Instantiate(soundFXObject, spawnTransform.position, Quaternion.identity);
			audioSource.clip = audioClip;
			audioSource.volume = volume;
			audioSource.Play();
			float cliplength = audioSource.clip.length;
			Destroy(audioSource.gameObject, cliplength);
		}
		else 
		{ 
			AudioSource audioSource = Instantiate(uiSFXObject, spawnTransform.position, Quaternion.identity);
			audioSource.clip = audioClip;
			audioSource.volume = volume;
			audioSource.Play();
			float cliplength = audioSource.clip.length;
			Destroy(audioSource.gameObject, cliplength);
		}
		
	}
}
