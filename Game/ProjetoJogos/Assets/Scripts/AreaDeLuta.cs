using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AreaDeLuta : MonoBehaviour
{
    [Header("Verificações")]
    private bool jogadorJaIdentificado;
    private bool spawnLiberado;

    [Header("Cronômetro do Spawn")]
    [SerializeField] private float tempoMaxEntreSpawns;
    private float tempoAtualEntreSpawns;

    [Header("Controle do Spawn")]
    [SerializeField] private Transform[] pontosDeSpawn;
    [SerializeField] private GameObject[] inimigosParaSpawnar;
    private int inimigosSpawnados;
    private int inimigoAtual;

    private void Start()
    {
        jogadorJaIdentificado = false;
        spawnLiberado = false;
        inimigosSpawnados = 0;
        inimigoAtual = 0;
    }

    private void Update()
    {
        if (spawnLiberado && inimigosSpawnados < inimigosParaSpawnar.Length)
            RodarCronometroDoSpawn();
    }

    private void SpawnarInimigo(){
        Transform pontoAleatorio = pontosDeSpawn[Random.Range(0, pontosDeSpawn.Length)];
        GameObject novoInimigo = inimigosParaSpawnar[inimigoAtual];
        Instantiate(novoInimigo, pontoAleatorio.position, pontoAleatorio.rotation);

        inimigoAtual += 1;
        inimigosSpawnados += 1;
    }

    private void RodarCronometroDoSpawn(){
        tempoAtualEntreSpawns -= Time.deltaTime;
        if (tempoAtualEntreSpawns <= 0){
            SpawnarInimigo();
            tempoAtualEntreSpawns = tempoMaxEntreSpawns;
        }
    }

    private void OnTriggerEnter2D(Collider2D other){
        if (!jogadorJaIdentificado && other.gameObject.GetComponent<ControleDoJogador>() != null){
            jogadorJaIdentificado = true;
            spawnLiberado = true;
        }
    }
}
