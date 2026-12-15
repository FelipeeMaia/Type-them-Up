# Type'm'up

A 2D typing shooter prototype built with Unity and C#. Enemy ships approach in waves, each with a name above it. Type that name to destroy the ship.

[Play the WebGL demo on itch.io](https://brisantino.itch.io/typingshooter)

## How to play

1. Click **Run game** on the itch.io page.
2. Type the name shown above an incoming ship to take it down.
3. Check your score at the end of the round and click **Play Again** for another run.

## Design focus

Typing is how you choose a target and attack it. When several ships are on screen, you decide which one to take out first, balancing how close it is against how quickly you can type its name.

## Run locally

Use **Unity 6000.0.24f1**, the version recorded in [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt).

```sh
git clone https://github.com/FelipeeMaia/Type-them-Up.git
```

1. Open the cloned `Type-them-Up` folder in Unity Hub.
2. Open [`Assets/Project/Scenes/SampleScene.unity`](Assets/Project/Scenes/SampleScene.unity) in Unity.
3. Press **Play** in the editor.

Playable prototype by [Felipe Maia](https://github.com/FelipeeMaia).
