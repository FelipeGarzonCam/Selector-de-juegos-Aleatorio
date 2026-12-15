# 🎲 Selector Aleatorio de Videojuegos

Aplicación de escritorio para Windows que **elige al azar qué juego jugar** entre los que tienes instalados, lo abre y se cierra sola para no gastar recursos.

> Fue mi primer proyecto completo en C# (2021). Está registrado como software ante la **Dirección Nacional de Derecho de Autor (DNDA)** de Colombia, con el registro **13-86-490**.

---

## ✨ Qué hace

- **Agrega cualquier juego**, sea de Steam, Epic Games o instalado aparte: arrastras el acceso directo o el `.exe` a la ventana y toma solo el nombre y la ruta.
- **Elige un juego al azar** al sonido de la "caracola mágica" 🐚 y nunca repite el que acabó de salir.
- Con un clic **abre el juego elegido**, o pide otro si no te convence. Cuando el juego arranca, el selector se cierra.
- **Te deja editar la lista**: cambiar el nombre o la ruta de un juego, borrar uno o vaciar todo.
- Guarda un **programa especial** (Discord, Spotify, MSI Afterburner…) para abrirlo con un solo botón.
- Se puede **manejar con un control**: el joystick mueve el cursor y el botón A hace clic, gracias a DirectInput (SlimDX).
- Tiene un botón para **activar o silenciar el sonido**.

## 🛠️ Tecnologías

| | |
|---|---|
| Lenguaje | C# |
| Interfaz | Windows Forms |
| Plataforma | .NET Core 3.1 |
| Entrada de controles | SlimDX DirectInput |
| Persistencia | Archivos de texto locales (`Archivo/*.mrf`) |

## 📁 Estructura

```
Aleatorio2.0.sln
Aleatorio2.0/
├── Form1.cs              Ventana principal: lista, selección aleatoria, lanzamiento, control
├── BorrarJuegos.cs       Editar y borrar juegos de la lista
├── Programa Especial.cs  Registrar el programa especial
├── About.cs              Ventana "Acerca de"
├── CustomTextBox.cs      Caja de texto con fondo transparente
├── Archivo/Vol.b         Estado del sonido (1 = activo)
└── Sonidos/Caracola.wav  Sonido de la caracola mágica
```

La lista de juegos se guarda en `Archivo/NomJuegos.mrf` (nombres) y `Archivo/DirJuegos.mrf` (rutas). Los dos archivos se crean la primera vez que agregas un juego.

## ▶️ Cómo compilarlo

Requiere Windows con **Visual Studio 2019 o posterior** (carga de trabajo de escritorio .NET) o el **SDK de .NET Core 3.1**.

```bash
git clone https://github.com/FelipeGarzonCam/Selector-de-juegos-Aleatorio.git
cd Selector-de-juegos-Aleatorio
dotnet build Aleatorio2.0.sln -c Release
```

O abre `Aleatorio2.0.sln` en Visual Studio y presiona F5.

## 🧪 Rama `experimento-control`

En la rama [`experimento-control`](../../tree/experimento-control) está **SADJ**, el prototipo aparte con el que probé cómo manejar el cursor del mouse con un control de juego (SlimDX y SharpDX DirectInput/XInput). Esa lógica terminó dentro de la app principal.

## 📝 Notas

Es código de 2021, cuando estaba aprendiendo C#, y lo publico tal como quedó para mostrar de dónde arranqué. Si lo rehiciera hoy, separaría la lógica de la interfaz, guardaría la lista en JSON y lo pasaría a .NET 8.

---

Hecho por **Luis Felipe Garzón Camacho** · [GitHub](https://github.com/FelipeGarzonCam) · [LinkedIn](https://linkedin.com/in/felipe-g-82b3b813a)
