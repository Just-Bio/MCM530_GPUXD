using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TMPro;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static System.TimeZoneInfo;

public class GameManager : MonoBehaviour
{
	public static GameManager instance;

	public UserData userData;
	public Leaderboard leaderboard;
	//public CharacterList characterList;
	public MenuManager menuManag;
	public PlayerMovement player;
	public ScoreManager scoreManag;
	public GameObject playerUI;
	public GameObject startPosition;
	public TMP_Text displayTimer;
	public TMP_Text playerGear;
	public TMP_Text playerSpeed;
	public TMP_Text lapTrackingDisplay;
	public TMP_Text endTimeDisplay;
	public TMP_Text topTimeDisplay;
	public TMP_Text countdownText;
	public Slider boostDisplay;
	public GameObject pauseUI;
	public GameObject ingameUI;
	public GameObject victoryUI;
	public bool paused;
	public int FPSRate;
	public bool raceActive;
	public Image boostSlidBackground;
	private Color defaultBoostCol;
	private Color noBoostCol = Color.red;
	public int currentLap = 0;
	public int maxLap;
	public int recentlyHitID;
	public CheckpointList checkPointList;
	public CheckpointList aiCheckpointList;
	public float elapsedTime;
	public float topTime;
	//public float tempSFXVolume;
	public float countdownTime;
	public AudioClip countdownClip;
	public AudioSource musicSource;
	public GameObject[] racerGameObjectList;
	public GameObject[] spawnPoints;
	public GameObject aiRacer;
	private LevelData levelData;
	private float sfxCooldown = 1f;
	private bool lvlLoaded;
	public bool levelLoaded;

	#region
	public CharacterList listOfCharacters;
	public bool fullscreenToggle;
	public int characterPointer = 0;
	public float masterVolume;
	public float musicVolume;
	public float sfxVolume;
	public float lookSensativity;
	public bool lookInverted;
	public int graphicsChosen;
	public TMP_Dropdown resolutionDropdown;
	public Resolution[] resolutions;
	public float currantTopTime;
	public string playerName = "n/a";
	public int currentResolution;
	#endregion
	private void Awake()
	{
		this.instanceManager();
		Debug.Log("GM Loaded");
		userData = SaveSystem.LoadUser();
		if (userData == null) { SaveSystem.SaveUser(this); userData = SaveSystem.LoadUser(); }
		onLevelLoad();
		levelLoaded = true;
		Application.targetFrameRate = FPSRate;
	}
	private void instanceManager()
	{
		if (instance == null)
		{
			instance = this;
			DontDestroyOnLoad(this);
		}
		else if (this != instance)
		{
			Debug.Log("Destroying extra GM");
			Destroy(this.gameObject);
		}
	}
	public void onLevelLoad()
	{

		UILoad(SceneManager.GetActiveScene().buildIndex); // menuManag.loadMainMenu();
		if (SceneManager.GetActiveScene().name == "mainMenu" || SceneManager.GetActiveScene().buildIndex == 0) { menuManag.mmLoaded = false; pauseGame(); musicSource.Stop(); return; }
		lvlLoaded = false;
	}
	public void lvlLoad()
	{
		Debug.Log("check");
		levelData = GameObject.FindGameObjectWithTag("LevelData").GetComponent<LevelData>();
		maxLap = levelData.Laps;
		startPosition = levelData.playerSpawnpoint;
		spawnPoints = levelData.aiSpawnpoints;
		checkPointList = levelData.playerCheckpointObject.GetComponent<CheckpointList>();
		aiCheckpointList = levelData.aiCheckpointObject.GetComponent<CheckpointList>();

		Instantiate(listOfCharacters.characters[userData == null ? 0 : userData.chosenVehicle], startPosition.transform.position, startPosition.transform.rotation);
		player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerMovement>();

		for (int i = 0; i < spawnPoints.Length; i++)
		{
			var instance = Instantiate(aiRacer, spawnPoints[i].transform.position, spawnPoints[i].gameObject.transform.rotation);
			instance.GetComponent<PlayerMovement>().isAIControlled = true;
		}
		defaultBoostCol = boostSlidBackground.color;
		raceActive = false;
		elapsedTime = 0f;
		countdownTime = 3f + menuManag.transitionTime;
		lvlLoaded = true;
	}
	private void Update()
	{
		if (SceneManager.GetActiveScene().name == "mainMenu" || SceneManager.GetActiveScene().buildIndex == 0 || !levelLoaded) return;
		if (!lvlLoaded) { lvlLoad(); }
		manageUI();

		if (countdownTime > 0)
		{

			countdownText.text = ((int)countdownTime).ToString();
			if (sfxCooldown <= 0) { AudioManager.instance.PlaySoundFXClip(countdownClip, transform, 0.5f, true); sfxCooldown = 1f; }
			sfxCooldown -= Time.deltaTime;
			countdownTime -= Time.deltaTime;
			return;
		}
		else if (countdownTime <= 0 && raceActive == false) { countdownText.text = ""; raceActive = true; musicSource.Play(); }
		if (paused) { menuManag.SetEffect("MusicLowpass", 240); menuManag.SetEffect("SFXLowpass", 200); } else { menuManag.SetEffect("MusicLowpass", 5000); menuManag.SetEffect("SFXLowpass", 5000); }
		manageCheckpoints();
		manageTime();
		manageEnd();

	}
	private void UILoad(float levelID)
	{
		menuManag.maiMenu.SetActive((levelID == 0) ? true : false);
		menuManag.igUI.SetActive((levelID == 0) ? false : true);
		menuManag.settingsMenu.SetActive(false);
		pauseUI.SetActive(false);
		menuManag.leaderboardDisplay.SetActive(false);
		menuManag.levelselection.SetActive(false);
		victoryUI.SetActive(false);
	}
	private void manageUI()
	{
		boostDisplay.value = player.boostValue / 10;
		playerGear.text = (!player.reverse) ? player.gearNum.ToString() : "R";
		playerSpeed.text = Mathf.Round(player.speedinKPH).ToString();
		lapTrackingDisplay.text = "Lap: " + currentLap + " / " + maxLap;
		boostSlidBackground.color = (player.boostOnCooldown) ? noBoostCol : defaultBoostCol;
	}
	private void manageEnd()
	{
		if (raceActive && currentLap < maxLap) return;

		if (!paused && currentLap >= maxLap)
		{
			ingameUI.SetActive(false);
			victoryUI.SetActive(true);
			//scoreManag.AddToList(menuManag.playerName, elapsedTime, SceneManager.GetActiveScene().buildIndex);
			//scoreManag.AddToList(menuManag.playerName,elapsedTime, SceneManager.GetActiveScene().buildIndex);
			topTime = (currantTopTime >= elapsedTime) ? currantTopTime : elapsedTime; //scoreManag.GetTopscore();
			var ts = System.TimeSpan.FromSeconds(topTime);
			topTimeDisplay.text = "Best time: " + ts.ToString("mm\\:ss\\:ff");
			ts = System.TimeSpan.FromSeconds(elapsedTime);
			endTimeDisplay.text = "Current time: " + ts.ToString("mm\\:ss\\:ff");
			scoreManag.setScoreboard(scoreManag.leaderboard);
			musicSource.Stop();
			pauseGame();
		}
	}
	private void manageCheckpoints()
	{
		if (checkPointList.checkpoints.Length <= 0) return;
		if (currentLap >= maxLap)
		{
			raceActive = false;
		}
	}
	public void CheckpointHit(int checkpointNum)
	{
		recentlyHitID = checkpointNum;
		if (recentlyHitID == 0)
		{
			checkPointList.checkpoints[checkPointList.checkpoints.Length - 1].GetComponent<CheckpointCollision>().renableCheckpoint();
			return;
		}
		if (recentlyHitID - 1 >= 0)
		{
			if (recentlyHitID == checkPointList.checkpoints.Length - 1 && checkPointList.checkpoints[recentlyHitID - 1].GetComponent<CheckpointCollision>().alrdyCheckpointHit)
			{
				if (currentLap + 1 <= maxLap)
				{
					currentLap += 1;
				}
			}
			checkPointList.checkpoints[recentlyHitID - 1].GetComponent<CheckpointCollision>().renableCheckpoint();
		}



	}

	private void manageTime()
	{
		if (!raceActive) return;
		elapsedTime += Time.deltaTime;
		var ts = System.TimeSpan.FromSeconds(elapsedTime);
		displayTimer.text = ts.ToString("mm\\:ss\\:ff");
	}
	public void returnToMenu()
	{
		Time.timeScale = 1.0f;
		SaveSystem.SaveUser(this);

		StartCoroutine(LoadLevel(0, menuManag.transitionAnimator, menuManag.transitionTime));
	}
	public void CallLevelLoad(int levelIndex, Animator chosenTransition, float transitionTime)
	{
		StartCoroutine(LoadLevel(levelIndex, chosenTransition, transitionTime));
	}
	public IEnumerator LoadLevel(int levelIndex, Animator chosenTransition, float transitionTime)
	{
		chosenTransition.SetTrigger("Start");
		yield return new WaitForSeconds(transitionTime);
		levelLoaded = false;
		var op = SceneManager.LoadSceneAsync(levelIndex);
		while (!op.isDone) yield return null;
		chosenTransition.SetTrigger("Restart");
		var scene = SceneManager.GetSceneByBuildIndex(buildIndex: 1);
		Debug.Log($"First additive scene loaded: {scene.isLoaded}");
		levelLoaded = true; //lvlLoaded = false;
		onLevelLoad();

	}
	public void pauseGame()
	{

		if ((SceneManager.GetActiveScene().name == "mainMenu" || SceneManager.GetActiveScene().buildIndex == 0)) { Time.timeScale = 1.0f; paused = false; return; } //Makes sure game is normal in mainmenu
		paused = !paused;
		if (raceActive)
		{
			pauseUI.SetActive(paused);
		}
		if (paused == false && (menuManag.settingsMenu.activeSelf == true)) { menuManag.settings(); }
		Time.timeScale = paused ? 0.0f : 1.0f;

	}
}
