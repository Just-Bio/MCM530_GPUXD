using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
	//private GameObject[] sortedListOfTime;
	//public List<Vector3> DisplayBlocks = new List<Vector3>(100);
	public Leaderboard leaderboard;
	//public GameObject[] raceTimesToDisplay;
	public List<GameObject> instanciatedDisplayObjects;
	public GameObject timeDisplayPrefab;
	public GameObject parentObject;
	
	//public class racerTime { public string playerName = ""; public float time = 0; }
	//public racerTime[] listOfTimes;
	private void Awake()
	{
		return;
#pragma warning disable CS0162 // Unreachable code detected
		getScoreboard();

		if (leaderboard == null) { setScoreboard(leaderboard); getScoreboard(); }
#pragma warning restore CS0162 // Unreachable code detected
	}
	private void SortTimeList()
	{
		for (int i = 0; i < instanciatedDisplayObjects.Count; i++)
		{
			for (int j = i + 1; j < instanciatedDisplayObjects.Count; j++)
			{
				if (instanciatedDisplayObjects[j].GetComponent<RaceTimeDisplay>().raceTime > instanciatedDisplayObjects[i].GetComponent<RaceTimeDisplay>().raceTime)
				{
					GameObject QQ = instanciatedDisplayObjects[i];
					instanciatedDisplayObjects[i] = instanciatedDisplayObjects[j];
					instanciatedDisplayObjects[j] = QQ;
				}
			}
		}
	}
	public void setScoreboard(Leaderboard tempboard)
	{
		SaveSystem.SaveTime(tempboard);
	}
	public void getScoreboard()
	{
		return;
#pragma warning disable CS0162 // Unreachable code detected
		leaderboard = SaveSystem.LoadLeaderboard();
#pragma warning restore CS0162 // Unreachable code detected
	}
	public void FillDisplayList()
	{
		return;
#pragma warning disable CS0162 // Unreachable code detected
		for (int i = 0; i < leaderboard.leaderboardDatas.Count; i++)
		{
			instanciatedDisplayObjects.Add(Instantiate(timeDisplayPrefab, parentObject.transform) as GameObject);
			instanciatedDisplayObjects[i].GetComponent<RaceTimeDisplay>().playerName = leaderboard.leaderboardDatas[i].playerName;
			instanciatedDisplayObjects[i].GetComponent<RaceTimeDisplay>().raceTime = leaderboard.leaderboardDatas[i].timeValue;
			instanciatedDisplayObjects[i].GetComponent<RaceTimeDisplay>().mapID = leaderboard.leaderboardDatas[i].mapID;
		}
#pragma warning restore CS0162 // Unreachable code detected
	}
	public void AddToList(string playerName, float time, int mapID)
	{
		//GameObject newEntry = Instantiate(timeDisplayPrefab, parentObject.transform) as GameObject;
		//newEntry.GetComponent<RaceTimeDisplay>().playerName = playerName;
		//newEntry.GetComponent<RaceTimeDisplay>().raceTime = time;
		//newEntry.GetComponent<RaceTimeDisplay>().mapID = mapID;
		//LeaderboardData newEntry.timeValue = time;
		LeaderboardData newEntry = new LeaderboardData();
		newEntry.mapID = mapID;
		newEntry.playerName = playerName;
		newEntry.timeValue = time;
		Debug.Log(newEntry);
		leaderboard.leaderboardDatas.Add(newEntry);
		setScoreboard(leaderboard);
		SortTimeList();
	}
	public float GetTopscore()
	{
		SortTimeList();
		float toptime = instanciatedDisplayObjects[0].GetComponent<RaceTimeDisplay>().raceTime;
		return toptime;
	}
}
