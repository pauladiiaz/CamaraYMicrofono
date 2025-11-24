using UnityEngine;
using UnityEngine.InputSystem;

public class Recorder : MonoBehaviour
{
    private AudioSource audioSource;
    private string micDevice;

    private bool isRecording = false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        if (Microphone.devices.Length > 0)
        {
            micDevice = Microphone.devices[0];
            Debug.Log("Micrófono detectado: " + micDevice);
        }
        else
        {
            Debug.LogError("No se detecta ningún micrófono");
        }
    }

    void Update()
    {
        // Pulsar R
        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            if (!isRecording)
            {
                StartRecording();
            }
            else
            {
                StopRecordingAndPlay();
            }
        }
    }

    void StartRecording()
    {
        if (micDevice == null) return;

        Debug.Log("Comenzando grabación");

        // Graba máximo 10 segundos (puedes poner más)
        audioSource.clip = Microphone.Start(micDevice, false, 10, 44100);

        isRecording = true;
    }

    void StopRecordingAndPlay()
    {
        Debug.Log("Grabación detenida. Reproduciendo audio");

        // Detener el micrófono
        Microphone.End(micDevice);
        isRecording = false;

        // Reproducir lo que se grabó
        audioSource.Play();
    }
}
