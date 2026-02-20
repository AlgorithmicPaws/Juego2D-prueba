using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private _oldInput a;
    // Start is called before the first frame update
    void Start()
    {
        a = GetComponent<OldInput>();
    }

    // Update is called once per frame
    void Update()
    {
        Movement();
    }
    public void Movement(){
        transform.Translate(Vector.right*speed*oldInput.horizontal);
    }
}
