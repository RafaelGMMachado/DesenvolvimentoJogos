using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Rendering;
using UnityEngine;

public class BossArea : MonoBehaviour
{
    [Header("Referências Gerais")]
    private GameObject oJogador;
    [SerializeField] private Rigidbody2D oRigidbody2D;
    [SerializeField] private Animator oAnimator;

    [Header("Controle de Update")]
    private bool updateRodado;
    private bool ativado;
    private bool repelindo;

    [Header("Controle de Posição")]
    [SerializeField] private float xMaxAtivado;
    [SerializeField] private float xMaxDesativado;

    [Header("Verificações")]
    private bool spawnLiberado;

    [Header("Controle do Spawn")]
    [SerializeField] private Transform[] pontosDeSpawn;
    [SerializeField] private GameObject[] inimigosRodada1;
    [SerializeField] private GameObject[] inimigosRodada2;
    private int inimigosSpawnados;
    private int inimigoAtual;
    [SerializeField] private int maxRodadas;
    private int rodadaAtual;

    private void Start()
    {
        oJogador = FindObjectOfType<ControleDoJogador>().gameObject;
        spawnLiberado = false;
        inimigosSpawnados = 0;
        inimigoAtual = 0;
        rodadaAtual = 0;
    }

    private void Update()
    {
        if (!updateRodado)
            ActivateHandler();
        if (rodadaAtual <= maxRodadas && spawnLiberado && inimigosSpawnados < inimigosRodada1.Length)
            StartCoroutine(SpawnarInimigos());
    }

    private void ActivateHandler(){
        if (!ativado){
            oJogador.GetComponent<ControleDoJogador>().UpdateXMax(xMaxDesativado);
            updateRodado = true;
        }
        else{
            if (oRigidbody2D.transform.position.x >= xMaxAtivado || repelindo)
                RepelirJogador();
            else if (!repelindo){
                oJogador.GetComponent<ControleDoJogador>().UpdateXMax(xMaxAtivado);
                updateRodado = true;
            }
        }
    }

    private void RepelirJogador(){
        if (oRigidbody2D.position.x >= -7.5)
        {
            repelindo = true;
            var movimentoDirecao = new Vector2((float)-7.5 - oRigidbody2D.position.x, 0).normalized; // Se movimenta para a posição do jogador
            oRigidbody2D.velocity = movimentoDirecao * 10;
            oAnimator.SetTrigger("levando-dano");
        }
        else
            repelindo = false;
    }

    private IEnumerator SpawnarInimigos(){
        spawnLiberado = false;
        var inimigosParaSpawnar = rodadaAtual%2 == 0 ? inimigosRodada1 : inimigosRodada2;

        foreach (Transform ponto in pontosDeSpawn){
            GameObject novoInimigo = inimigosParaSpawnar[inimigoAtual];
            Instantiate(novoInimigo, ponto.position, ponto.rotation);

            inimigoAtual += 1;
            inimigosSpawnados += 1;
            yield return new WaitForSeconds(5);
        }
        rodadaAtual += 1;
    }

    public void AtivarBarreira(){
        this.ativado = true;
        this.updateRodado = false;

        spawnLiberado = true;
        inimigoAtual = 0;
        inimigosSpawnados = 0;
    }

    public void DesativarBarreira(){
        this.ativado = false;
        this.updateRodado = false;
    }
}
