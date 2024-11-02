using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Analytics;

public class ControleDoJogador : MonoBehaviour
{
    [Header("Referências Gerais")]
    
    private Rigidbody2D oRigidbody2D;
    private Animator oAnimator;

    [Header("Movimento do Jogador")]
    [SerializeField] private float velocidadeJogador; // Esse [SerializeField] faz a variável poder ser acessada pelo inspector do Unity mesmo sendo privada
    private Vector2 movimentoInput;
    private Vector2 movimentoDirecao;
    public bool podeMovimentar;

    [Header("Limites da Movimentação")]
    [SerializeField] private float xMin;
    [SerializeField] private float xMax;
    [SerializeField] private float yMin;
    [SerializeField] private float yMax;

    [Header("Controle do Ataque")]
    [SerializeField] private float tempoMaxEntreAtaques;
    private float tempoAtualEntreAtaques;
    private bool podeAtacar;

    [Header("Controle do Dano")]
    [SerializeField] private float tempoMaxDano;
    private float tempoAtualDano;
    private bool levouDano;

    protected virtual void Start()
    {
        oRigidbody2D = GetComponent<Rigidbody2D>();
        oAnimator = GetComponent<Animator>();
        tempoAtualDano = tempoMaxDano;
        podeMovimentar = true;
    }

    private void Update()
    {
        if (GetComponentInChildren<VidaDoJogador>().jogadorVivo)
        {
            RodarCronometroDosAtaques();
            
            if (levouDano)
                RodarCronometroDoDano();
            else if (podeMovimentar){
                ReceberInputs();
                TrocarAnimacoes();
                EspelharJogador();
                MovimentarJogador();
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

    private void RodarCronometroDoDano(){
        tempoAtualDano -= Time.deltaTime;
        RodarAnimacaoDeDano();

        if (tempoAtualDano <= 0){
            levouDano = false;
            tempoAtualDano = tempoMaxDano;
        }
    }

    private void ReceberInputs()
    {
        float horizontal = 0f;
        float vertical = 0f;

        if (Input.GetKey(KeyCode.UpArrow))
            vertical = 1f;
        else if (Input.GetKey(KeyCode.DownArrow))
            vertical = -1f;

        if (Input.GetKey(KeyCode.RightArrow))
            horizontal = 1f;
        else if (Input.GetKey(KeyCode.LeftArrow))
            horizontal = -1f;

        movimentoInput = new Vector2(horizontal, vertical);
    }

    private void TrocarAnimacoes(){
        if (movimentoInput.magnitude == 0) // A magnitude soma todos os valores de um vetor. No caso de um Vector2, soma o x e o y
            oAnimator.SetTrigger("parado");
        else if (movimentoInput.magnitude != 0)
            oAnimator.SetTrigger("andando");
        
        if (Input.GetKeyDown(KeyCode.C) && podeAtacar){
            oAnimator.SetTrigger("socando");
            podeAtacar = false;
            SoundManager.instance.impactoSoco.Play();
        }
        
        if (Input.GetKeyDown(KeyCode.X) && podeAtacar){
            oAnimator.SetTrigger("chutando");
            podeAtacar = false;
            SoundManager.instance.impactoChute.Play();
        }
    }

    private void EspelharJogador(){
        if (movimentoInput.x == 1)
            transform.localScale = new Vector3(1f, 1f, 1f);
        else if (movimentoInput.x == -1)
            transform.localScale = new Vector3(-1f, 1f, 1f);
    }

    public void EspelharJogador(Vector2 vector){
        var diferenca = Math.Abs(vector.x) - Math.Abs(transform.position.x); // Distância entre as posições
        diferenca /= Math.Abs(diferenca); // Vai ser 1 ou -1 

        if (diferenca == 1)
            transform.localScale = new Vector3(1f, 1f, 1f);
        else
            transform.localScale = new Vector3(-1f, 1f, 1f);
    }

    private void MovimentarJogador(){
        movimentoDirecao = movimentoInput.normalized; // Esse normalized é para normalizar o vetor (dhã?), se não fizer isso, o movimento diagonal vai ser maior que o vertical e o horizontal
        oRigidbody2D.velocity = movimentoDirecao * velocidadeJogador;

        oRigidbody2D.position = new Vector2(Mathf.Clamp(oRigidbody2D.position.x, xMin, xMax), oRigidbody2D.position.y); // Limita a posição horizontal do jogador. O Clamp serve para limitar.
        oRigidbody2D.position = new Vector2(oRigidbody2D.position.x, Mathf.Clamp(oRigidbody2D.position.y, yMin, yMax)); // Limita a posição vertical do jogador.
    }

    public void RodarAnimacaoDeDano(){
        oAnimator.SetTrigger("levando-dano");
        levouDano = true;

        oRigidbody2D.velocity = Vector2.zero;
    }

    public void RodarAnimacaoDeDerrota(){
        oAnimator.Play("jogador-derrotado");
    }

    public void UpdateXMax(float xMax){
        this.xMax = xMax;
    }
}
