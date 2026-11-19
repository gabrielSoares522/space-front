using UnityEngine;

public class nave : MonoBehaviour
{
    float raio = -1f;
    bool orbitando = true;
    void Start()
    {
        Transform corpo = this.gameObject.transform.GetChild(0);
        raio = 0.55f+Random.value;
        corpo.localPosition = new Vector3(raio, 0, 0);
        float rot = Random.value*360;
        
        transform.Rotate(new Vector3(0, rot,0));
    }
[Header("Configurações de Rotação")]
    public float velocidadeRotacao = 1f;

    public Vector3 eixoRotacao = new Vector3(0, 1, 0);

    void Update()
    {
    }

    public void alterarCor(Color novaCor)
    {
        Transform corpo = this.gameObject.transform.GetChild(0);
        Transform calda = corpo.GetChild(0);
        var main = corpo.GetComponent<ParticleSystem>().main;
        main.startColor  = novaCor;
        calda.GetComponent<TrailRenderer>().GetComponent<Renderer>().material.color = novaCor;
        print(novaCor);
    }
}
