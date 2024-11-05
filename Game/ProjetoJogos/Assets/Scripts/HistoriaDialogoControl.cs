using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HistoriaDialogoControl : DialogoControl
{
    [Header("Cenas")]
    [SerializeField] protected GameObject[] cenas;
    protected int cenaAtual;

    [Header("Dialogos")]
    [SerializeField] protected GameObject[] dialogos2;
    [SerializeField] protected GameObject[] dialogos3;

    [Header("Controles")]
    private int dialogoAnterior; // É um puxadinho que fiz para funcionar uma transição de cena que queria

    private void Start()
    {
        Iniciar();
        cenaAtual = 0;
        StartCoroutine(MostrarDialogoComEspera(0));
    }

    private void Update()
    {
        if (parteDialogo == 1){
            PassarDialogoAoClicarE();
            VerificarTrocaDeCena(dialogos2, 2);
        }
        else if(parteDialogo == 2){
            PassarDialogoAoClicarE();
            VerificarTrocaDeCena(dialogos3, 3);
        }
        else if(parteDialogo == 3){
            PassarDialogoAoClicarE();

            if(dialogoAtual == 1 && dialogoAnterior == 0){
                dialogoAnterior = 1;
                cenas[cenaAtual].SetActive(false);
                cenaAtual ++;
                cenas[cenaAtual].SetActive(true);
            }
        }
        else{
            dialogos[dialogoAtual-1].SetActive(true);
            StartCoroutine(GetComponent<FimDaFase>().EscurecerTela());
        }
    }

    private void VerificarTrocaDeCena(GameObject[] dialogoNovo, int parteVerificacao){
        if (parteDialogo == parteVerificacao){
            dialogos = dialogoNovo;
            dialogoAtual = 0;
            dialogoQuant = dialogos.Length;
            dialogoMax = dialogoQuant;
            dialogoAnterior = 0;

            dialogos[0].SetActive(true);
            cenas[cenaAtual].SetActive(false);
            cenaAtual ++;
            cenas[cenaAtual].SetActive(true);
        }
    }
}
