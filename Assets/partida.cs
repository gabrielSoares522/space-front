using System;
using UnityEngine;

[Serializable]
public class ObjJogador
{
    public int codigo;
    public string nome;
    public Color cor;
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
    public int codigoDono;
    public int populacao;

    public Vector2 posicao;

    public ObjInvasor[] invasores;
}

public class partida : MonoBehaviour
{
    [Header("Jogadores")]
    public ObjJogador[] jogadores;

    [Header("Planetas")]
    public ObjPlaneta[] planetas;

    
}
