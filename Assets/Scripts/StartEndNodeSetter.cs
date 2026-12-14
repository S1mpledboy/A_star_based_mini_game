using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartEndNodeSetter : MonoBehaviour
{

    private void OnMouseDown()
    {
        MouseHandler.SetStartEndNode((int)transform.position.x , (int)transform.position.y);
    }
    

}
