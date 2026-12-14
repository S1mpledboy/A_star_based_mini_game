using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMovemtn : MonoBehaviour
{
    public float moveSpeed = 10f; 
   
    void Update()
    {

        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical"); 

        MoveCamera(horizontal, vertical);
    }
    void MoveCamera(float horizontalMove, float verticalMove)
    {
        if (horizontalMove == 0 && verticalMove == 0) return; 
        float tempSpeed = moveSpeed;
        if (Input.GetKey(KeyCode.LeftShift))
        {
            tempSpeed = tempSpeed*2;
        }
        Vector3 movement = new Vector3(horizontalMove, verticalMove, 0) * tempSpeed * Time.deltaTime;
        transform.Translate(movement, Space.World);
        CalmpCameraMovement();
    }
    void CalmpCameraMovement()
    {
        Vector3 calmpedPosition = new Vector3(Mathf.Clamp(transform.position.x, Camera.main.orthographicSize+6f,
                                                         (MapGenerator.Width-0.5f) - Camera.main.orthographicSize),
                                              Mathf.Clamp(transform.position.y, Camera.main.orthographicSize,
                                                         MapGenerator.Heigth - Camera.main.orthographicSize),
                                              transform.position.z
                                              );
        transform.position = calmpedPosition;
    }
}
