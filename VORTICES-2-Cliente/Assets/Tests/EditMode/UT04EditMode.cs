using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

// UT04: Asignación aleatoria reproducible mediante semilla.
// Replica el shuffle Fisher-Yates con System.Random(seed) usado en
// SessionManager.AssignUserAudioCoroutine para asignar audios a objetos.
public class UT04EditMode
{
    private List<string> objetos;

    [SetUp]
    public void Setup()
    {
        // Prefabs del entorno Sala (SalaFurniturePlacerConfig), distribuidos en dos salas
        objetos = new List<string>
        {
            "chair_Sala1", "RoundTable_Sala1", "3Seat2_Sala1",
            "BigCloset_Sala1", "MirrorComode_Sala1", "80sTelevision_Sala1",
            "chair_Sala2", "RoundTable_Sala2", "3Seat2_Sala2",
            "BigCloset_Sala2", "MirrorComode_Sala2", "80sTelevision_Sala2"
        };
    }

    [Test]
    public void MismaSemillaGeneraMismaAsignacion()
    {
        List<string> resultadoA = Shuffle(objetos, 12345);
        List<string> resultadoB = Shuffle(objetos, 12345);

        CollectionAssert.AreEqual(resultadoA, resultadoB);
    }

    [Test]
    public void DistintaSemillaGeneraDistintaAsignacion()
    {
        List<string> resultadoA = Shuffle(objetos, 12345);
        List<string> resultadoB = Shuffle(objetos, 54321);

        CollectionAssert.AreNotEqual(resultadoA, resultadoB);
    }

    [Test]
    public void AsignacionNoRepiteNiPierdeObjetos()
    {
        List<string> resultado = Shuffle(objetos, 12345);

        Assert.AreEqual(objetos.Count, resultado.Distinct().Count());
        CollectionAssert.AreEquivalent(objetos, resultado);
    }

    // Copia de la lógica de SessionManager (Fisher-Yates con semilla)
    private List<string> Shuffle(List<string> origen, int seed)
    {
        List<string> lista = new List<string>(origen);
        System.Random rng = seed >= 0 ? new System.Random(seed) : new System.Random();

        for (int i = lista.Count - 1; i > 0; i--)
        {
            int j = rng.Next(0, i + 1);
            string tmp = lista[i];
            lista[i] = lista[j];
            lista[j] = tmp;
        }
        return lista;
    }
}
