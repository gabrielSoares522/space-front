using UnityEngine;
using Unity.Netcode;
public class Nave : NetworkBehaviour
{
    public int dono;
    float raio = -1f;
    bool seguindo = false;
    Transform novoLocalExercito;
    Vector3 antigoLocal;

    void Start()
    {
        Transform corpo = this.gameObject.transform.GetChild(0);
        raio = 0.55f+Random.value;
        corpo.localPosition = new Vector3(raio, 0, 0);
        float rot = Random.value*360;
        
        transform.Rotate(new Vector3(0, rot,0));
    }

    void Update()
    {
        if (seguindo)
        {
            if (Vector3.Distance(transform.position, novoLocalExercito.position) < 0.2)
            {
                transform.position = novoLocalExercito.position;
                transform.parent = novoLocalExercito;
                seguindo = false;
            }
            Vector3 direcao = (novoLocalExercito.position-antigoLocal)/Vector3.Distance(antigoLocal, novoLocalExercito.position);
            
            transform.Translate(direcao*2*Time.deltaTime,Space.World);
            
        }
    }

    public void seguirAlvo(Transform localExercito)
    {
        seguindo = true;
        transform.parent = null;
        novoLocalExercito = localExercito;
        antigoLocal = transform.position;


    }
    public void definirTime(Jogador jogador)
    {
        dono = jogador.codigo;

        this.gameObject.transform.name = "nave "+jogador.codigo+" "+jogador.nome;
        Transform corpo = this.gameObject.transform.GetChild(0);
        Transform calda = corpo.GetChild(0);
        var main = corpo.GetComponent<ParticleSystem>().main;
        main.startColor  = jogador.cor;
        calda.GetComponent<TrailRenderer>().GetComponent<Renderer>().material.color = jogador.cor;
    }
}
