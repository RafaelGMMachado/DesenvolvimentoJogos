using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class DialogoTutorialControl : DialogoControl
{
    [Header("Tutorial Andar")]
    private bool pressionouCima;
    private bool pressionouBaixo;
    private bool pressionouLadoEsquerdo;
    private bool pressionouLadoDireito;

    [Header("Tutorial Socar")]
    private bool pressionouSocar;
    private bool pressionouChutar;
    
    [Header("Último Diálogo")]
    private bool cutscene1Rodada;
    private Vector3 posicaoCutscene1;
    private Vector3 posicaoCutscene2;

    private void Start()
    {
        Iniciar();
        posicaoCutscene1 = new Vector3((float)-4.66, (float)-0.76);
        posicaoCutscene2 = new Vector3(10, (float)-0.76);

        StartCoroutine(MostrarDialogoComEspera(3));
        BloquearMovimentoJogador();
    }

    private void Update()
    {
        if (parteDiaologo == 1){
            PassarDialogoAoClicarE(0, 2);
            dialogos[dialogoAtual].SetActive(true);
        }
        else if(parteDiaologo == 2)
            TutorialAndar();
        else if(parteDiaologo == 3)
            TutorialSocar();
        else if(parteDiaologo == 4)
            EsperarDerrotarInimigos();
        else if(parteDiaologo == 5)
            DialogoFinal();
        else
            Cutscene2();
    }

    #region Dialogo Final
    private void Cutscene2(){
        if (Vector2.Distance(oJogador.transform.position, posicaoCutscene2) > 0.5)
        {
            var movimentoDirecao = (posicaoCutscene2 - oJogador.transform.position).normalized;
            oJogador.GetComponent<Rigidbody2D>().velocity = movimentoDirecao * 2;

            StartCoroutine(GetComponent<FimDaFase>().EscurecerTela());
            oJogador.GetComponent<Animator>().SetTrigger("andando");
        }
    }

        private void DialogoFinal(){
        BloquearMovimentoJogador();
        if (!cutscene1Rodada)
            Cutscene1();
        else{
            oJogador.GetComponent<Animator>().SetTrigger("parado");
            PassarDialogoAoClicarE(5, dialogoQuant);
        }
    }

    private void Cutscene1(){
        if (Vector2.Distance(oJogador.transform.position, posicaoCutscene1) > 0.5)
        {
            var movimentoDirecao = (posicaoCutscene1 - oJogador.transform.position).normalized;
            oJogador.GetComponent<Rigidbody2D>().velocity = movimentoDirecao * 2;

            oJogador.GetComponent<ControleDoJogador>().EspelharJogador(movimentoDirecao);
            oJogador.GetComponent<Animator>().SetTrigger("andando");
        }
        else{
            oJogador.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
            oJogador.GetComponent<ControleDoJogador>().EspelharJogador(new Vector2(posicaoCutscene2.x, posicaoCutscene2.y));
            cutscene1Rodada = true;
        }
    }
    #endregion

    #region Tutorial
    private void EsperarDerrotarInimigos(){
        ControleDoInimigoTutorial[] inimigosNaFase = FindObjectsOfType<ControleDoInimigoTutorial>();

        if (inimigosNaFase.Length == 0){
            PassarDialogo();
            parteDiaologo ++;
        }   
    }

    private void TutorialSocar(){
        if (Input.GetKeyUp(KeyCode.C))
            pressionouSocar = true;
        if (Input.GetKeyDown(KeyCode.X))
            pressionouChutar = true;

        if (pressionouSocar && pressionouChutar){
            PassarDialogo();
            parteDiaologo ++;
        }
    }

    private void TutorialAndar(){
        VerificarInputsAndar();
        if (pressionouCima && pressionouBaixo && pressionouLadoEsquerdo && pressionouLadoDireito){
            PassarDialogo();
            parteDiaologo ++;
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
