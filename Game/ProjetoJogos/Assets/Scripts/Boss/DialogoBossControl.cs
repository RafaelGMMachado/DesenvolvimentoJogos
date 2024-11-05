using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class DialogoBossControl : DialogoControl
{
    [Header("Referências")]
    protected BossControles bossControles;
    protected BossVida bossVida;

    private void Start()
    {
        Iniciar();
        oJogador = FindObjectOfType<ControleDoJogador>().gameObject;
        bossControles = FindObjectOfType<BossControles>();
        bossVida = FindObjectOfType<BossVida>();

        StartCoroutine(MostrarDialogoComEspera(2));

        bossControles.BloquearMovimentoBoss();
    }

    private void Update()
    {
        if (parteDialogo == 1){
            BloquearMovimentoJogador();
            PassarDialogoAoClicarE(0, 4);
        }
        else if (parteDialogo == 2){
            dialogos[dialogoAtual].SetActive(false);
            bossControles.LiberarMovimentoBoss();
            LiberarMovimentoJogador();
            parteDialogo++;
        }
        else if (parteDialogo == 3 && !bossVida.inimigoVivo) {
            dialogos[dialogoAtual].SetActive(true);
            PassarDialogoAoClicarE(4, dialogoQuant-1);
        }
        else if(!bossVida.inimigoVivo){
            dialogos[dialogoAtual].SetActive(false);
            StartCoroutine(GetComponent<FimDaFase>().EscurecerTela());
        }
    }
}       
