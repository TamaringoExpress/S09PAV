using System;
using UnityEngine;

public class Parallax : MonoBehaviour
{
    //la camara que vamos a seguir
    [SerializeField]private Transform targetCamera;

    //->que ran rapido se mueve el este objeto en relacion a mi camara
    [SerializeField, Range(0, 1)] private float efectoParallax;

    [SerializeField]
    private float longituSprite;
    private float posicionInicial;
    void Start()
    {
        posicionInicial = transform.position.x;
    }

    private void LateUpdate()
    {
        float distanciaParallax = targetCamera.position.x * efectoParallax;
        transform.position = new Vector3(posicionInicial + distanciaParallax, transform.position.y, transform.position.z);

        float distanciaTemporal = targetCamera.position.x * (1 - efectoParallax);

        if (distanciaTemporal > posicionInicial + longituSprite)
        {
            posicionInicial += longituSprite;
        }
        else if (distanciaTemporal < posicionInicial - longituSprite)
        {
            posicionInicial -= longituSprite;
        }
    }
}