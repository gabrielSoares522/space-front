using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class Jogador : MonoBehaviour
{
    public int codigo;
    public string nome;
    public Color cor;
    public int totalExercito;
    public int totalMaximoExercito;
    
    private Camera cam;
    private Transform planeta;
    private Transform alvo;

    private Slider barraExercito;

    // New Input System
    private Mouse mouse;

    private bool clicando = false;

    void Start()
    {
        GameObject.FindGameObjectWithTag("barraExercito").GetComponent<Slider>().interactable =true;

        barraExercito = GameObject.FindGameObjectWithTag("barraExercito").GetComponent<Slider>();

        cam = GetComponentInChildren<Camera>();
        //cam = Camera.main;
        mouse = Mouse.current;
    }

    void Update()
    {
        if (mouse == null)
            return;

        // Detecta o clique inicial
        if (mouse.leftButton.wasPressedThisFrame)
        {
            clicando = true;
        }

        // Detecta o botão pressionado
        if (mouse.leftButton.isPressed && clicando)
        {
            SelecionarPlaneta();
        }

        // Detecta quando o botão é solto
        if (mouse.leftButton.wasReleasedThisFrame)
        {
            FinalizarSelecao();
            clicando = false;
        }
    }

    void SelecionarPlaneta()
    {
        Vector2 posicaoMouse = mouse.position.ReadValue();

        Ray ray = cam.ScreenPointToRay(posicaoMouse);

        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 100f))
        {
            if (hit.transform.name != "background")
            {
                if (planeta == null)
                {
                    planeta = hit.transform;
                }
                else
                {
                    alvo = hit.transform;
                }
            }
            else
            {
                alvo = null;
            }

            if (planeta != null)
            {
                if (alvo != null)
                {
                    Debug.DrawLine(
                        planeta.position,
                        alvo.position,
                        Color.blue
                    );
                }
                else
                {
                    Debug.DrawLine(
                        planeta.position,
                        hit.point,
                        Color.blue
                    );
                }
            }
        }
    }

    void FinalizarSelecao()
    {
        if (planeta != null && alvo != null)
        {
            Planeta script = planeta.GetComponent<Planeta>();

            if (script != null)
            {
                script.mover(
                    alvo,
                    codigo,
                    barraExercito.value
                );
            }
        }

        planeta = null;
        alvo = null;
    }
}

