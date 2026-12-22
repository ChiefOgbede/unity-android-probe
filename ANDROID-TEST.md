# Android export test

This is a minimal Unity project for checking the Android build pipeline before game development. The screen shows a timer and the Unity version. There are no game assets or controls.

## Build

Use Unity 6000.7.1f1 with Android Build Support, OpenJDK, SDK and NDK. Sign in and activate an eligible Unity licence privately. Never commit login links, keys, logs or credentials.

On Linux, use a writable private XDG_RUNTIME_DIR and enough shared memory. The Android build in this Codespace required more than 1 GiB of available shared memory. Allow 2 GiB. Keep the whole versioned Editor folder, including modules.json and metadata.hub.json, together on a disk with room for the Android components. Temporary storage can disappear on restart.

From the repository root with UNITY_EDITOR set to the Editor executable, run

```sh
"$UNITY_EDITOR" -batchmode -nographics -quit -projectPath "$PWD" \
  -buildTarget Android -executeMethod ProbeBuild.Export -logFile /tmp/probe-build.log
```

Check the exit code and Builds/UnityAndroidProbe.apk. Verify the signature with Android SDK apksigner, check the package name com.chiefogbede.androidprobe and ensure the APK includes armeabi-v7a and arm64-v8a libraries. Reject files over 300,000,000 bytes.

## Test on Android

1. Install the test APK on your own phone. Stop if the package identity or source is unexpected.
2. Turn on airplane mode and open Android Export Probe.
3. Look for ANDROID EXPORT TEST, Unity version and Android platform. Confirm the seconds advance for at least 15 seconds.
4. Switch away, reopen the app, then close and launch it again.
5. Record the phone model, Android version, installed size in Settings and any crash or black screen. The APK size alone does not verify installed storage.

The probe cannot establish match performance or graphics quality.
