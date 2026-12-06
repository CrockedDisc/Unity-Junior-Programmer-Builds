# Documento de diseño: "Atrapa la fruta"

Prototipo de conteo, ejercicio de la Misión 6 del trayecto Programador júnior de Unity Learn.

- **Fecha:** 2026-12-05
- **Motor:** Unity 6.6 (6000.6.11f1), Built-in Render Pipeline, Input Manager clásico
- **Punto de partida:** `Counter.unitypackage` del curso (script `Counter`, escena de ejemplo y dos materiales)

## 1. Concepto

Caen frutas del cielo y el jugador mueve una canasta para atraparlas en 30 segundos. El juego cuenta cuántas atrapa, cuántas se le caen al suelo y, al final, el porcentaje de acierto.

## 2. Qué se cuenta y cómo

| Qué | Dónde | Cómo |
|---|---|---|
| Frutas atrapadas | Script `Counter` en la canasta (`Box`) | `OnTriggerEnter` del collider *trigger* de la canasta suma 1 y actualiza el texto **Frutas atrapadas** |
| Frutas perdidas | `Fruta` + `ControlJuego` | Una fruta que choca con el suelo (tag `Suelo`) avisa a `ControlJuego`, que suma 1 al texto **Perdidas**, y la fruta desaparece |
| Tiempo | `ControlJuego` | Cuenta regresiva de 30 s en el texto **Tiempo** |
| Resultado | `ControlJuego` | Al terminar: "Atrapaste X de Y frutas (Z %)" |

## 3. Controles

- **Flechas ← → o A / D:** mover la canasta.
- **R:** jugar otra vez cuando termina la partida.

## 4. Elementos

- **Canasta:** el objeto `Box` del paquete, con sus 5 caras y su *trigger*. Se le agregó un Rigidbody cinemático para que empuje las frutas de dentro, y `ControlCanasta` (velocidad 10, límite ±8 en X). La cara delantera es semitransparente para que se vean las frutas.
- **Frutas:** tres prefabs (Manzana, Naranja, Limón). Son esferas de distinto tamaño y color, con Rigidbody, el tag `Fruta` y el script `Fruta`.
- **Generador:** `GeneradorFruta` deja caer una fruta al azar desde y = 14 en una X aleatoria de ±7.5. Empieza cada 1.2 s y el intervalo se acorta un 4 % por fruta, hasta 0.45 s.
- **Interfaz:** Canvas del paquete con 4 textos (`Text` de UI clásica): contador, perdidas, tiempo y mensaje final.

## 5. Cambios al script `Counter` original

1. Solo cuenta objetos con el tag `Fruta` y solo mientras dura la partida. Sin esto, las frutas que entraban después del tiempo cambiaban el contador, pero no el mensaje final (se vio en la primera prueba).
2. El texto dice "Frutas atrapadas: N" en lugar de "Count : N".
3. Tiene la propiedad `Total` para que `ControlJuego` lea el número final.

## 6. Diferencias con Unity 2020.3 que usa el curso

- El proyecto vacío creado desde la línea de comandos no trae el paquete **uGUI** (`com.unity.ugui`), y `Counter.cs` usa `UnityEngine.UI`. Se agregó `com.unity.ugui` 2.6.0.
- La fuente Arial integrada ya no existe en Unity 6; los textos usan `LegacyRuntime.ttf`.

## 7. Video

- **Archivo:** `media/atrapa-la-fruta/Atrapa_la_fruta_video_partida_completa.mp4` (1280×720, 30 fps, 35.5 s)
- **Contenido:** una partida completa, de 0 a 30 s, y la pantalla final ("Atrapaste 40 de 65 frutas (62 %)").
- **Cómo se grabó:** con el paquete oficial **Unity Recorder** 5.1.8, que viene incluido con el Editor. Primero se intentó grabar directo a MP4, pero el codificador hacía que el Play corriera a 1–6 cuadros por segundo; esa prueba se descartó. Por eso se grabó una secuencia JPG a 30 fps y después se pasó a MP4 con `UnityEditor.Media.MediaEncoder`.
- **Aclaración honesta:** en el video la canasta la mueve un **piloto automático de prueba** (`PilotoDemo.cs`), y no una persona. Solo existe en el Editor (`#if UNITY_EDITOR`) y no está en las builds. Sigue la fruta que va a caer primero, con la misma velocidad máxima y los mismos límites que el jugador. Los controles con teclado se probaron aparte con pulsaciones reales de las flechas, en el Editor (captura 03 en `media/atrapa-la-fruta`) y en la build WebGL (captura 07).

## 8. Builds

- **WebGL:** carpeta `atrapa-la-fruta/` de este repositorio (30 MB, 0 errores). Se probó en el navegador: la canasta se mueve con las flechas y el contador sube.

## 9. Ideas para seguir

Frutas podridas que restan puntos, un récord guardado entre sesiones (lo que enseña la Misión 7) y sonidos al atrapar.
