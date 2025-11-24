# Micrófono y Cámara
## Micrófono
Para hacer que el humanoide reproduzca un sonido, se ha añadido un Audio Source al objeto y el script [Humanoide1.cs](scripts/Humanoide1.cs). En el script, cuando se lanza el evento de que el cubo ha tocado al humanoide, se reproduce un sonido predefinido.

![Ejercicio1](https://github.com/user-attachments/assets/d467bec7-ffbb-44e5-8bd4-7f9bc34aa047)

Para la grabación y reproducción de audio, se ha creado un objeto vacío, al que se agregaron como componentes un Audio Source (con la opción Play On Awake desactivada) para poder reproducir el audio grabado, y el script [Recorder.cs](scripts/Recorder.cs). Cuando se pulsa la tecla R, empieza a grabar el audio del micrófono, y al volver a pulsarla, se detiene la grabación y se reproduce el audio grabado.

![Ejercicio2](https://github.com/user-attachments/assets/57e83e10-f102-42e7-b283-027510aeb144)

## Cámara
Se ha creado un plano que servirá como pantalla para mostrar lo que graba la cámara. Se le añadió el script [Pantalla.cs](scripts/Pantalla.cs). Lo que hace es usar la primera cámara que se encuentre. Para iniciar la cámara se pulsa la tecla S; para pausar la cámara, se pulsa la tecla P; para parar la cámara, se pulsa la tecla X; y para hacer una captura se pulsa la tecla F. Para poder hacer la captura la cámara tiene que estar funcionando y la imagen se guarda en una carpeta capturas del proyecto.

![Ejercicio3](https://github.com/user-attachments/assets/39ac4c25-3d0b-4930-b650-96846f623928)