using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class BossControlesFase2 : MonoBehaviour
{
    [Header("Referências Gerais")]
    private Rigidbody2D oRigidbody2D;
    public Animator oAnimator;

    [Header("Posições")]
    private Vector3 posicao1;
    private Vector2 movimentoDirecao;
    private bool cutsceneRodando;
    public bool cutsceneRodada;

    private void Start()
    {
        oRigidbody2D = GetComponent<Rigidbody2D>();
        oAnimator = GetComponent<Animator>();
        posicao1 = new Vector3(60, (float)-3.7);
        cutsceneRodando = false;
        cutsceneRodada = false;
    }

    private void Update(){
        if (!cutsceneRodando)
            oAnimator.SetTrigger("esperando");
    }

    public void AndarParaPosicao1()
    {
        if (Vector2.Distance(transform.position, posicao1) > 0.5)
        {
            cutsceneRodando = true;
            movimentoDirecao = (posicao1 - transform.position).normalized; // Se movimenta para a posição de recuperação
            oRigidbody2D.velocity = movimentoDirecao * 2;
            EspelharInimigo();
            oAnimator.SetTrigger("andando");
        }
        else{
            oRigidbody2D.velocity = Vector2.zero;
            oAnimator.SetTrigger("parado");
            cutsceneRodada = true;
        }
    }
    
    private void EspelharInimigo(){
        // Inimigo sempre olha na direção do jogador
        if (posicao1.x > transform.position.x)
            transform.localScale = new Vector3(1f, 1f, 1f);
        else if (posicao1.x < transform.position.x)
            transform.localScale = new Vector3(-1f, 1f, 1f);
    }

}
