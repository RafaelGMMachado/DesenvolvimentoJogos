using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class ControleDoInimigo : MonoBehaviour
{
    [Header("Referências Gerais")]
    private Rigidbody2D oRigidbody2D;
    private GameObject oJogador;
    private Animator oAnimator;

    [Header("Movimento do Inimigo")]
    [SerializeField] private float velocidadeInimigo;
    private Vector2 movimentoDirecao;

    [Header("Ataque do Inimigo")]
    [SerializeField] private float distanciaParaAtacar;

    private void Start()
    {
        oRigidbody2D = GetComponent<Rigidbody2D>();
        oJogador = FindObjectOfType<ControleDoJogador>().gameObject;
        // oAnimator = GetComponent<Animator>();
    }

    private void Update()
    {
        EspelharInimigo();
        SeguirJogador();
    }
    
    private void EspelharInimigo(){
        // Inimigo sempre olha na direção do jogador
        if (oJogador.transform.position.x > transform.position.x)
            transform.localScale = new Vector3(-1f, 1f, 1f);
        else if (oJogador.transform.position.x < transform.position.x)
            transform.localScale = new Vector3(1f, 1f, 1f);
    }

    private void SeguirJogador(){
        if (Vector2.Distance(transform.position, oJogador.transform.position) > distanciaParaAtacar)
        {
            movimentoDirecao = (oJogador.transform.position - transform.position).normalized; // Se movimenta para a posição do jogador
            oRigidbody2D.velocity = movimentoDirecao * velocidadeInimigo;
        }
        else
            oRigidbody2D.velocity = Vector2.zero;  
    }
}
