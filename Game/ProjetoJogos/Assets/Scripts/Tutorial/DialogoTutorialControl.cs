using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class DialogoTutorialControl : DialogoControl
{
    [Header("Referências")]
    protected GameObject oNPC;

    [Header("Tutorial Andar")]
    private bool pressionouCima;
    private bool pressionouBaixo;
    private bool pressionouLadoEsquerdo;
    private bool pressionouLadoDireito;

    [Header("Tutorial Socar")]
    private bool pressionouSocar;
    private bool pressionouChutar;

    private void Start()
    {
        Iniciar();
        oJogador = FindObjectOfType<ControleDoJogadorTutorial>().gameObject;
        oNPC = FindObjectOfType<ControleDoNPCTutorial>().gameObject;

        StartCoroutine(MostrarDialogoComEspera(3));
        BloquearMovimentoJogador();
    }

    private void Update()
    {
        if (parteDialogo == 1){
            BloquearMovimentoJogador();
            PassarDialogoAoClicarE(0, 2);
            dialogos[dialogoAtual].SetActive(true);
        }
        else if(parteDialogo == 2)
            TutorialAndar();
        else if(parteDialogo == 3)
            TutorialSocar();
        else if(parteDialogo == 4)
            EsperarDerrotarInimigos();
        else if(parteDialogo == 5)
            DialogoFinal();
        else{
            oJogador.GetComponent<ControleDoJogadorTutorial>().MovimentarCutscene2();
            oNPC.GetComponent<ControleDoNPCTutorial>().MovimentarCutscene2();
        }
    }

    #region Dialogo Final
    private void DialogoFinal(){
        BloquearMovimentoJogador();
        if (!oNPC.GetComponent<ControleDoNPCTutorial>().cutscene1Rodada)
            oNPC.GetComponent<ControleDoNPCTutorial>().MovimentarCutscene1();
        else{
            oNPC.GetComponent<Animator>().SetTrigger("parado");
        }

        if (!oJogador.GetComponent<ControleDoJogadorTutorial>().cutscene1Rodada)
            oJogador.GetComponent<ControleDoJogadorTutorial>().MovimentarCutscene1();
        else{
            oJogador.GetComponent<Animator>().SetTrigger("parado");
            oNPC.GetComponent<ControleDoNPCTutorial>().EspelharNPC();
            PassarDialogoAoClicarE(5, dialogoQuant);
        }
    }

    #endregion

    #region Tutorial
    private void EsperarDerrotarInimigos(){
        ControleDoInimigoTutorial[] inimigosNaFase = FindObjectsOfType<ControleDoInimigoTutorial>();

        if (inimigosNaFase.Length == 0){
            PassarDialogo();
            parteDialogo ++;
        }   
    }

    private void TutorialSocar(){
        if (Input.GetKeyUp(KeyCode.C))
            pressionouSocar = true;
        if (Input.GetKeyDown(KeyCode.X))
            pressionouChutar = true;

        if (pressionouSocar && pressionouChutar){
            PassarDialogo();
            parteDialogo ++;
        }
    }

    private void TutorialAndar(){
        LiberarMovimentoJogador();
        VerificarInputsAndar();
        if (pressionouCima && pressionouBaixo && pressionouLadoEsquerdo && pressionouLadoDireito){
            PassarDialogo();
            parteDialogo ++;
        }
    }

    private void VerificarInputsAndar(){
        if (Input.GetKeyUp(KeyCode.UpArrow))
            pressionouCima = true;
        if (Input.GetKeyDown(KeyCode.DownArrow))
            pressionouBaixo = true;
        if (Input.GetKeyDown(KeyCode.LeftArrow))
            pressionouLadoEsquerdo = true;
        if (Input.GetKeyDown(KeyCode.RightArrow))
            pressionouLadoDireito = true;
    }
    #endregion
}       
