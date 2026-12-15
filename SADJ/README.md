# 🎮 SADJ: experimento de control de mouse con gamepad

Prototipo (oct.–dic. 2021) para manejar el cursor del mouse con un control de juego desde una app de Windows Forms. Lo hice para que el **Selector Aleatorio de Videojuegos** se pudiera usar desde el sofá, sin teclado ni mouse.

## Cómo funciona

1. Con **SlimDX DirectInput** enumera los controles conectados y fija el rango de cada eje entre -75 y 75.
2. Un `Timer` lee el estado de cada control y suma los valores X/Y a la posición del cursor.
3. El botón 0 (A) del primer control simula un clic izquierdo mediante `mouse_event` de `user32.dll`.
4. Mientras la app está abierta, el cursor queda confinado a su ventana.

También probé **SharpDX** (DirectInput/XInput) e **InputSimulator**, que siguen en `packages.config`.

## Tecnologías

C# · Windows Forms · .NET Framework 4.6.1 · SlimDX · SharpDX · P/Invoke (`user32.dll`)

## Compilar

Abre `SADJ/SADJ.sln` en Visual Studio y restaura los paquetes NuGet. SlimDX necesita el runtime de DirectX en el equipo.

La versión final de esta lógica está integrada en la rama `main`, en `Aleatorio2.0/Form1.cs`.
