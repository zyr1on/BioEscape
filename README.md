# BioEscape

First-person VR escape game made with Unity and the XR Interaction Toolkit.
The player is trapped in a high-security research lab after a mysterious leak and must solve
physics, logic, chemistry and mechanical puzzles to escape.

## Requirements

- Unity 6000.3.30f1 (Unity 6.3) with the Universal Render Pipeline
- Git, installed and available in your PATH. Some packages are fetched from Git URLs, and Unity
  shows package errors without it. Download: https://git-scm.com/downloads
- PC VR headset (optional for now, the XR Interaction Simulator is used for testing)

## Setup

The third-party assets (models, textures, VFX, sounds) are not stored in this repository because
of their size. They are shared as a zip file on Google Drive.

1. Clone this repository.
2. Download the ImportedAssets zip: [Google Drive link](DRIVE_LINK_HERE)
3. Extract the zip into the `Assets` folder so the result looks like this:

   ```
   BioEscape/
   └── Assets/
       ├── ImportedAssets/
       │   ├── models/
       │   └── vfx/
       └── ImportedAssets.meta
   ```

   Keep the `.meta` files. Prefabs and materials find the assets through them. Without the
   `.meta` files, references break and models show up without materials.
4. Open the project in Unity Hub with the Unity version listed above.

Do the extraction before opening the project in Unity. If Unity is already open, close it first.

When the zip on Drive is updated, delete your local `Assets/ImportedAssets` folder and
`Assets/ImportedAssets.meta`, then extract the new zip.

## Testing

The XR Interaction Simulator is used to test in the Editor without a headset. It is included
under `Assets/Samples/XR Interaction Toolkit`.

## Zed editor

Only needed if you use the Zed editor. If you use VS Code, Visual Studio or another editor,
skip this. Plugin: https://github.com/Doneref-Studios/Unity-Zed-IDE
