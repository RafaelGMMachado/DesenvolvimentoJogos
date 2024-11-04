using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FimDaFase2 : FimDaFase
{
    private BossControlesFase2 oBoss;
    private ControleDoJogador oJogador;
    private bool cutsceneRodando;
    private int cena;
    private Vector3 posicao1;

    private void Start(){
        oBoss = FindObjectOfType<BossControlesFase2>();
        oJogador = FindObjectOfType<ControleDoJogador>();
        cutsceneRodando = false;
        cena = 1;
        posicao1 = new Vector3((float)57.5, (float)-3.3);
    }

    protected override void OnTriggerEnter2D(Collider2D other){
        if (other.gameObject.GetComponent<ControleDoJogador>() != null){
            ControleDoInimigo[] inimigosNaFase = FindObjectsOfType<ControleDoInimigo>();
            if (inimigosNaFase.Length == 0)
                cutsceneRodando = true;
        }
    }

    private void Update(){
        if(cutsceneRodando == true)
            FinalizarFase();
    }

    private void FinalizarFase(){
        if (cutsceneRodando){

            if (cena == 1){
                JogadorAndar();
                oJogador.podeMovimentar = false;
            }
            else if (cena == 2){
                oJogador.oAnimator.SetTrigger("parado");
                oBoss.AndarParaPosicao1();
            }
        }
        else{
            StartCoroutine(EscurecerTela());
        }
    }

    private void JogadorAndar(){
        if (Vector2.Distance(oJogador.transform.position, posicao1) > 0.5)
        {
            var movimentoDirecao = (posicao1 - oJogador.transform.position).normalized;
            oJogador.oRigidbody2D.velocity = movimentoDirecao * 2;
            oJogador.EspelharJogador(posicao1);
            oJogador.oAnimator.SetTrigger("andando");
        }
        else{
            oJogador.oRigidbody2D.velocity = Vector2.zero;
            cena++;
        }
    }
}