using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DecrementarNumero : MonoBehaviour
{
    public TMP_InputField numero_ingresado;
    public TextMeshProUGUI resultado;
    int num;
    int resta;
    
    // Start is called before the first frame update
    void Start()
    {
        resultado.gameObject.SetActive(false);
    }

    public void MostrarResultado()
    {
        num = int.Parse(numero_ingresado.text);
        if((num - resta) > 0){
        resta = resta + 1;
        resultado.gameObject.SetActive(true);
        resultado.text = "El resultado del decremento es:" + (num - resta).ToString();
        numero_ingresado.text = num.ToString();
        }
        
    }
    
}
