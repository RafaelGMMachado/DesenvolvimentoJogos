using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class DialogoFase2Control : DialogoControl
{
    public bool dialogoRodando;
    public bool dialogoRodado;

    private void Start()
    {
        Iniciar();
        dialogoRodado = false;
        dialogoRodando = false;
    }

    private void Update()
    {
        if (dialogoRodando){
            RodarDialogo();
        }
    }

    private void RodarDialogo(){
        if (parteDialogo == 1){
            dialogos[dialogoAtual].SetActive(true);
            PassarDialogoAoClicarE(0, dialogoQuant-1);
        }
        else{
            dialogoRodado = true;
        }
    }
}       
