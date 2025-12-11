using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[System.Serializable]

public class LeaderboardData
{
	public float timeValue { get; set; }
	public int mapID { get; set; }

	public string playerName { get; set; }
	//public List<Vector3> DisplayBlocks;// = new List<Vector3>(100);
	//public int test;
	//public LeaderboardData(ScoreManager scoreManag)
	//{
	//	Leaderboard = scoreManag;

	//}
}
public class Leaderboard
{
	public List<LeaderboardData> leaderboardDatas { get; set; }
}
