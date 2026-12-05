
using UnityEngine;

public static class DatosPartida
{
    public static bool tieneDatos = false;

    public static bool tieneCuchillo = false;
    public static int cantidadBotiquines = 0;

    public static Sprite imagenCuchillo;
    public static Sprite imagenBotiquin;

    public static string armaActual = "Puno";

    public static void Reiniciar()
    {
        tieneDatos = false;

        tieneCuchillo = false;
        cantidadBotiquines = 0;

        imagenCuchillo = null;
        imagenBotiquin = null;

        armaActual = "Puno";
    }
}
