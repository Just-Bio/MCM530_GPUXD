using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckpointCollision : MonoBehaviour
{
	private GameManager gameManager;
	private LineRenderer lineRend;
	public bool alrdyCheckpointHit = false;
	public int checkpointID;
	public GameObject playerGuide;
	public AudioClip checkpointClip;
	private float maxSize = 7f, minSize = 5.5f;
	private bool sizeSwitch;
	public bool aiGuide;
	private void Awake()
	{
		gameManager = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManager>();
		lineRend = this.GetComponentInChildren<LineRenderer>();
		lineRend.startWidth = lineRend.endWidth = maxSize + 1;
		//checkpointID = this.GetComponentInParent<CheckpointList>().
		if (aiGuide) { playerGuide.SetActive(false); }

	}
	private void Update()
	{
		if (aiGuide) { return; }
		playerGuide.SetActive(!alrdyCheckpointHit);
		if (!alrdyCheckpointHit)
		{
			if (lineRend.startWidth >= maxSize) sizeSwitch = true;
			if (lineRend.startWidth <= minSize) sizeSwitch = false;
			lineRend.startWidth = lineRend.endWidth = (sizeSwitch) ? lineRend.startWidth - Time.deltaTime : lineRend.startWidth + Time.deltaTime;
		}
	}
	private void OnTriggerEnter(Collider collision)
	{
		if (collision != null)
		{
			if (collision.gameObject.CompareTag("Player") && !aiGuide)
			{

				if (!alrdyCheckpointHit)
				{
					gameManager.CheckpointHit(checkpointID);
					alrdyCheckpointHit = true;
					AudioManager.instance.PlaySoundFXClip(checkpointClip, transform, 0.5f, false);
				}
			}
			if (collision.gameObject.CompareTag("AI"))
			{
				collision.gameObject.GetComponentInParent<PlayerMovement>().aiTarget = checkpointID + 1;
			}
		}
	}
	public void renableCheckpoint()
	{
		alrdyCheckpointHit = false;
	}
}
