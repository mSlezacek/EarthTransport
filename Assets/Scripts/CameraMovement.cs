using Helper;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class CameraMovement : MonoBehaviour
{

    public float speed = 5.0f;
    public float sensitivity = 5.0f;
    public float scrollSensitivity = 1.0f;
    public float radius = 15.0f;

    [SerializeField]
    Vector3 lookAtPos = Vector3.zero;

    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        float boost = Input.GetKey(KeyCode.LeftShift) ? 2f : 1.0f;
        float horizontal = Input.GetAxis("Horizontal") * speed * Time.deltaTime * boost;
        float vertical = Input.GetAxis("Vertical") * speed * Time.deltaTime * boost;
        lookAtPos += new Vector3(horizontal, 0f, vertical);
        lookAtPos.z = Mathf.Clamp(lookAtPos.z, -89f, 89f);
        radius = Mathf.Clamp(-Input.GetAxis("Mouse ScrollWheel") * scrollSensitivity + radius, 10.2f, 20.0f);
        transform.position = Mapping.MapToSphere(lookAtPos, radius);
        if (Input.GetKey(KeyCode.Mouse1))
        {
            float mouseX = Input.GetAxis("Mouse X");
            float mouseY = Input.GetAxis("Mouse Y");
            transform.eulerAngles += new Vector3(-mouseY * sensitivity, mouseX * sensitivity, 0f);
        }
    }
}
