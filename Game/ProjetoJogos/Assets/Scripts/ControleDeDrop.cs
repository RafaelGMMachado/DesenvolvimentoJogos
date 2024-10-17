using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControleDeDrop : MonoBehaviour
{
    public static ControleDeDrop instance;
    [SerializeField] private int dropsVaziosMax;
    private int dropsVaziosAtual;

    private void Awake(){
        instance = this;
        dropsVaziosAtual = 0;
    }

    public int GetDropsVaziosMax(){
        return dropsVaziosMax;
    }

    public int GetDropsVaziosAtual(){
        return dropsVaziosAtual;
    }

    public void ResetDropsVaziosAtual(){
        this.dropsVaziosAtual = 0;
    }

    public void IncrementDropsVaziosAtual(){
        this.dropsVaziosAtual += 1;
    }
}
