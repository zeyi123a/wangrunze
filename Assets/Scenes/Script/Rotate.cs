using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotate : MonoBehaviour
{
    public float speed = 0.2f;
    private Vector3 lastPosition;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            lastPosition = Input.mousePosition;
        }
        else if (Input.GetMouseButton(0))
        {
            Vector3 nowPosition = Input.mousePosition;
            Vector3 posDelta = lastPosition - nowPosition;
            lastPosition = nowPosition;
            Quaternion rot = Quaternion.Euler(-posDelta.y * speed, posDelta.x * speed, 0);
            transform.rotation = rot * transform.rotation;
        }
    }
}
