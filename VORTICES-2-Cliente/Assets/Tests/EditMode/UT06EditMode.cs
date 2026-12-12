using NUnit.Framework;
using System.Collections.Generic;

// UT06: Filtrado de emisores por sala habilitada.
// Replica la lógica de AudioRoomFilter.IsRoomEnabled y sus métodos de configuración.
public class UT06EditMode
{
    private bool filtroActivo;
    private bool todasLasSalas;
    private List<int> salasHabilitadas;

    [SetUp]
    public void Setup()
    {
        filtroActivo     = true;
        todasLasSalas    = false;
        salasHabilitadas = new List<int>();
    }

    [Test]
    public void FiltroDesactivadoPermiteTodasLasSalas()
    {
        filtroActivo = false;

        Assert.IsTrue(SalaHabilitada(1));
        Assert.IsTrue(SalaHabilitada(5));
    }

    [Test]
    public void SoloSuenanLasSalasSeleccionadas()
    {
        salasHabilitadas = new List<int> { 1, 3 };

        Assert.IsTrue(SalaHabilitada(1));
        Assert.IsTrue(SalaHabilitada(3));
        Assert.IsFalse(SalaHabilitada(2));
    }

    [Test]
    public void EmisorSinSalaAsignadaNoSuena()
    {
        salasHabilitadas = new List<int> { 1, 2, 3 };

        Assert.IsFalse(SalaHabilitada(-1));
    }

    [Test]
    public void HabilitarYDeshabilitarSalaEnEjecucion()
    {
        // Mismo comportamiento que EnableRoom / DisableRoom
        salasHabilitadas.Add(4);
        Assert.IsTrue(SalaHabilitada(4));

        salasHabilitadas.Remove(4);
        Assert.IsFalse(SalaHabilitada(4));
    }

    [Test]
    public void HabilitarTodasLasSalasIgnoraLaLista()
    {
        todasLasSalas = true;

        Assert.IsTrue(SalaHabilitada(7));
    }

    // Copia de la lógica de AudioRoomFilter.IsRoomEnabled
    private bool SalaHabilitada(int roomId)
    {
        if (!filtroActivo) return true;
        if (todasLasSalas) return true;
        return roomId > 0 && salasHabilitadas != null && salasHabilitadas.Contains(roomId);
    }
}
