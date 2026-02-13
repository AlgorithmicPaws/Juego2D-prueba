using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeColor : MonoBehaviour
{
    private SpriteRenderer re;
    public GameObject tr;

    // Start is called before the first frame update
    void Start()
    {
        re = GetComponent<SpriteRenderer>();
        ColorC();
    }
    
    public void ColorC() 
    {
        re.color = Color.cyan;
        transform.position = tr.transform.position;
        
        // Mostrar la posición del cuadrado en consola
        Debug.Log(string.Format("La posición del cuadrado es: {0}", gameObject.transform.position));
    }
    
    // Update is called once per frame
    void Update()
    {
        
    }
}