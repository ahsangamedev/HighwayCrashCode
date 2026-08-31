using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CAmeraMovement : MonoBehaviour
{
    [SerializeField] Transform playerCarTransform;
    [SerializeField] float offset = -5f;



    // Start is called before the first frame update
    void Start()
    {
        
    }


    public void SetTransform(Transform transform)
    {

        playerCarTransform = transform;

    }

    // Update is called once per frame
    void LateUpdate()
    {
        if(playerCarTransform == null)
        {
            return;
        }

        Vector3 camereaPos = transform.position;

        camereaPos.z = playerCarTransform.position.z + offset;

        transform.position = camereaPos;


    }
 }
