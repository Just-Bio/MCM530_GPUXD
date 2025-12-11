using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraManage : MonoBehaviour
{
    [SerializeField] private GameObject followTarget;
    private Camera playerCamera;

	private void Awake()
	{
		playerCamera = Camera.main;
	}




}
