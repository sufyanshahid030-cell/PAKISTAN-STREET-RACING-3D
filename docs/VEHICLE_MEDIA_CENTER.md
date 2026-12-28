# In-car media center

## Implemented source features
- Android document picker for user-selected audio and video files.
- Multiple audio selections, saved playlist, next/previous, remove and clear.
- Audio playback through the vehicle's spatial AudioSource.
- Video playback to the generated HD infotainment RenderTexture.
- Pause/resume behavior across app backgrounding and an LED screen toggle.
- Track title and lightweight visualizer on the infotainment screen.

## Playback safety
Starting a different audio track cancels an in-flight decode before starting the next request, so an older slow load cannot unexpectedly replace a newer selection. Audio playback stops prepared or active video playback. Selecting a video uses the common audio-stop path, cancelling pending decode and resetting playback flags. Component destruction cancels outstanding audio loading before releasing its video texture.

## Limitations and verification
Source-contract tests cover picker wiring, playlist behavior, playback switching and lifecycle cleanup. Actual Android file access, codec support, audio focus, thermal behavior, video rendering, and device performance still require Unity Play Mode and physical-device testing. The implementation is not a guarantee that every phone media format is supported.
