using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class ControleDoNPCTutorial : MonoBehaviour
{
    private Vector3 posicaoCutscene1;
    public bool cutscene1Rodada;
    private Vector3 posicaoCutscene2;

    private void Start()
    {
        posicaoCutscene1 = new Vector3((float)-1.5, (float)-0.76);
        posicaoCutscene2 = new Vector3(10, (float)-0.76);
    }

    public void MovimentarCutscene2(){
        if (Vector2.Distance(transform.position, posicaoCutscene2) > 0.5)
        {
            var movimentoDirecao = (posicaoCutscene2 - transform.position).normalized;
            GetComponent<Rigidbody2D>().velocity = movimentoDirecao * 2;
            
            EspelharNPC(movimentoDirecao);
            GetComponent<Animator>().SetTrigger("andando");
        }
    }

    public void MovimentarCutscene1(){
        if (Vector2.Distance(transform.position, posicaoCutscene1) > 0.5)
        {
            var movimentoDirecao = (posicaoCutscene1 - transform.position).normalized;
            GetComponent<Rigidbody2D>().velocity = movimentoDirecao * 2;

            EspelharNPC(movimentoDirecao);
            GetComponent<Animator>().SetTrigger("andando");
        }
        else{
            GetComponent<Rigidbody2D>().velocity = Vector2.zero;
            EspelharNPC(new Vector2(posicaoCutscene2.x, posicaoCutscene2.y));
            cutscene1Rodada = true;
        }
    }

    public void EspelharNPC(Vector2 vector){
        var diferenca = Math.Abs(vector.x) - Math.Abs(transform.position.x); // Distância entre as posições
        diferenca /= Math.Abs(diferenca); // Vai ser 1 ou -1 

        if (diferenca == 1)
            transform.localScale = new Vector3(1f, 1f, 1f);
        else
            transform.localScale = new Vector3(-1f, 1f, 1f);
    }
}
