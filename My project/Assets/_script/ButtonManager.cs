    using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonManager : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void Newgame()
    {
        Debug.Log(string.Format("Nuevo Juego"));

    }
        void Continue()
    {
        Debug.Log(string.Format("Continuar"));

    }
        void Settings()
    {
        Debug.Log(string.Format("Ajustes"));

    }
    void Quit()
    {
        Debug.Log(string.Format("Salir"));

    }
}
