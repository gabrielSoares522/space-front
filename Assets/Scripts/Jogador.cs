using UnityEditor;
using UnityEngine;

public class jogador : MonoBehaviour
{
    public int codigoJogador;
    Camera cam;
    public LayerMask mask;

    Transform planeta;
    Transform alvo;

    void Start()
    {
        cam = Camera.main;    
    }

    void Update()
    {
        //Vector3 mousePos = Input.mousePosition;
        //mousePos.z = 100f;
        //mousePos = cam.ScreenToWorldPoint(mousePos);
        //Debug.DrawRay(transform.position,mousePos-transform.position,Color.blue);

        /*if (Input.GetMouseButtonDown(0) && planeta == null)
        {
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if(Physics.Raycast(ray, out hit, 100)) {
                planeta = hit.transform;
            }
        }*/
        if (Input.GetMouseButton(0))
        {
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            if(Physics.Raycast(ray, out hit, 100))
            {
                if(hit.transform.name != "background")
                {
                    if(planeta== null)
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
                    if(alvo != null)
                    {
                        Debug.DrawLine(planeta.position,alvo.position,Color.blue);                        
                    }else
                    {
                        Debug.DrawLine(planeta.position,hit.point,Color.blue);
                    }
                }
            }
        }
        if (Input.GetMouseButtonUp(0))
        {
            if(planeta != null && alvo != null){
                Planeta script = planeta.GetComponent<Planeta>();

                script.mover(alvo,codigoJogador);
            }
            planeta = null;
            alvo = null;
        }

        
    }
}
