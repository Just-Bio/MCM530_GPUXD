using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AIDriver : MonoBehaviour
{
	//private Transform targetPositionTransform;
	private PlayerMovement aiController;
	private Vector3 targetPositon;
	private Vector3 raycastChecks;
	public Vector2 moveAmount;
	public float easeDistance = 1f;
	public float avoidDistance = 5f;
	public bool isStuck;
	public bool fixedSteer;
	public LayerMask layerMask;

	private void Awake()
	{
		aiController = GetComponent<PlayerMovement>();
		layerMask = aiController.layerMask;
	}

	private void Update()
	{
		//collisionAvoid();
		generalDrive();
	}
	private void collisionAvoid()
	{
		RaycastHit hit;
		raycastChecks.x = (Physics.Raycast(transform.position, (transform.forward - transform.right).normalized, out hit, avoidDistance, layerMask, QueryTriggerInteraction.Ignore)) ? 1 : 0; // Left check
		raycastChecks.y = (Physics.Raycast(transform.position, transform.forward, out hit, avoidDistance, layerMask, QueryTriggerInteraction.Ignore)) ? 1 : 0;
		raycastChecks.z = (Physics.Raycast(transform.position, (transform.forward + transform.right).normalized, out hit, avoidDistance, layerMask, QueryTriggerInteraction.Ignore)) ? 1 : 0; // Right check
		Debug.DrawRay(transform.position, (transform.forward - transform.right).normalized * avoidDistance, Color.blue, 1f);
		Debug.DrawRay(transform.position, transform.forward * avoidDistance, Color.green, 1f);
		Debug.DrawRay(transform.position, (transform.forward + transform.right).normalized * avoidDistance, Color.red, 1f);
		if (raycastChecks.x > 0)
		{
			moveAmount.x = 1f;
			fixedSteer = false;
		}
		if (raycastChecks.z > 0)
		{
			moveAmount.x = -1f;
			fixedSteer = false;
		}
		if (raycastChecks.x == raycastChecks.z)
		{
			moveAmount.x = 0f;
			fixedSteer = true;
		}
		//Debug.Log(raycastChecks);
	}
	private void generalDrive()
	{

		float distanceToTarget = Vector3.Distance(transform.position, targetPositon);

		if (distanceToTarget > easeDistance)
		{

			Vector3 directionToTargetPositon = (targetPositon - transform.position).normalized;
			float dot = Vector3.Dot(transform.forward, directionToTargetPositon);
			if (raycastChecks.y > 0) { moveAmount.y = -1f; } else { moveAmount.y = (dot > 0) ? 1f : -1f; }

			//if (fixedSteer)
			//{
				float angleToDir = Vector3.SignedAngle(transform.forward, directionToTargetPositon, Vector3.up);
				moveAmount.x = (angleToDir > 0) ? -1f : 1f;
				if (angleToDir == 0 || (angleToDir < 10 && angleToDir > -10)) { moveAmount.x = 0; }
			//}
		}
		else
		{
			moveAmount = Vector2.zero;
		}
	}

	public void SetTargetPosition(Vector3 targetPos)
	{
		targetPositon = targetPos;
	}
}
