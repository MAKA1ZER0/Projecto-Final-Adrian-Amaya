using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerRaycaster : MonoBehaviour
{
    public GameObject missilePrefab;
    public float rayLength = 20;
    public float missileCooldown = 1.5f;
    public LayerMask validMissileLayers;

    public bool rayCastCooldown = false;

    public List<Transform> missileTargets = new List<Transform>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public IEnumerator MissileCooldown(float duration)
    {
        rayCastCooldown = true;
        yield return new WaitForSeconds(duration);
        rayCastCooldown = false;
        
    }

    public void FireMissiles()
    {
        if(missileTargets.Count > 0
            && rayCastCooldown == false)
        { 
        StartCoroutine("MissileCooldown", missileCooldown);
        //Solo se dispara si hay targets.
        for(int i = missileTargets.Count  -1; i >= 0; i--)
        {
            GameObject newMissile = Instantiate(missilePrefab, transform.position,Quaternion.identity);
            newMissile.GetComponent<HomingMissile>().missileTarget
                = missileTargets[i];
            //All disparar un misil, se quita el target de la lista.
            missileTargets.Remove(missileTargets[i]);
        }
        missileTargets.Clear();
        }


    }
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        FireMissiles();

        if (rayCastCooldown == false)
        { 

        Ray ray = new Ray(transform.position, transform.forward);
        //La longitud del raycast va en Physics.Raycast,
        //Esta es solo la "direccion del raycast"

        //Los resultados del hit
        RaycastHit hit;

        // Dispara raycast until RayLength
        //validMissileLayers hara que solo choque con ese layer
        if (Physics.Raycast(ray, out hit,rayLength,validMissileLayers))
        { //Si choca con un enemigo...
         //   Debug.Log("Toco al enemy: " + hit.collider.gameObject.name);///
            //Podemos dibujar una linea si choca
            Debug.DrawLine(ray.origin, hit.point, Color.red);

                if (missileTargets.Contains(hit.transform))
                {
                    //Si ya esta no se agrega, si no se agrega
                }
                else
                {
                    missileTargets.Add(hit.transform);
                }
        }
        else
        {
            //y otra linea si no choca
            Debug.DrawRay(transform.position,
            transform.forward * rayLength,
            Color.blue);
        }


        }// end cooldown If
    }
}
