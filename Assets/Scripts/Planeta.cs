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
    public int maximoExercito=60;
    public int dono;
    public float vida=0;
    public Vector2 posicao;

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
    [SerializeField] public TMP_Text letreiroVida;

    public Transform orbita;
    
    [Header("Configurações de Rotação")]
    public float velocidadeRotacao;

    public Vector3 eixoRotacao = new Vector3(0, 1, 0);
    public float cronometro = 0f;
    public float tempoAtaque = 0.5f;
    void Start()
    {
    
    }

    public void mover(Transform alvo,int codigoExercito,float percentualExercito = 0.5f)
    {
        int exercito = (int)(localExercito[codigoExercito].childCount*percentualExercito);
        for(int i = exercito-1; i >= 0 ; i--)
        {
            //localExercito[codigoExercito].GetChild(i).position = alvo.position;
            //localExercito[codigoExercito].GetChild(i).parent = alvo.GetComponent<Planeta>().localExercito[codigoExercito];
            localExercito[codigoExercito].GetChild(i).GetComponent<Nave>().seguirAlvo(alvo.GetComponent<Planeta>().localExercito[codigoExercito]);

        }

        //textoUI.text = localExercito[dono].childCount.ToString();
    }

    public void mudarTime(int novoDono)
    {
        if(novoDono == -1)
        {
            
            partida.jogadores[dono].totalMaximoExercito -= maximoExercito;
            textoUI.color = Color.gray;
            this.gameObject.transform.GetComponent<MeshRenderer>().material.color = Color.gray;
        }
        else
        {
            Jogador jogador = partida.jogadores[novoDono];

            textoUI.color = jogador.cor;
            this.gameObject.transform.GetComponent<MeshRenderer>().material.color = jogador.cor;
            partida.jogadores[novoDono].totalMaximoExercito += maximoExercito;
        }
        dono = novoDono;
    }

    public void configurarPlaneta(int indice,int novoDono,int novoExercitoMaximo, Partida partidaNova)
    {
        indicePlaneta = indice;
        dono = novoDono;
        maximoExercito = novoExercitoMaximo;
        partida = partidaNova;
        
        for(int i = 0; i < partida.jogadores.Count; i++)
        {
            GameObject exercitoNovo = Instantiate(exercitoPrefab,transform.position,transform.rotation);

            exercitoNovo.transform.name = "exercito "+i.ToString()+" "+partida.jogadores[i].nome;
            exercitoNovo.transform.parent = orbita;
            localExercito.Add(exercitoNovo.transform);
        }
        if(dono==-1)
        {
            textoUI.color = Color.gray;
            this.gameObject.transform.GetComponent<MeshRenderer>().material.color = Color.gray;
            vida = 0;
        }
        else
        {
            vida = 100;
            Jogador jogador = partida.jogadores[dono];

            textoUI.color = jogador.cor;
            this.gameObject.transform.GetComponent<MeshRenderer>().material.color = jogador.cor;
            partida.jogadores[dono].totalMaximoExercito += maximoExercito;
        }
        textoUI.text = maximoExercito.ToString();
        letreiroVida.text = vida.ToString();
        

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
            ocupado = false;
        }
        else
        {
            if(qtNaves.Count==1)
            {
                if(qtNaves[0].dono != dono)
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
                }
            }
        }
        if (ocupado)
        {
            float velocidadeOcupacao = Time.deltaTime*qtNaves[0].tamanho/15;
            
            if (dono == -1)
            {
                if(vida < 100)
                {
                    vida +=velocidadeOcupacao;
                    letreiroVida.text = vida.ToString("00");
                }
                else
                {
                    mudarTime(qtNaves[0].dono);
                    ocupado = false;
                }
            }
            else
            {
                if(vida > 0)
                {
                    vida -=velocidadeOcupacao;
                    letreiroVida.text = vida.ToString("00");
                }
                else
                {
                    mudarTime(-1);
                }
            }
        }
    }

    public void criarNave()
    {
        if(emCombate || ocupado)
        {
            return;
        }
        Jogador jogador = partida.jogadores[dono];
        if(jogador.totalExercito>= jogador.totalMaximoExercito)
        {
            return;
        }
        GameObject novaNave = Instantiate(navePrefab,this.gameObject.transform.position,this.gameObject.transform.rotation);   

        novaNave.transform.GetComponent<Nave>().definirTime(jogador);
        novaNave.transform.parent = localExercito[dono];
        
        partida.jogadores[dono].totalExercito++;
    }

}
