using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
[System.Serializable]
public class UserData
{
	public int chosenVehicle;
	public float masterVolume;
	public float musicVolume;
	public float sfxVolume;
	public float lookSensativity;
	public bool lookInverted;
	public bool fullscreenToggle;
	public float currantTopTime;
//	public TMP_Dropdown resolutionDropdown;
	public int graphicsChosen;
	public int currentResolution;
	public string playerName;
	public UserData(GameManager gameManager)
	{
		chosenVehicle = gameManager.characterPointer;
		masterVolume = gameManager.masterVolume;
		musicVolume = gameManager.musicVolume;
		sfxVolume = gameManager.sfxVolume;
		lookInverted = gameManager.lookInverted;
		fullscreenToggle = gameManager.fullscreenToggle;
		lookSensativity = gameManager.lookSensativity;
		currantTopTime = gameManager.currantTopTime;
	//	resolutionDropdown = menuData.resolutionDropdown;
		graphicsChosen = gameManager.graphicsChosen;
		currentResolution = gameManager.currentResolution;
		playerName = gameManager.playerName;
	}

}
