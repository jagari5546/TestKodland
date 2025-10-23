using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    [SerializeField] float mouseSense;
    [SerializeField] Transform player, playerArms;

    float xAxisClamp = 0;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        float rotateX = Input.GetAxisRaw("Mouse X") * mouseSense;
        float rotateY = Input.GetAxisRaw("Mouse Y") * mouseSense;

        //xAxisClamp -= rotateY;

        Vector3 rotPlayerArms = playerArms.localRotation.eulerAngles;
        Vector3 rotPlayer = player.localRotation.eulerAngles;

        rotPlayerArms.x -= rotateY;
        rotPlayerArms.z = 0;
        rotPlayer.y += rotateX;

        if (xAxisClamp > 90)
        {
            xAxisClamp = 90;
            rotPlayerArms.x = 90;
        }
        else if (xAxisClamp < -90)
        {
            xAxisClamp = -90;
            rotPlayerArms.x = 270;
        }

        playerArms.localRotation = Quaternion.Euler(rotPlayerArms);
        player.localRotation = Quaternion.Euler(rotPlayer);
    }
}
