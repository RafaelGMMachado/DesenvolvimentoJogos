using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogoControl : MonoBehaviour
{
    [Header("Referências")]
    protected GameObject oJogador;
    [SerializeField] protected GameObject[] dialogos;
    protected int dialogoQuant;

    [Header("Controle")]
    protected int parteDiaologo;
    protected int dialogoAtual;
    protected int dialogoMax;
    protected bool dialogoIniciado;
    protected bool dialogoFinalizado;

    protected void Iniciar()
    {
        parteDiaologo = 1;
        dialogoAtual = 0;
        dialogoFinalizado = false;
        dialogoIniciado = false;
        dialogoQuant = dialogos.Length;
        dialogoMax = dialogoQuant;
    }

    protected void PassarDialogoAoClicarE(int? dialogoInicial = null, int? dialogoFinal = null, bool liberarJogador = false){
        if (!dialogoIniciado){
            dialogoAtual = dialogoInicial?? dialogoAtual;
            dialogoMax = dialogoFinal?? dialogoMax;
        }

        if (!dialogoFinalizado)
            ControleDialogo(liberarJogador);
        else{
            parteDiaologo ++;
            dialogoIniciado = false;
            dialogoFinalizado = false;
        }
    }

    private void ControleDialogo(bool liberarJogador)
    {
        dialogoIniciado = true;

        if (dialogoAtual >= dialogoMax){
            if (liberarJogador) LiberarMovimentoJogador();
            dialogoFinalizado = true;
        }
        else if (Input.GetKeyUp(KeyCode.E)){
            PassarDialogo();
        }
    }

    protected IEnumerator MostrarDialogoComEspera(int espera){
        yield return new WaitForSeconds(espera);
        dialogos[dialogoAtual].SetActive(true);
    }

    protected IEnumerator MostrarDialogoComEspera(int espera, int indexDialogo){
        yield return new WaitForSeconds(espera);
        dialogos[indexDialogo].SetActive(true);
    }

    protected void PassarDialogo(){
        dialogos[dialogoAtual].SetActive(false);
        dialogoAtual ++;
        if (dialogoAtual < dialogoQuant)
            dialogos[dialogoAtual].SetActive(true);
    }

    protected void BloquearMovimentoJogador(){
        oJogador.GetComponent<ControleDoJogador>().podeMovimentar = false;
    }

    protected void LiberarMovimentoJogador(){
        oJogador.GetComponent<ControleDoJogador>().podeMovimentar = true;
    }
}
