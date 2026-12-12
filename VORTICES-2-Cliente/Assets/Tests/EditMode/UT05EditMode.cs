using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

// UT05: Lectura y validación del archivo parameters.json.
// Replica la estructura LauncherSessionConfig y las validaciones de LauncherBridge.
public class UT05EditMode
{
    [Serializable]
    private class ConfigPrueba
    {
        public string targetEnvironment = "";
        public string sessionName = "";
        public int    userId      = 0;
        public List<string> audioPaths = new List<string>();
        public int   configLevel        = 4;
        public float emitterMinDistance = 1f;
        public float emitterMaxDistance = 12f;
        public bool  isOnlineSession    = false;
    }

    [Test]
    public void JsonValidoSeLeeCorrectamente()
    {
        string json = "{\"targetEnvironment\":\"Sala\",\"sessionName\":\"Prueba\",\"userId\":3," +
                      "\"audioPaths\":[\"a.wav\",\"b.mp3\"],\"configLevel\":5}";

        ConfigPrueba config = Leer(json);

        Assert.IsNotNull(config);
        Assert.AreEqual("Sala", config.targetEnvironment);
        Assert.AreEqual("Prueba", config.sessionName);
        Assert.AreEqual(3, config.userId);
        Assert.AreEqual(2, config.audioPaths.Count);
        Assert.AreEqual(5, config.configLevel);
        Assert.IsTrue(EsValida(config));
    }

    [Test]
    public void JsonMalformadoEsRechazado()
    {
        string json = "{\"targetEnvironment\":\"Sala\", \"sessionName\": ";

        Assert.IsNull(Leer(json));
    }

    [Test]
    public void SesionSinNombreEsRechazada()
    {
        string json = "{\"targetEnvironment\":\"Museum\",\"sessionName\":\"\"}";

        Assert.IsFalse(EsValida(Leer(json)));
    }

    [Test]
    public void CamposFaltantesTomanValoresPorDefecto()
    {
        string json = "{\"targetEnvironment\":\"Sala\",\"sessionName\":\"Prueba\"}";

        ConfigPrueba config = Leer(json);

        Assert.AreEqual(4, config.configLevel);
        Assert.AreEqual(12f, config.emitterMaxDistance, 0.001f);
        Assert.IsFalse(config.isOnlineSession);
    }

    [Test]
    public void ValoresFueraDeRangoSeAjustan()
    {
        string json = "{\"configLevel\":9,\"emitterMinDistance\":5,\"emitterMaxDistance\":2}";

        ConfigPrueba config = Leer(json);

        // Mismos ajustes que LauncherBridge.ApplyAudioConfig
        int   nivel  = Mathf.Clamp(config.configLevel, 1, 6);
        float minDis = Mathf.Max(0f, config.emitterMinDistance);
        float maxDis = Mathf.Max(minDis + 0.01f, config.emitterMaxDistance);

        Assert.AreEqual(6, nivel);
        Assert.Greater(maxDis, minDis);
    }

    // Copia de la lectura de LauncherBridge (try/catch + JsonUtility)
    private ConfigPrueba Leer(string json)
    {
        try   { return JsonUtility.FromJson<ConfigPrueba>(json); }
        catch { return null; }
    }

    // Copia de la validación de LauncherBridge
    private bool EsValida(ConfigPrueba config)
    {
        if (config == null) return false;

        bool requiereNombre = config.targetEnvironment == "Sala" ||
                              config.targetEnvironment == "Museum" ||
                              config.targetEnvironment == "Circular";

        return !requiereNombre || !string.IsNullOrEmpty(config.sessionName);
    }
}
