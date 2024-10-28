using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class ControleDoInimigoTutorial : MonoBehaviour
{
    [Header("Referências Gerais")]
    private Rigidbody2D oRigidbody2D;
    private Animator oAnimator;

    [Header("Verificações")]
    public bool inimigoVivo;

    [Header("Parâmetros")]
    [SerializeField] private string inimigoNome;

    [Header("Controle da Vida")]
    [SerializeField] private int vidaMaxima;
    private int vidaAtual;
    [SerializeField] private float tempoParaSumir;

    private void Start()
    {
        oRigidbody2D = GetComponent<Rigidbody2D>();
        oAnimator = GetComponent<Animator>();
        inimigoVivo = true;
        vidaAtual = vidaMaxima;
    }

    private void Update()
    {
        if (!inimigoVivo)
            RodarAnimacaoDeDerrota();
    }

    public void RodarAnimacaoDeDano(){
        oAnimator.SetTrigger("levando-dano");
    }

    public void RodarAnimacaoDeDerrota(){
        oAnimator.Play("inimigo-derrotado");
        oRigidbody2D.velocity = Vector2.zero;
    }

    public void LevarDano(int danoRecebido){
        if(inimigoVivo){
            vidaAtual -= danoRecebido;
            RodarAnimacaoDeDano();
            UIManager.instance.AtualizarBarraDeVidaInimigo(vidaMaxima, vidaAtual, inimigoNome);
            SoundManager.instance.danoInimigo.Play();

            if (vidaAtual <= 0){
                inimigoVivo = false;
                RodarAnimacaoDeDerrota();
                UIManager.instance.DesativarPainelInimigo();

                Destroy(this.gameObject, tempoParaSumir); // Destroi o objeto apenas depois do tempo especificado.
            }
        }
    }
}
