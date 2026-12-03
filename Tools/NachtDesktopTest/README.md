# Nacht desktop test

Targets Unity 5.6.7f1. Runtime verification in Unity is still required.

## Install

Download this repository's ZIP, extract it, and copy the entire Tools/NachtDesktopTest folder into your Unity project's Assets folder. Keep its Editor subfolder in place. Do not attach scripts to your map objects.

## Use

Save the Nacht map with Ctrl+S. Open only that scene. Choose Tools > Nacht > Start Desktop Test. Click the Game view to capture the mouse.

- WASD: move
- Mouse: look
- Left Shift: run
- Space: jump
- Escape: release the mouse
- R: return to the start
- F: drop a temporary physics ball

Stop Play mode to return to the original scene. Tools > Nacht > Return to Map also restores it if necessary.

## What it does

The launcher creates a separate temporary scene using active root objects whose names start with Nacht_. It copies geometry and colliders, removes copied game scripts, and adds a generic Unity CharacterController with a camera and light. It then opens that preview for testing. On exit it restores the saved original scene and deletes the temporary preview scene asset it created.

The preview uses spawn position (-4, 0.1, -4), a 1.8 m capsule, 0.3 m radius and a 45 degree slope limit. It explicitly enables Default-to-Environment collision during the test and restores the prior value on destruction. The original map geometry and layer values are not changed.

## Limits

This checks basic Unity geometry and collision only. It does not reproduce H3VR player movement, its layer filtering, VR controller behavior, guns, AI navigation or Take and Hold. A successful desktop test does not establish that H3VR collision is configured correctly. Map geometry must still use the Environment layer for H3VR.

Changes made in the temporary preview are discarded when you stop. Make map edits in the original scene, then start a fresh test. The launcher lives in Editor so its UnityEditor APIs are excluded from runtime code. The walker contains no UnityEditor references and is not attached to the original map scene.
