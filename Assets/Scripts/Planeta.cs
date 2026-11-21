using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class ObjExercito
{
    public int dono;
    public int tamanho;
}
public class Planeta : MonoBehaviour
{
    public Partida partida;
    public int indicePlaneta;
    public GameObject navePrefab;
    public GameObject exercitoPrefab;
    //public List<Transform> naves;
    public List<Transform> localExercito;
    //public List<List<Transform>> exercitos;
    public bool emCombate = false;
    public bool ocupado = false;

    public List<Transform> inimigos;
    [SerializeField] public TMP_Text textoUI;
    [SerializeField] public TMP_Text letreiroExercicitos;

    public Transform orbita;
    
    [Header("Configurações de Rotação")]
    public float velocidadeRotacao;

    public Vector3 eixoRotacao = new Vector3(0, 1, 0);
    public float cronometro = 0f;
    public float tempoAtaque = 0.5f;
    void Start()
    {
    
    }

    public void mover(Transform alvo,int codigoExercito)
    {
        int exercito = localExercito[codigoExercito].childCount/2;
        for(int i = exercito; i > 0 ; i--)
        {
            //localExercito[codigoExercito].GetChild(i).position = alvo.position;
            //localExercito[codigoExercito].GetChild(i).parent = alvo.GetComponent<Planeta>().localExercito[codigoExercito];
            localExercito[codigoExercito].GetChild(i).GetComponent<Nave>().seguirAlvo(alvo.GetComponent<Planeta>().localExercito[codigoExercito]);

        }

        //textoUI.text = localExercito[partida.planetas[indicePlaneta].dono].childCount.ToString();
    }

    public void mudarTime(int novoDono)
    {
        partida.planetas[indicePlaneta].dono = novoDono;
        ObjJogador jogador = partida.jogadores[novoDono];

        textoUI.color = jogador.cor;
        this.gameObject.transform.GetComponent<MeshRenderer>().material.color = jogador.cor;
        partida.jogadores[novoDono].totalMaximoExercito += partida.planetas[indicePlaneta].maximoExercito;
    }

    public void configurarPlaneta(int indice, Partida partidaNova)
    {
        indicePlaneta = indice;
        partida = partidaNova;

        ObjPlaneta planeta = partida.planetas[indicePlaneta];
        
        for(int i = 0; i < partida.jogadores.Count; i++)
        {
            GameObject exercitoNovo = Instantiate(exercitoPrefab,transform.position,transform.rotation);

            exercitoNovo.transform.name = "exercito "+partida.jogadores[i].codigo.ToString()+" "+partida.jogadores[i].nome;
            exercitoNovo.transform.parent = orbita;
            localExercito.Add(exercitoNovo.transform);
        }
        if(planeta.dono>-1)
        {
            ObjJogador jogador = partida.jogadores[planeta.dono];

            textoUI.color = jogador.cor;
            this.gameObject.transform.GetComponent<MeshRenderer>().material.color = jogador.cor;
            partida.jogadores[planeta.dono].totalMaximoExercito += planeta.maximoExercito;
        }
        textoUI.text = planeta.maximoExercito.ToString();
        

    }

    void Update()
    {
        List<ObjExercito> qtNaves=new List<ObjExercito>();

        orbita.Rotate(eixoRotacao * velocidadeRotacao * Time.deltaTime);
        letreiroExercicitos.text="";
        for(int i=0; i < localExercito.Count; i++)
        {
            if (localExercito[i].childCount > 0)
                {
                ObjExercito qtNave = new ObjExercito();
                qtNave.dono = i;
                qtNave.tamanho = localExercito[i].childCount;
                qtNaves.Add(qtNave);
                letreiroExercicitos.text+=qtNave.dono+": "+qtNave.tamanho+"\n";
            }
        }
        if (qtNaves.Count >= 2)
        {
            emCombate = true;
        }
        else
        {
            if(qtNaves.Count==1){
                if(qtNaves[0].dono != partida.planetas[indicePlaneta].dono)
                {
                    ocupado = true;
                }
            }
            else
            {
                ocupado = false;
            }
            emCombate = false;
        }
        if (emCombate)
        {
            cronometro+=Time.deltaTime;
            if (cronometro > tempoAtaque)
            {
                cronometro = 0;
                for(int i=0; i < qtNaves.Count; i++)
                {
                    Destroy(localExercito[qtNaves[i].dono].GetChild(0).gameObject);
                    partida.jogadores[qtNaves[i].dono].totalExercito--;
                    //qtNaves[i].tamanho-=1;
                    //if(qtNaves[i].tamanho == 0)
                    //{
                    //    qtNaves.Remove(qtNaves[i]);
                    //}

                }

                //textoUI.text = localExercito[partida.planetas[indicePlaneta].dono].childCount.ToString();
            }
        }
    }

    public void criarNave()
    {
        if(emCombate || ocupado)
        {
            return;
        }
        GameObject novaNave = Instantiate(navePrefab,this.gameObject.transform.position,this.gameObject.transform.rotation);
            
        ObjJogador jogador = partida.jogadores[partida.planetas[indicePlaneta].dono];

        novaNave.transform.GetComponent<Nave>().definirTime(jogador);
        novaNave.transform.parent = localExercito[jogador.codigo];
        
        partida.jogadores[jogador.codigo].totalExercito++;
        //textoUI.text = localExercito[partida.planetas[indicePlaneta].dono].childCount.ToString();
    }

}
