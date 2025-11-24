using UnityEngine;
using System;

public class Humanoide1 : MonoBehaviour
{
  public AudioSource audioSource;
  public AudioClip sonido;
  private void Start()
  {
    if (audioSource == null)
        audioSource = GetComponent<AudioSource>();
  ColisionCuboHumanoide.OnTocaHumanoide1 += Sonido;
  }

  private void OnDestroy()
  {
    ColisionCuboHumanoide.OnTocaHumanoide1 -= Sonido;
  }

  private void Sonido()
  {
    if (audioSource == null)
      audioSource = GetComponent<AudioSource>();

    if (audioSource != null && sonido != null)
      audioSource.PlayOneShot(sonido);
  }
}