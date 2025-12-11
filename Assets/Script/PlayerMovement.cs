using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
public class PlayerMovement : MonoBehaviour
{
	private float MouseY_Raw;
	private float MouseX_Raw;
	private float RawVertical, RawHorizontal;
	private CharacterEffects charEffects;
	#region Player Settings
	[Header("Player Settings"), SerializeField]
	public float lookSensativity = 1f;
	public bool verticalInvert, horizontalInvert;
	#endregion
	public Vector3 playerMove;
	public bool rotateCam;
	public bool isHumanoid, isAIControlled;

	private Quaternion targetRotation;
	public Rigidbody MyRigid;
	private GameObject centerOfMass;
	private Animator charAnimator;
	private CapsuleCollider humanoidCollider;
	private InputManager inputManag;
	private AIDriver aiInputManag;
	private GameManager gameManager;
	private CheckpointList checkpointLists;
	[SerializeField] private WheelCollider[] wheelColliders;
	[SerializeField] private GameObject[] wheelMeshes;
	public LayerMask layerMask;
	#region Camera Control
	[Header("Camera Values"), SerializeField]
	public GameObject CamAttachment;
	private float RotX;
	public float TurnSpeed;
	public float RotAngle;
	public float timeToReset;
	public float speedToReset;
	public float boostFOV, baseFOV;
	private Transform defaultCamera;
	#endregion
	#region Boost Control
	[Header("Boost Values"), SerializeField]
	public float boostValue;
	public float boostCooldownTimer, boostRecharge, boostCamSmooth, boostForce;
	public bool boostOnCooldown = true;

	#endregion
	public float brakPower = 0, totalTirePower, engineRPM, wheelsRPM, toKiloMetres = 3.6f;
	public float radius = 5f, smoothTime;
	#region Movement
	[Header("Movement Values"), SerializeField]
	public AnimationCurve enginePower;
	public float driftFactor, maxRPM, minRPM, controlGravity, speedinKPH;

	public float[] gears;
	public float[] gearChangeSpeed;
	public int gearNum = 1;
	public float handBrakeFrictionMultiplier = 2f;
	public float runSpeed;
	#endregion
	public bool reverse = false;
	private WheelFrictionCurve forwardFriction, sidewaysFriction;
	public int aiTarget = 0;
	public string vehicleName;
	private GameObject startPosition;
	void Start()
	{
		if (SceneManager.GetActiveScene().name == "mainMenu")
		{
			CamAttachment.SetActive(false);
			return;
		}
		if (this.CompareTag("AI")) { isAIControlled = true; }
		gameManager = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManager>();
		if (isAIControlled) { checkpointLists = gameManager.aiCheckpointList; }
		else
		{
			checkpointLists = gameManager.checkPointList;
		}
		MyRigid = GetComponent<Rigidbody>();
		if (isAIControlled) { aiInputManag = gameObject.AddComponent<AIDriver>(); this.GetComponent<InputManager>().enabled = false; }
		else { defaultCamera = Camera.main.transform; inputManag = GetComponent<InputManager>(); }
		
		charEffects = GetComponent<CharacterEffects>();
		if (!isHumanoid)
		{
			centerOfMass = gameObject.transform.Find("mass").gameObject;
			MyRigid.centerOfMass = centerOfMass.transform.localPosition;
		}
		else
		{
			charAnimator = GetComponentInChildren<Animator>();
			humanoidCollider = GetComponent<CapsuleCollider>();

		}
		startPosition = gameManager.startPosition;

	}
	void FixedUpdate()
	{
		if (SceneManager.GetActiveScene().name == "mainMenu") { return; }
		if (gameManager.raceActive == false) { return; }

		if (isAIControlled) { HandleAI(); } else { HandleInput(); }
		Gravity();
		if (!isHumanoid)
		{
			vMovement();
			animateWheels();
			manageFriction();
		}
		else
		{
			pMovement();
			CharacterAnimations();
		}
		activateBoost();
		speedinKPH = MyRigid.velocity.magnitude * toKiloMetres;
		if (!isAIControlled) 
		{
			camMovement();
			camFOV();
		}
	}
	private void HandleAI()
	{
		if (aiTarget > checkpointLists.checkpoints.Length)
		{
			aiTarget = aiTarget - (gameManager.currentLap * checkpointLists.checkpoints.Length);
		}
		Vector3 inputPos = checkpointLists.checkpoints[aiTarget].transform.position;
		aiInputManag.SetTargetPosition(inputPos);
		RawVertical = aiInputManag.moveAmount.y;
		RawHorizontal = aiInputManag.moveAmount.x;
		if (aiInputManag.isStuck) 
		{
			transform.position = checkpointLists.checkpoints[aiTarget-1].transform.position;
			transform.rotation = checkpointLists.checkpoints[aiTarget - 1].transform.rotation;
			aiInputManag.isStuck = false;
		}
	}
	private void HandleInput()
	{
		MouseY_Raw = (horizontalInvert) ? -inputManag.mouse_Raw.y : inputManag.mouse_Raw.y;
		MouseX_Raw = (verticalInvert) ? -inputManag.mouse_Raw.x : inputManag.mouse_Raw.x;
		RawVertical = inputManag.moveAmount.y;
		RawHorizontal = inputManag.moveAmount.x;
		rotateCam = inputManag.mouse1;
		lookSensativity = gameManager.lookSensativity;
		if (inputManag.restartPlayer) { resetPlayer(); }
	}
	#region Vehicle Exclusive
	private void vMovement()
	{
		vehiclePower();

		brakeVehicle();

		for (int i = 0; i < wheelColliders.Length; i++)
		{
			wheelColliders[i].motorTorque = totalTirePower / wheelColliders.Length;
			wheelColliders[i].brakeTorque = brakPower;
		}
		if (RawHorizontal > 0)
		{
			wheelColliders[0].steerAngle = Mathf.Rad2Deg * Mathf.Atan(2.55f / (radius + (1.5f / 2))) * RawHorizontal;
			wheelColliders[1].steerAngle = Mathf.Rad2Deg * Mathf.Atan(2.55f / (radius - (1.5f / 2))) * RawHorizontal;

		}
		else if (RawHorizontal < 0)
		{
			wheelColliders[0].steerAngle = Mathf.Rad2Deg * Mathf.Atan(2.55f / (radius - (1.5f / 2))) * RawHorizontal;
			wheelColliders[1].steerAngle = Mathf.Rad2Deg * Mathf.Atan(2.55f / (radius + (1.5f / 2))) * RawHorizontal;
		}
		else
		{
			wheelColliders[0].steerAngle = 0;
			wheelColliders[1].steerAngle = 0;
		}
	}
	private void animateWheels()
	{
		Vector3 wheelPosition = Vector3.zero;
		Quaternion wheelRotation = Quaternion.identity;

		for (int i = 0; i < wheelColliders.Length; i++)
		{
			wheelColliders[i].GetWorldPose(out wheelPosition, out wheelRotation);
			wheelMeshes[i].transform.position = wheelPosition;
			wheelMeshes[i].transform.rotation = wheelRotation;
		}
	}

	#endregion

	private void Gravity()
	{
		if (!isHumanoid) { MyRigid.AddForce(-transform.up * controlGravity * MyRigid.velocity.magnitude); }
		else { MyRigid.AddForce(-transform.up * controlGravity * MyRigid.mass); }
	}
	private void resetPlayer()
	{
		for (int i = 0; i < checkpointLists.checkpoints.Length; i++)
		{
			if (checkpointLists.checkpoints[i].GetComponent<CheckpointCollision>().alrdyCheckpointHit)
			{
				transform.position = checkpointLists.checkpoints[i].transform.position;
				transform.rotation = checkpointLists.checkpoints[i].transform.rotation;
				MyRigid.velocity = Vector3.zero;
			}
			else 
			{
				transform.position = startPosition.transform.position;
				transform.rotation = startPosition.transform.rotation;
				MyRigid.velocity = Vector3.zero;
			}
		}

	}
	private void vehiclePower()
	{
		float sum = 0;
		int R = 0;

		for (int i = 0; i < wheelColliders.Length; i++)
		{
			sum += wheelColliders[i].rpm;
			R++;
		}
		wheelsRPM = (R != 0) ? sum / R : 0;

		if (wheelsRPM <= -0.1 && !reverse)
		{
			reverse = true;
		}
		else if (wheelsRPM > 0 && reverse)
		{
			reverse = false;
		}
		MyRigid.drag = (RawVertical != 0) ? 0.1f : 0.005f;



		float velocity = 0.0f;
		if (engineRPM >= maxRPM)
		{
			engineRPM = Mathf.SmoothDamp(engineRPM, maxRPM - 500, ref velocity, smoothTime);
		}
		else
		{
			engineRPM = Mathf.SmoothDamp(engineRPM, (Mathf.Abs(wheelsRPM) * toKiloMetres * (gears[gearNum])), ref velocity, smoothTime);//1000 +
		}
		if (engineRPM >= maxRPM + 1000) engineRPM = maxRPM + 1000; // clamp at max
		totalTirePower = toKiloMetres * enginePower.Evaluate(engineRPM) * (RawVertical);
		if (isAIControlled) { totalTirePower = totalTirePower * 2; }
		shifter();
	}
	public void humanoidPower()
	{
		float sum = 0;
		//int R = 0;
		sum += (totalTirePower - brakPower);
		wheelsRPM = sum / runSpeed; //
		wheelsRPM = Mathf.Clamp(wheelsRPM, -10, 10000);
		if (wheelsRPM <= -0.1 && !reverse)
		{
			reverse = true;
		}
		else if (wheelsRPM > 0 && reverse)
		{
			reverse = false;
		}
		MyRigid.drag = (RawVertical != 0) ? 0.1f : 1f;
		float velocity = 0.0f;
		if (engineRPM >= maxRPM)
		{
			engineRPM = Mathf.SmoothDamp(engineRPM, maxRPM - 500, ref velocity, smoothTime);
		}
		else
		{
			engineRPM = Mathf.SmoothDamp(engineRPM, (Mathf.Abs(wheelsRPM) * toKiloMetres * (gears[gearNum])), ref velocity, smoothTime);//1000 +
		}
		if (engineRPM >= maxRPM + 1000) engineRPM = maxRPM + 1000; // clamp at max
		totalTirePower = toKiloMetres * enginePower.Evaluate(engineRPM) * (RawVertical);

		shifter();
	}
	private bool checkGears()
	{
		if (speedinKPH >= gearChangeSpeed[gearNum]) return true;
		else return false;
	}
	private bool isGrounded()
	{
		if (!isHumanoid)
		{
			for (int i = 0; i < wheelColliders.Length; i++)
			{
				if (!wheelColliders[i].isGrounded)
				{
					return false;
				}
			}
		}
		else
		{
			float maxDistance = Mathf.Max(MyRigid.centerOfMass.y, 0) + (MyRigid.sleepThreshold * Time.deltaTime);
			Vector3 point1 = transform.position + humanoidCollider.center + Vector3.up * -humanoidCollider.height * 0.5F;
			RaycastHit hit;
			if (Physics.SphereCast(point1, humanoidCollider.radius, -MyRigid.transform.up, out hit, maxDistance, layerMask, QueryTriggerInteraction.Ignore))
			{
				return false;
			}
		}
		return true;

	}
	private void shifter()
	{
		if (!isGrounded()) return;
		//automatic
		if (engineRPM > maxRPM && gearNum < gears.Length - 1 && !reverse && checkGears())
		{
			gearNum++;
			//if (gameObject.tag != "AI") manager.changeGear();
			return;
		}
		if (engineRPM < minRPM && gearNum > 0)
		{
			gearNum--;
			//if (gameObject.tag != "AI") manager.changeGear();
		}


	}
	public void activateBoost()
	{
		if (isAIControlled) { return; }

		if ((!inputManag.boostOn && boostValue <= 10))
		{
			boostValue += boostRecharge * Time.deltaTime;
		}
		if (boostCooldownTimer <= 0)
		{
			boostOnCooldown = false;
		}
		else
		{
			boostCooldownTimer -= Time.deltaTime;
		}
		if (inputManag.boostOn && !reverse && brakPower == 0)
		{

			if (boostValue <= 0.1) { boostOnCooldown = true; boostCooldownTimer = 3; }

			if (boostCooldownTimer <= 0)
			{
				charEffects.toggleBoostEmitter(true);
				boostValue -= (boostValue <= 0) ? 0 : Time.deltaTime;
				MyRigid.AddForce(transform.forward * boostForce);
			}
			else charEffects.toggleBoostEmitter(false);
		}
		else charEffects.toggleBoostEmitter(false);

	}
	private void brakeVehicle()
	{

		if (RawVertical < 0) //Back input
		{
			if (wheelsRPM <= -10 || totalTirePower <= -1) { brakPower = (speedinKPH >= 20) ? 500 : 0; } //Player actively trying to reverse
			else { brakPower = (speedinKPH >= 10) ? 500 : 0; }
		}
		else if (RawVertical == 0 && (speedinKPH <= 10 || speedinKPH >= -10)) //0 input
		{
			brakPower = 10;
		}
		else
		{
			brakPower = 0;
		}


	}
	private void manageFriction()
	{
		//tine it takes to go from normal drive to drift 
		float driftSmoothFactor = 0.7f * Time.deltaTime;
		if (isAIControlled) { return; }
		if (inputManag.brake)
		{
			sidewaysFriction = wheelColliders[0].sidewaysFriction;
			forwardFriction = wheelColliders[0].forwardFriction;

			float velocity = 0;
			sidewaysFriction.extremumValue = sidewaysFriction.asymptoteValue = forwardFriction.extremumValue = forwardFriction.asymptoteValue =
				Mathf.SmoothDamp(forwardFriction.asymptoteValue, driftFactor * handBrakeFrictionMultiplier, ref velocity, driftSmoothFactor);

			for (int i = 0; i < wheelColliders.Length; i++)
			{
				wheelColliders[i].sidewaysFriction = sidewaysFriction;
				wheelColliders[i].forwardFriction = forwardFriction;
			}

			sidewaysFriction.extremumValue = sidewaysFriction.asymptoteValue = forwardFriction.extremumValue = forwardFriction.asymptoteValue = 1.1f;
			//extra grip for the front wheels
			for (int i = 0; i < 2; i++)
			{
				wheelColliders[i].sidewaysFriction = sidewaysFriction;
				wheelColliders[i].forwardFriction = forwardFriction;
			}
			if (RawHorizontal != 0) MyRigid.AddForce(-transform.forward * (speedinKPH / 400) * 10000);//
		}
		//executed when handbrake is being held
		else
		{

			forwardFriction = wheelColliders[0].forwardFriction;
			sidewaysFriction = wheelColliders[0].sidewaysFriction;

			forwardFriction.extremumValue = forwardFriction.asymptoteValue = sidewaysFriction.extremumValue = sidewaysFriction.asymptoteValue =
				((speedinKPH * handBrakeFrictionMultiplier) / 300) + 1;

			for (int i = 0; i < wheelColliders.Length; i++)
			{
				wheelColliders[i].forwardFriction = forwardFriction;
				wheelColliders[i].sidewaysFriction = sidewaysFriction;

			}
		}

		//checks the amount of slip to control the drift
		for (int i = 2; i < wheelColliders.Length; i++)
		{

			WheelHit wheelHit;

			wheelColliders[i].GetGroundHit(out wheelHit);
			//smoke
			if (wheelHit.sidewaysSlip >= 0.3f || wheelHit.sidewaysSlip <= -0.3f || wheelHit.forwardSlip >= .3f || wheelHit.forwardSlip <= -0.3f)
				charEffects.activateSmoke(true);
			else
				charEffects.activateSmoke(false);


			if (wheelHit.sidewaysSlip < 0) driftFactor = (1 + -RawHorizontal) * Mathf.Abs(wheelHit.sidewaysSlip);

			if (wheelHit.sidewaysSlip > 0) driftFactor = (1 + RawHorizontal) * Mathf.Abs(wheelHit.sidewaysSlip);
		}

	}
	private void CharacterAnimations()
	{
		charAnimator.SetFloat("horzi", RawHorizontal);
		charAnimator.SetFloat("vert", RawVertical);
		charAnimator.SetFloat("moveSpeed", Mathf.Max(Mathf.Abs(RawHorizontal), Mathf.Abs(RawVertical)));
	}
	public float speedLimiter;
	public float ForceScale;
	private void pMovement()
	{
		transform.rotation = transform.rotation * Quaternion.Euler(0, RawHorizontal, 0);

		//ValetMovemet();
		playerMove = Vector3.zero;
		humanoidPower();
		brakeVehicle();
		playerMove += transform.forward * totalTirePower;
		//MyRigid.velocity = playerMove;
		//MyRigid.AddForce(playerMove* forcePlus, ForceMode.Impulse);

		MyRigid.AddForce(Vector3.Scale(playerMove, new Vector3(ForceScale, 0, ForceScale)), ForceMode.Impulse);
		MyRigid.velocity = Vector3.ClampMagnitude(MyRigid.velocity, speedLimiter);

	}
	private void camMovement()
	{
		targetRotation = transform.rotation;
		//defaultCamera.transform.position = Vector3.Lerp(defaultCamera.transform.position, cameraConst.transform.position, Time.deltaTime * camFollowSpeed);
		if (rotateCam)
		{
			//Rotation of camera according to Mouse
			RotX += MouseY_Raw * (TurnSpeed * lookSensativity);
			RotX = Mathf.Clamp(RotX, -14.5f, RotAngle);
			Quaternion localRot = Quaternion.Euler(RotX, CamAttachment.transform.eulerAngles.y, 0f);
			CamAttachment.transform.rotation = localRot;


			CamAttachment.transform.Rotate(new Vector3(0, (MouseX_Raw * (TurnSpeed *  lookSensativity)), 0), Space.Self);
			timeToReset = 0;
		}
		else
		{
			//Rotate camera back to default
			RotX = 0;
			if (CamAttachment.transform.rotation != targetRotation && timeToReset <= 1)
			{
				CamAttachment.transform.rotation = Quaternion.Lerp(CamAttachment.transform.rotation, targetRotation, timeToReset);
				timeToReset += speedToReset * Time.deltaTime;
			}
			else
			{
				//float speed;
				//speed = speedinKPH / smoothTime;
				//defaultCamera.transform.position = Vector3.Lerp(defaultCamera.transform.position, CamAttachment.transform.localPosition, Time.deltaTime * speed);
			}

		}
	}
	private void camFOV()
	{
		if (inputManag.boostOn && !reverse && boostCooldownTimer <= 0 && brakPower == 0)
		{
			Camera.main.fieldOfView = Mathf.Lerp(Camera.main.fieldOfView, boostFOV, Time.deltaTime * boostCamSmooth);
		}
		else
		{
			Camera.main.fieldOfView = Mathf.Lerp(Camera.main.fieldOfView, baseFOV, Time.deltaTime * boostCamSmooth);
		}
	}
}
