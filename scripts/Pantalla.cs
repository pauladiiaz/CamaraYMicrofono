using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using System.IO;

public class TV : MonoBehaviour
{
    private Material tvMaterial;          
    private WebCamTexture webcamTexture;  
    private string savePath;              
    private int captureCounter = 1;

    void Start()
    {
        tvMaterial = GetComponent<Renderer>().material;

        if (WebCamTexture.devices.Length == 0)
        {
            Debug.LogError("NO hay cámaras disponibles.");
            return;
        }

        // Mostrar todas las cámaras
        foreach (var cam in WebCamTexture.devices)
        {
            Debug.Log("Cámara detectada: " + cam.name);
        }

        // Usar la primera cámara
        string camName = WebCamTexture.devices[0].name;
        Debug.Log("Usando cámara: " + camName);

        webcamTexture = new WebCamTexture(camName);

        savePath = Application.dataPath + "/Capturas/";
        if (!Directory.Exists(savePath))
            Directory.CreateDirectory(savePath);
    }

    void Update()
    {
        // S → Start
        if (Keyboard.current.sKey.wasPressedThisFrame)
        {
            webcamTexture.Play();
            tvMaterial.mainTexture = webcamTexture;
            Debug.Log("Cámara iniciada");
        }

        // P → Pause
        if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            webcamTexture.Pause();
            Debug.Log("Cámara pausada");
        }

        // X → Stop
        if (Keyboard.current.xKey.wasPressedThisFrame)
        {
            webcamTexture.Stop();
            Debug.Log("Cámara detenida");
        }

        // F → Foto
        if (Keyboard.current.fKey.wasPressedThisFrame)
        {
            CapturePhoto();
        }
    }

    void CapturePhoto()
    {
        if (webcamTexture == null || !webcamTexture.isPlaying)
        {
            Debug.LogWarning("No se puede hacer foto: la cámara no está activa.");
            return;
        }

        Texture2D snapshot = new Texture2D(webcamTexture.width, webcamTexture.height);
        snapshot.SetPixels(webcamTexture.GetPixels());
        snapshot.Apply();

        string filename = savePath + "captura_" + captureCounter + ".png";
        File.WriteAllBytes(filename, snapshot.EncodeToPNG());

        Debug.Log("Foto guardada en: " + filename);

        captureCounter++;
    }
}
