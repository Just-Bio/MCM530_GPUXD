using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
	//[HideInInspector] public float vertical;
	//[HideInInspector] public float horizontal;
	public Vector2 moveAmount;
	[HideInInspector] public bool brake;
	[HideInInspector] public bool boostOn;
	[HideInInspector] public bool mouse1;
	[HideInInspector] public bool restartPlayer;
	private bool pausePressed;
	public Vector2 mouse_Raw;
	public bool inverted;
	public Vector2 rightStick;
	public PlayerControls controls;
	public GameManager gameManager;
	private void Awake()
	{
		controls =  new PlayerControls(); 
		gameManager = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManager>();
	}
	private void Update()
	{
		if (gameManager.paused) return;

		mouseManage();


	}
	private void mouseManage()
	{
		mouse_Raw = Mouse.current.delta.ReadValue() * Time.smoothDeltaTime;
		if (Gamepad.current != null) 
		{ 
			rightStick = Gamepad.current.rightStick.ReadValue(); 
			mouse_Raw = rightStick; 
		}
		if(mouse_Raw.magnitude < 0.1f) mouse_Raw = new Vector2(0,0);

	}
	public void OnRestart(InputAction.CallbackContext context)
	{
		restartPlayer = context.action.IsPressed();
	}
	public void OnMovement(InputAction.CallbackContext context)
	{
		moveAmount = context.ReadValue<Vector2>();
	}
	public void OnBrake(InputAction.CallbackContext context)
	{
		brake = context.action.IsPressed();
	}
	public void OnBoost(InputAction.CallbackContext context)
	{
		boostOn = context.action.IsPressed();
	}
	public void OnRotateCam(InputAction.CallbackContext context)
	{
		mouse1 = context.action.IsPressed();
	}
	public void OnPause(InputAction.CallbackContext context)
	{
		if (context.performed && !pausePressed)
		{
			pausePressed = true;
			gameManager.pauseGame();
		}
		if (context.canceled && pausePressed)
		{
			pausePressed = false;
		}
	}

}
