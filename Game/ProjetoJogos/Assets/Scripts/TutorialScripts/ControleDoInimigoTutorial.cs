using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class ControleDoInimigoTutorial : MonoBehaviour
{
    [Header("Referências Gerais")]
    private Rigidbody2D oRigidbody2D;
    private GameObject oJogador;
    private Animator oAnimator;

    [Header("Movimento do Inimigo")]
    [SerializeField] private float velocidadeInimigo;
    private Vector2 movimentoDirecao;

    [Header("Controle do Ataque")]
    [SerializeField] private float tempoMaxEntreAtaques;
    private float tempoAtualEntreAtaques;
    private bool podeAtacar;
    [SerializeField] private float distanciaParaAtacar;
    [SerializeField] private int quantAtaquesInimigo;
    private int ataqueAtualInimigo;


    private void Start()
    {
        oRigidbody2D = GetComponent<Rigidbody2D>();
        oJogador = FindObjectOfType<ControleDoJogador>().gameObject;
        oAnimator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (GetComponent<VidaDoInimigo>().inimigoVivo){
            RodarCronometroDosAtaques();
            EspelharInimigo();
            SeguirJogador();
        }
        else
            RodarAnimacaoDeDerrota();
    }
    
    private void RodarCronometroDosAtaques(){
        tempoAtualEntreAtaques -= Time.deltaTime;
        if (tempoAtualEntreAtaques <= 0){
            podeAtacar = true;
            tempoAtualEntreAtaques = tempoMaxEntreAtaques;
        }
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
            oAnimator.SetTrigger("andando");
        }
        else{
            oRigidbody2D.velocity = Vector2.zero;
            oAnimator.SetTrigger("parado");
            SortearAtaque();
        }
    }

    private void SortearAtaque(){
        ataqueAtualInimigo = Random.Range(0, quantAtaquesInimigo);
        // Debug.Log(ataqueAtualInimigo);
        if (podeAtacar) IniciarAtaque();
    }

    private void IniciarAtaque(){
        switch (ataqueAtualInimigo) {
            case 0:
                oAnimator.SetTrigger("socando-fraco");
                break;
            case 1:
                oAnimator.SetTrigger("socando-forte");
                break;
        }

        podeAtacar = false;
    }

    public void RodarAnimacaoDeDano(){
        oAnimator.SetTrigger("levando-dano");
    }

    public void RodarAnimacaoDeDerrota(){
        oAnimator.Play("inimigo-derrotado");
        oRigidbody2D.velocity = Vector2.zero;
    }
}
