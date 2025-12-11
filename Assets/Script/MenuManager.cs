using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class MenuManager : MonoBehaviour
{
	public GameManager gameManager;

	public GameObject toRotate;
	public float rotationSpeed;


	public Color disabledCol;
	public Color defaultCol;
	public Button lButton;
	public Button rButton;
	public bool inSettings = false;
	public GameObject settingsMenu;
	public GameObject maiMenu;
	public GameObject igUI;
	public GameObject levelselection;
	public AudioMixer audioMixer;
	public AudioClip buttonClip;
	public TMP_Text nameDisplay;

	public TMP_Text vehicleName;

	public ScoreManager scoreManag;
	public bool mmLoaded;
	public Animator transitionAnimator;
	public GameObject leaderboardDisplay;
	public bool inTimeboard;
	public bool inLevelSelect = false;
	public float transitionTime;


	private void Awake()
	{
		Debug.Log("MM Loaded");

		////if (instance == null)
		////{
		////	instance = this;
		////}

		//if (leaderboard == null) { scoreManag.setScoreboard(leaderboard); leaderboard = SaveSystem.LoadLeaderboard(); }
		gameManager = GetComponent<GameManager>();
		formatResolutions();
		loadData();
		//scoreManag.instanciatedRaceTimes = leaderboardData.instanciatedRaceTimes;
		//if (SceneManager.GetActiveScene().name == "mainMenu" || SceneManager.GetActiveScene().buildIndex == 0)
		//      {
		//          //PlayerPrefs.SetInt("pointer", characterPointer);
		//          loadMainMenu();
		//}
	}
	public void loadMainMenu()
	{
		toRotate = GameObject.Find("turnTable");
		gameManager.characterPointer = gameManager.userData.chosenVehicle; //PlayerPrefs.GetInt("pointer");
		GameObject childObject = Instantiate(gameManager.listOfCharacters.characters[gameManager.characterPointer], toRotate.transform.position, toRotate.transform.rotation) as GameObject;
		childObject.transform.parent = toRotate.transform;
		mmLoaded = true;
	}
	private void loadData()
	{
		if (gameManager.userData != null)
		{
			gameManager.lookSensativity = gameManager.userData.lookSensativity;
			SetSensativity(gameManager.lookSensativity);
			gameManager.currentResolution = gameManager.userData.currentResolution;
			SetResolution(gameManager.currentResolution);
			gameManager.graphicsChosen = gameManager.userData.graphicsChosen;
			SetGraphicsQual(gameManager.graphicsChosen);
			gameManager.masterVolume = gameManager.userData.masterVolume;
			SetMasterVolume(gameManager.masterVolume);
			gameManager.sfxVolume = gameManager.userData.sfxVolume;
			SetSFXVolume(gameManager.sfxVolume);
			gameManager.musicVolume = gameManager.userData.musicVolume;
			SetMusicVolume(gameManager.musicVolume);
			gameManager.lookInverted = gameManager.userData.lookInverted;
			SetInverted(gameManager.lookInverted);
			gameManager.fullscreenToggle = gameManager.userData.fullscreenToggle;
			SetFullscreen(gameManager.fullscreenToggle);

		}
	}
	private void FixedUpdate()
	{
		if (SceneManager.GetActiveScene().name == "mainMenu" || SceneManager.GetActiveScene().buildIndex == 0)
		{
			if (gameManager.levelLoaded)
			{
				if (!mmLoaded) { loadMainMenu(); }
				vehicleName.text = gameManager.listOfCharacters.characters[gameManager.characterPointer].GetComponent<PlayerMovement>().vehicleName;
				toRotate.transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);
				rButton.image.color = (gameManager.characterPointer < gameManager.listOfCharacters.characters.Length - 1) ? defaultCol : disabledCol;
				lButton.image.color = (gameManager.characterPointer > 0) ? defaultCol : disabledCol;
			}
			else
			{ return; }
		}

	}
	private void formatResolutions()
	{
		gameManager.resolutions = Screen.resolutions;
		gameManager.resolutionDropdown.ClearOptions();
		List<string> resolutionOptions = new List<string>();
		gameManager.currentResolution = 0;
		for (int i = 0; i < gameManager.resolutions.Length; i++)
		{
			string option = gameManager.resolutions[i].width + " x " + gameManager.resolutions[i].height;
			resolutionOptions.Add(option);
			if (gameManager.resolutions[i].width == Screen.currentResolution.width && gameManager.resolutions[i].height == Screen.currentResolution.height)
			{
				gameManager.currentResolution = i;
			}
		}
		gameManager.resolutionDropdown.AddOptions(resolutionOptions);
		gameManager.resolutionDropdown.value = gameManager.currentResolution;
		gameManager.resolutionDropdown.RefreshShownValue();
	}
	#region OnUIButtonPresses
	public void OpenLink()
	{
		Application.OpenURL("https://forms.gle/nqq5HqZtJqmmnSuRA");
	}
	public void OnSetName(string playerInput)
	{
		nameDisplay.text = playerInput;
	}
	public void SetMasterVolume(float volume)
	{
		audioMixer.SetFloat("MasterVolume", Mathf.Log10(volume) * 20f);
	}
	public void SetMusicVolume(float volume)
	{
		audioMixer.SetFloat("MusicVolume", Mathf.Log10(volume) * 20f);
	}
	public void SetSFXVolume(float volume)
	{
		audioMixer.SetFloat("uiSFXVolume", Mathf.Log10(volume) * 20f);
		audioMixer.SetFloat("SFXVolume", Mathf.Log10(volume) * 20f);
	}
	public void SetEffect(string effectname, float amount)
	{
		audioMixer.SetFloat(effectname, amount);
	}
	public void SetGraphicsQual(int qualIndex)
	{
		gameManager.graphicsChosen = qualIndex;

		QualitySettings.SetQualityLevel(qualIndex);
	}
	public void SetFullscreen(bool isFullscreen)
	{
		Screen.fullScreen = isFullscreen;
	}
	public void SetResolution(int resolutionIndex)
	{
		Resolution resolution = gameManager.resolutions[resolutionIndex];
		Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
	}
	public void SetSensativity(float sensativity)
	{
		gameManager.lookSensativity = sensativity;
	}
	public void SetInverted(bool inverted)
	{
		gameManager.lookInverted = inverted;
	}
	public void playButtonSFX()
	{
		AudioManager.instance.PlaySoundFXClip(buttonClip, transform, 0.5f, true);
	}
	public void rightButton()
	{
		if (gameManager.characterPointer < gameManager.listOfCharacters.characters.Length - 1)
		{
			Destroy(GameObject.FindGameObjectWithTag("Player"));
			gameManager.characterPointer++;
			// PlayerPrefs.SetInt("pointer", characterPointer);
			GameObject childObject = Instantiate(gameManager.listOfCharacters.characters[gameManager.characterPointer], toRotate.transform.position, toRotate.transform.rotation) as GameObject;
			childObject.transform.parent = toRotate.transform;
		}
	}

	public void leftButton()
	{
		if (gameManager.characterPointer > 0)
		{
			Destroy(GameObject.FindGameObjectWithTag("Player"));
			gameManager.characterPointer--;
			//  PlayerPrefs.SetInt("pointer", characterPointer);
			GameObject childObject = Instantiate(gameManager.listOfCharacters.characters[gameManager.characterPointer], toRotate.transform.position, toRotate.transform.rotation) as GameObject;
			childObject.transform.parent = toRotate.transform;
		}
	}
	public void closeButton()
	{
		// if (UnityEditor.EditorApplication.isPlaying) { UnityEditor.EditorApplication.isPlaying = false;}
		SaveSystem.SaveUser(gameManager);
		Application.Quit();
	}
	public void showLevelSelect()
	{
		inLevelSelect = !inLevelSelect;

		levelselection.SetActive(inLevelSelect ? true : false);
		maiMenu.SetActive(inLevelSelect ? false : true);
	}
	public void startGameButton(string buttonLetter)
	{
		SaveSystem.SaveUser(gameManager);
		//  SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
		gameManager.CallLevelLoad(int.Parse(buttonLetter), transitionAnimator, transitionTime);
		inLevelSelect = false;
	}
	public void restartLevel()
	{
		gameManager.CallLevelLoad(SceneManager.GetActiveScene().buildIndex, transitionAnimator, transitionTime);
	}

	public void timeboard()
	{
		inTimeboard = !inTimeboard;
		if (SceneManager.GetActiveScene().name == "mainMenu" || SceneManager.GetActiveScene().buildIndex == 0)
		{
			maiMenu.SetActive(inTimeboard ? false : true);
		}
		else
		{
			igUI.SetActive(inTimeboard ? false : true);
		}
		if (inTimeboard == true) { scoreManag.FillDisplayList(); }
		leaderboardDisplay.SetActive(inTimeboard ? true : false);
	}
	public void settings()
	{
		inSettings = !inSettings;
		if (SceneManager.GetActiveScene().name == "mainMenu" || SceneManager.GetActiveScene().buildIndex == 0)
		{
			maiMenu.SetActive(inSettings ? false : true);
		}
		else
		{
			igUI.SetActive(inSettings ? false : true);
		}
		settingsMenu.SetActive(inSettings ? true : false);
		if (!inSettings) {}
	}
	#endregion
}
