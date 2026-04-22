using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class password_UI : MonoBehaviour
{
    public TextMeshProUGUI txt_resultado;
    // Start is called before the first frame update
    void Start()
    {
        CheckPassword();
    }

    void CheckPassword()
    {
        txt_resultado.text = "Aca va el resultado";
    }
}
