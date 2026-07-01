using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class MoverPersonaje : MonoBehaviour
{
    public CharacterController controlador;
    public float velocidad;
    public float gravedad;
    public Vector3 direccion;
    public float rotacion=5f;
    public float rotSpeed=5f;
    public float salto = 50f;
    void Start()
    {
        controlador = GetComponent<CharacterController>();
        velocidad = 3f;
        gravedad = 9.8f;
    }

    // Update is called once per frame
    void Update()
    {
        //direccion = Vector3.zero;
        //direccion = transform.TransformDirection(Vector3.right);
        //direccion.y += gravedad * Time.deltaTime;
        //direccion.x = Input.GetAxis("Horizontal")*velocidad;
        //direccion.z = Input.GetAxis("Vertical")*velocidad;
       // if (controlador.isGrounded)
        //{
            direccion = gameObject.transform.TransformDirection(new Vector3(Input.GetAxis("Vertical"), 0, 0)*velocidad);
            rotacion = Input.GetAxis("Horizontal")*rotSpeed;
            if (Input.GetKeyDown(KeyCode.Z))
            {
            direccion.y += salto * Time.deltaTime * velocidad;
            controlador.transform.Rotate(Vector3.zero);
            }
            direccion -= new Vector3(0, gravedad * Time.deltaTime, 0);
            controlador.transform.Rotate(new Vector3(0f, rotacion, 0));
            controlador.Move(direccion*Time.deltaTime);
       // }
    }
}
