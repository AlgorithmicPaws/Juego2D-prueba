using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Test2 : MonoBehaviour
{
    public int a;
    public int b;
    public int c; // Nueva variable para la tercera función
    public int d; // Nueva variable para la tercera función
    
    private int _result;
    private int _multiplyResult;
    private float _complexResult;
    private float _hypotenuse;
    
    // Función original de suma
    public void Sum()
    {
        _result = a + b;
        Debug.Log(string.Format("El resultado de la suma es: {0}", _result));
    }
    
    // Función que multiplica a por b
    public void Multiply()
    {
        _multiplyResult = a * b;
        Debug.Log(string.Format("El resultado de la multiplicación es: {0}", _multiplyResult));
    }
    
    // Función que calcula ((a+b) × (b-c)) / d
    public void ComplexOperation()
    {
        if (d == 0)
        {
            Debug.LogWarning("Error: No se puede dividir por cero");
            return;
        }
        
        _complexResult = ((a + b) * (b - c)) / (float)d;
        Debug.Log(string.Format("El resultado de ((a+b) × (b-c)) / d es: {0}", _complexResult));
    }
    
    public void CalculateHypotenuse()
    {
        _hypotenuse = Mathf.Sqrt(Mathf.Pow(a, 2) + Mathf.Pow(b, 2));
        Debug.Log(string.Format("La hipotenusa del triángulo con catetos a={0} y b={1} es: {2}", a, b, _hypotenuse));
    }
    // Start is called before the first frame update
    void Start()
    {
        Sum();
        Multiply();
        ComplexOperation();
        CalculateHypotenuse();
    }
    
    // Update is called once per frame
    void Update()
    {
        
    }
}
