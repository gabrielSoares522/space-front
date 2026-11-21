using System;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[Serializable]
public class ObjJogador
{
    public int codigo;
    public string nome;
    public Color cor;
    public GameObject objeto;
    public int totalExercito;
    public int totalMaximoExercito;

}

[Serializable]
public class ObjInvasor
{
    public int codigo;
    public int populacao;
}

[Serializable]
public class ObjPlaneta
{
    public string categoria;
    public int maximoExercito= 60;
    public int dono;

    public Vector2 posicao;
    public GameObject objeto;
}

public class Partida : MonoBehaviour
{
    [Header("Jogadores")]
    public List<ObjJogador> jogadores;

    [Header("Planetas")]
    public List<ObjPlaneta> planetas;

    public GameObject planetaPrefab;

    public int exercitoInicial = 10;

    void Start()
    {
        for(int i=0;i< planetas.Count;i++)
        {
            GameObject novoPlaneta = Instantiate(planetaPrefab,new Vector3(planetas[i].posicao.x,0,planetas[i].posicao.y),this.gameObject.transform.rotation);
            planetas[i].objeto = novoPlaneta;
            novoPlaneta.transform.GetComponent<Planeta>().configurarPlaneta(i, this.gameObject.transform.GetComponent<Partida>());
            
            if (exercitoInicial > 0 && planetas[i].dono>-1)
            {
                for(int n = 0; n < exercitoInicial; n++){
                    novoPlaneta.transform.GetComponent<Planeta>().criarNave();
                }
            }
        }
    }
    public float tempoCriarNave;
    public float cronometro = 0f;

    void Update()
    {
        
        cronometro += Time.deltaTime;
        if(cronometro >= tempoCriarNave)
        {
            cronometro = 0;
            for(int i=0;i< planetas.Count;i++)
            {
                if(planetas[i].dono!=-1){
                    planetas[i].objeto.transform.GetComponent<Planeta>().criarNave();
                }
            }
        }
    }
}
