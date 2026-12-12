using NUnit.Framework;
using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// UT03: Inicialización correcta de los controladores de audio.
// Verifica sobre las escenas y clases reales del proyecto (vía reflexión, ya que
// el ensamblado de pruebas no referencia directamente al código del proyecto):
//  - SessionManager presente en la escena principal (Main Menu).
//  - AudioManager y AudioRoomFilter presentes en el entorno Sala, con 6 niveles.
//  - AudioManager se inicializa como instancia única (Singleton).
//  - SoundEmitter se crea con su AudioSource asociado.
public class UT03EditMode
{
    private const string EscenaPrincipal = "Assets/Scenes/Main Menu.unity";
    private const string EscenaSala      = "Assets/Scenes/Sala Environment/Sala Environment.unity";

    private Type tipoSessionManager;
    private Type tipoAudioManager;
    private Type tipoAudioRoomFilter;
    private Type tipoSoundEmitter;

    private GameObject objetoPrueba;

    [SetUp]
    public void Setup()
    {
        tipoSessionManager  = BuscarTipo("Vortices.SessionManager");
        tipoAudioManager    = BuscarTipo("Vortices.AudioManager");
        tipoAudioRoomFilter = BuscarTipo("Vortices.AudioRoomFilter");
        tipoSoundEmitter    = BuscarTipo("Vortices.SoundEmitter");
    }

    [TearDown]
    public void TearDown()
    {
        if (objetoPrueba != null)
            UnityEngine.Object.DestroyImmediate(objetoPrueba);

        // Limpiar el Singleton para no afectar a otras pruebas
        if (tipoAudioManager != null)
            tipoAudioManager.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static)
                            ?.SetValue(null, null);
    }

    [Test]
    public void ClasesDeAudioExistenEnElProyecto()
    {
        Assert.IsNotNull(tipoSessionManager,  "No se encontró la clase SessionManager");
        Assert.IsNotNull(tipoAudioManager,    "No se encontró la clase AudioManager");
        Assert.IsNotNull(tipoAudioRoomFilter, "No se encontró la clase AudioRoomFilter");
        Assert.IsNotNull(tipoSoundEmitter,    "No se encontró la clase SoundEmitter");
    }

    [Test]
    public void SessionManagerPresenteEnEscenaPrincipal()
    {
        ConEscena(EscenaPrincipal, escena =>
        {
            Assert.IsNotNull(BuscarComponente(escena, tipoSessionManager),
                             "SessionManager no está presente en Main Menu");
        });
    }

    [Test]
    public void AudioManagerPresenteYConfiguradoEnEntornoSala()
    {
        ConEscena(EscenaSala, escena =>
        {
            Component audioManager = BuscarComponente(escena, tipoAudioManager);
            Assert.IsNotNull(audioManager, "AudioManager no está presente en Sala Environment");

            Assert.IsNotNull(audioManager.GetComponent(tipoAudioRoomFilter),
                             "AudioRoomFilter no está junto al AudioManager");

            IList perfiles = ObtenerPerfiles(audioManager);
            Assert.AreEqual(6, perfiles.Count, "El AudioManager debe tener 6 niveles de inmersión");
        });
    }

    [Test]
    public void AudioManagerSeInicializaComoInstanciaUnica()
    {
        objetoPrueba = new GameObject("AudioManager_Prueba");
        Component audioManager = objetoPrueba.AddComponent(tipoAudioManager);

        // En EditMode Unity no ejecuta Awake(), por lo que se invoca manualmente
        tipoAudioManager.GetMethod("Awake", BindingFlags.Instance | BindingFlags.NonPublic)
                        .Invoke(audioManager, null);

        object instancia = tipoAudioManager
            .GetProperty("Instance", BindingFlags.Public | BindingFlags.Static)
            .GetValue(null);

        Assert.AreSame(audioManager, instancia, "AudioManager.Instance no quedó inicializado");
        Assert.AreEqual(6, ObtenerPerfiles(audioManager).Count,
                        "AudioManager no cargó los 6 niveles por defecto");
    }

    [Test]
    public void SoundEmitterSeCreaConSuAudioSource()
    {
        objetoPrueba = new GameObject("SoundEmitter_Prueba");
        Component emisor = objetoPrueba.AddComponent(tipoSoundEmitter);

        Assert.IsNotNull(emisor, "No se pudo crear el SoundEmitter");
        Assert.IsNotNull(objetoPrueba.GetComponent<AudioSource>(),
                         "SoundEmitter no tiene AudioSource asociado");
    }

    //  Utilidades

    private static Type BuscarTipo(string nombreCompleto)
    {
        return AppDomain.CurrentDomain.GetAssemblies()
                        .Select(a => a.GetType(nombreCompleto))
                        .FirstOrDefault(t => t != null);
    }

    private static Component BuscarComponente(Scene escena, Type tipo)
    {
        foreach (GameObject raiz in escena.GetRootGameObjects())
        {
            Component c = raiz.GetComponentInChildren(tipo, true);
            if (c != null) return c;
        }
        return null;
    }

    private IList ObtenerPerfiles(Component audioManager)
    {
        return (IList)tipoAudioManager.GetField("acousticProfiles").GetValue(audioManager);
    }

    // Abre la escena de forma aditiva (sin cerrar la del usuario) y la cierra al terminar.
    // Si la escena ya estaba abierta, se usa tal cual y no se cierra.
    private static void ConEscena(string ruta, Action<Scene> prueba)
    {
        Scene escena = SceneManager.GetSceneByPath(ruta);
        bool abiertaPorPrueba = !(escena.IsValid() && escena.isLoaded);

        if (abiertaPorPrueba)
            escena = EditorSceneManager.OpenScene(ruta, OpenSceneMode.Additive);

        try
        {
            prueba(escena);
        }
        finally
        {
            if (abiertaPorPrueba)
                EditorSceneManager.CloseScene(escena, true);
        }
    }
}
