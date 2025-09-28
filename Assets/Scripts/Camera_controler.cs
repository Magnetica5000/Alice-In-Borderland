using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Camera_controler : MonoBehaviour
{
    public GameObject TargetPlayer;
    public GameObject MainCamera;
    void Update()
    {
        MainCamera.transform.LookAt(TargetPlayer.transform);

    }
}
