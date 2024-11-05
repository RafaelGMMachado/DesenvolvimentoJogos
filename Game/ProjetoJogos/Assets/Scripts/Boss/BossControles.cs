using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class BossControles : MonoBehaviour
{
    [Header("Referências Gerais")]
    private Rigidbody2D oRigidbody2D;
    private GameObject oJogador;
    private Animator oAnimator;

    [Header("Movimento do Inimigo")]
    [SerializeField] private float velocidadeInimigo;
    private Vector2 movimentoDirecao;
    private bool podeMovimentar;

    [Header("Controle do Ataque")]
    [SerializeField] private float tempoMaxEntreAtaques;
    private float tempoAtualEntreAtaques;
    private bool podeAtacar;
    private bool seRecuperando;
    [SerializeField] private float distanciaParaAtacar;
    [SerializeField] private int quantAtaquesInimigo;
    private int ataqueAtualInimigo;

    [Header("Controle de Recuperação")]
    private Vector3 posicaoRecuperacao;
    [SerializeField] private float velocidadeDeFuga;
    private bool curando;

    private void Start()
    {
        oRigidbody2D = GetComponent<Rigidbody2D>();
        oJogador = FindObjectOfType<ControleDoJogador>().gameObject;
        oAnimator = GetComponent<Animator>();
        posicaoRecuperacao = new Vector3(9, (float)-3.5);
    }

    private void Update()
    {
        if (seRecuperando){
            IrRecuperar();
        }
        else if (GetComponent<BossVida>().inimigoVivo){
            if (podeMovimentar){
                RodarCronometroDosAtaques();
                EspelharInimigo();
                SeguirJogador();
            }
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
        if (podeAtacar) IniciarAtaque();
    }

    private void IniciarAtaque(){
        switch (ataqueAtualInimigo) {
            case 0:
                oAnimator.SetTrigger("socando");
                break;
            case 1:
                oAnimator.SetTrigger("chutando");
                break;
        }

        podeAtacar = false;
    }

    private void IrRecuperar(){
        if (Vector2.Distance(transform.position, posicaoRecuperacao) > 0.5)
        {
            movimentoDirecao = (posicaoRecuperacao - transform.position).normalized; // Se movimenta para a posição de recuperação
            oRigidbody2D.velocity = movimentoDirecao * velocidadeDeFuga;
            oAnimator.SetTrigger("andando");
        }
        else{
            oRigidbody2D.velocity = Vector2.zero;
            oAnimator.SetTrigger("parado");
            EspelharInimigo();
            curando = true;
        }
    }

    public void SeRecuperar(){
        this.seRecuperando = true;
    }
    
    public void TerminarRecuperacao(){
        this.seRecuperando = false;
        this.curando = false;
    }

    public bool getCurando(){
        return this.curando;
    }


    public void RodarAnimacaoDeDano(){
        oAnimator.SetTrigger("levando-dano");
    }

    public void RodarAnimacaoDeDerrota(){
        oAnimator.Play("boss-curando2");
        oRigidbody2D.velocity = Vector2.zero;
    }

    public void BloquearMovimentoBoss(){
        podeMovimentar = false;
    }
    
    public void LiberarMovimentoBoss(){
        podeMovimentar = true;
    }
}
