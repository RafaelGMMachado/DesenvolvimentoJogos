using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class ControleDoJogadorTutorial : ControleDoJogador
{
    [Header("Referências")]
    [SerializeField] private GameObject oPaineisDeDialogo;
    
    [Header("Controle de Cutscene")]
    private Vector3 posicaoCutscene1;
    public bool cutscene1Rodada;
    private Vector3 posicaoCutscene2;

    protected override void Start()
    {
        base.Start();
        podeMovimentar = false;
        cutscene1Rodada = false;
        posicaoCutscene1 = new Vector3((float)-4.66, (float)-0.76);
        posicaoCutscene2 = new Vector3(10, (float)-0.76);
    }

    public void MovimentarCutscene2(){
        if (Vector2.Distance(transform.position, posicaoCutscene2) > 0.5)
        {
            var movimentoDirecao = (posicaoCutscene2 - transform.position).normalized;
            GetComponent<Rigidbody2D>().velocity = movimentoDirecao * 2;

            StartCoroutine(oPaineisDeDialogo.GetComponent<FimDaFase>().EscurecerTela());
            GetComponent<Animator>().SetTrigger("andando");
        }
    }

    public void MovimentarCutscene1(){
        if (Vector2.Distance(transform.position, posicaoCutscene1) > 0.5)
        {
            var movimentoDirecao = (posicaoCutscene1 - transform.position).normalized;
            GetComponent<Rigidbody2D>().velocity = movimentoDirecao * 2;

            GetComponent<ControleDoJogador>().EspelharJogador(movimentoDirecao);
            GetComponent<Animator>().SetTrigger("andando");
        }
        else{
            GetComponent<Rigidbody2D>().velocity = Vector2.zero;
            EspelharJogador(new Vector2(posicaoCutscene2.x, posicaoCutscene2.y));
            cutscene1Rodada = true;
        }
    }
}
