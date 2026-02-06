using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Test : MonoBehaviour
{
    public string awakeTest = "Hola";
    public string startTest = "Start";


    void Awake()
    {
        Debug.Log(awakeTest);
    }
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log(startTest);

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    // Update in all devices - phisics
    void FixedUpdate()
    {

    }
}
