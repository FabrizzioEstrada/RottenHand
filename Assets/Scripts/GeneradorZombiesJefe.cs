
using UnityEngine;
using System.Collections.Generic;

public class GeneradorZombiesJefe : MonoBehaviour
{
    [Header("Prefab del zombie normal")]
    public GameObject prefabZombie;

    [Header("Configuracion del Spawn")]
    public float tiempoEntreOleadas = 10f;
    public float distanciaSpawn = 3f;
    public float alturaSpawn = 0f;
    public int maximoZombies = 4;

    private float temporizador;

    private List<GameObject> zombiesGenerados =
        new List<GameObject>();

    private void OnEnable()
    {
        temporizador = tiempoEntreOleadas;
    }

    private void Update()
    {
        zombiesGenerados.RemoveAll(zombie => zombie == null);

        temporizador -= Time.deltaTime;

        if (temporizador <= 0f)
        {
            GenerarZombie(-1);
            GenerarZombie(1);

            temporizador = tiempoEntreOleadas;
        }
    }

    private void GenerarZombie(int lado)
    {
        if (prefabZombie == null)
            return;

        if (zombiesGenerados.Count >= maximoZombies)
            return;

        Vector3 posicion = transform.position +
            new Vector3(
                distanciaSpawn * lado,
                alturaSpawn,
                0f
            );

        GameObject nuevoZombie = Instantiate(
            prefabZombie,
            posicion,
            Quaternion.identity
        );

        zombiesGenerados.Add(nuevoZombie);
    }
}
