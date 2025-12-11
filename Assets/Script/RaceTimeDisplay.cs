using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class RaceTimeDisplay : MonoBehaviour
{
	public TMP_Text playernameDisplay;
	public TMP_Text playerTimeDisplay;
	public TMP_Text mapIDDisplay;
	public int checkpointID;
	public string playerName = ""; 
	public float raceTime = 0;
	public int mapID;
	private void Awake()
	{
		display();
	}
	private void display()
	{
		playernameDisplay.text = "Name: " + playerName;
		playerTimeDisplay.text = "Time: " + raceTime;
		mapIDDisplay.text = "" + mapID;
	}
}
