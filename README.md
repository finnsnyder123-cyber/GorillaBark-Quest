# GorillaBark Quest

A native Android starter interface intended for testing on Meta Quest headsets.

## Build from the Quest browser

1. Open the **Actions** tab in this repository.
2. Select **Build GorillaBark Quest APK**.
3. Press **Run workflow** (or push a commit to `main`).
4. Open the finished workflow run.
5. Under **Artifacts**, download `GorillaBark-Quest-APK`.
6. Extract the artifact ZIP to get `app-debug.apk`, then install it using your preferred Quest sideloading method.

## Current status

This is an early standalone UI prototype. The category buttons and switches are local demonstration controls only. It does not connect to Gorilla Tag, alter gameplay, inject code, or create a floating in-game overlay.

A separate Android app cannot automatically attach itself to Gorilla Tag's hand/controller or render over the game. That would require a supported, authorized in-game integration and compatible game build.

## Project

- Native Android / Kotlin
- Android Gradle Plugin 8.7.3
- Gradle 8.9 in GitHub Actions
- Java 17
- Debug APK output
