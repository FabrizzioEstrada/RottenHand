
using UnityEngine;

public class MusicaFinJefe : MonoBehaviour
{
    private void OnDestroy()
    {
        if (MusicaFondo.instancia != null)
        {
            MusicaFondo.instancia.DetenerMusica();
        }
    }
}
