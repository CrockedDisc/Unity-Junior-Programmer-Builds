# Ejercicio: ¿Cómo depurar la aplicación? (Misión 6)

- **Fecha:** 2026-12-05 (hora local)
- **Unity:** 6.6 (6000.6.11f1); el curso usa 2020.3
- **Paquete:** `ErrorProject.unitypackage`, descargado de la página del ejercicio
- **Proyecto:** proyecto nuevo en el que se importó el paquete completo
- **Script:** [original con errores](CongratScript_original_con_errores.cs.txt) y [corregido](CongratScript_corregido.cs)

## Errores encontrados y cómo se corrigieron

Los errores aparecieron por tandas. El compilador de C# se detiene en los errores de sintaxis antes de revisar tipos, y los errores de ejecución solo salen al pulsar Play.

| # | Dónde | Mensaje de Unity | Causa | Corrección | Captura (carpeta `media/error-project`) |
|---|---|---|---|---|---|
| 1 | Script, línea 20 | `error CS1002: ; expected` | Faltaba `;` en `CurrentText = 0` | Se agregó el punto y coma | 01, 02 |
| 2 | Script, línea 50 | `error CS1513: } expected` | El `if (CurrentText >= TextToDisplay.Count)` de `Update()` no tenía su llave de cierre | Se cerró el `if` antes de `Text.text = ...` | 02 |
| 3 | Script, línea 9 | `error CS0246: The type or namespace name 'List<>' could not be found` | Faltaba `using System.Collections.Generic;` | Se agregó la directiva `using` | 03 |
| 4 | Script, línea 23 | `error CS0664: Literal of type double cannot be implicitly converted to type 'float'` | `RotatingSpeed = 1.0;` es un `double` | Se cambió a `1.0f` | 04 |
| 5 | Script, línea 25 (en Play) | `NullReferenceException` en `CongratScript.Start()` | La lista `TextToDisplay` se declaraba pero nunca se creaba | Se agregó `TextToDisplay = new List<string>();` en `Start()` | 06 |
| 6 | Escena (en Play) | `UnassignedReferenceException: The variable SparksParticles of CongratScript has not been assigned` | En la escena, la variable pública **Sparks Particles** del componente `CongratScript` de `TextDisplay` estaba vacía | Se arrastró el objeto `SparksEffect` a esa variable en el Inspector y se guardó la escena | 07 |

Al abrir el proyecto, Unity 6 mostró el diálogo **Enter Safe Mode?** por los errores de compilación (captura 01). En Unity 2020.3 este diálogo no existe. Se eligió **Enter Safe Mode**, y Unity salió de ese modo solo cuando el script compiló (captura 05).

Queda un aviso que no es un error: `warning CS0414: The field 'CongratScript.RotatingSpeed' is assigned but its value is never used`. Se dejó como está porque el ejercicio pide corregir errores y no cambiar el comportamiento.

## Resultado

Con todo corregido, al pulsar Play la Console queda en 0 errores. El texto alterna cada 1.5 s entre **"Congratulation"** y **"All Errors Fixed"**, y salen las chispas de `SparksEffect` (capturas 08 y 09). Ese es el mensaje especial que pide el ejercicio.

## Build WebGL

- **Build:** carpeta `error-project/` de este repositorio (compresión desactivada; 18 MB; 0 errores)
- **Prueba:** servida con `python -m http.server` en 127.0.0.1 y abierta en el navegador; muestra "All Errors Fixed" con las chispas (captura 10)
