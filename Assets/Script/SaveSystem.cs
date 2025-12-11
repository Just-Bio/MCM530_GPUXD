using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

public static class SaveSystem
{
	public static void SaveUser(GameManager gameManager)
	{
		BinaryFormatter formatter = new BinaryFormatter(); // jbg = justbiogames
		string path = Application.persistentDataPath + "/user.jbg";
		FileStream stream = new FileStream(path, FileMode.Create);

		UserData data = new UserData(gameManager);

		formatter.Serialize(stream, data);
		stream.Close();
	}
	public static UserData LoadUser()
	{
		string path = Application.persistentDataPath + "/user.jbg";
		if (File.Exists(path))
		{
			BinaryFormatter formatter = new BinaryFormatter();
			FileStream stream = new FileStream(path, FileMode.Open);
			UserData data = formatter.Deserialize(stream) as UserData;
			stream.Close();

			return data;
		}
		else
		{
			Debug.LogError("User Data not found in " + path);
			return null;
		}
	}
	public static void SaveTime(Leaderboard scoreData)
	{
		if (scoreData == null) { return; }
		BinaryFormatter formatter = new BinaryFormatter(); // jbg = justbiogames
		string path = Application.persistentDataPath + "/leaderboard.jbg";
		FileStream stream = new FileStream(path, FileMode.Create);

		Leaderboard data = scoreData;
		
		formatter.Serialize(stream, data);
		stream.Close();
	}
	public static Leaderboard LoadLeaderboard()
	{
		string path = Application.persistentDataPath + "/leaderboard.jbg";
		if (File.Exists(path))
		{
			BinaryFormatter formatter = new BinaryFormatter();
			FileStream stream = new FileStream(path, FileMode.Open);
			Leaderboard data = formatter.Deserialize(stream) as Leaderboard;
			stream.Close();

			return data;
		}
		else
		{
			//Debug.LogError("Leaderboard Data not found in " + path);
			return null;
		}
	}
}
