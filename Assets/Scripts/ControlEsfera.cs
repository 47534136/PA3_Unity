using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControlEsfera : MonoBehaviour
{
    public Rigidbody rb;
    private Vector3 direccion;
    public float velocidad;
    public float salto, saltoultimo, saltoduracion;
    void Start()
    {
        rb = gameObject.GetComponent<Rigidbody>();
        direccion=Vector3.zero;
        saltoultimo= Time.time;
    }

    private void FixedUpdate()
    {
        direccion = new Vector3(Input.GetAxis("Horizontal"),0f ,Input.GetAxis("Vertical"));
        if (Input.GetButtonDown("Jump"))
        {
            if ((Time.time - saltoultimo) > saltoduracion)
            {
                direccion.y += salto;
                saltoultimo = Time.time;
            }
                
        }
        rb.AddForce(direccion*velocidad*Time.deltaTime, ForceMode.Impulse);
    }
}

   
