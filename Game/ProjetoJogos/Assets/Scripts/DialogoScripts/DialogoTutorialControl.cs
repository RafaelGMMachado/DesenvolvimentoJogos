using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogoTutorialControl : DialogoControl
{
    void Start()
    {
        Iniciar();
    }

    void Update()
    {
        PassarDialogoAoClicarE();
    }
}
