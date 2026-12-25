# IronWall webcam lab

Opened in a browser, this page is a standalone gesture test. The [desktop launcher](../desktop/README.md) hosts the same page inside WebView2 to drive the game. The original build still requires Leap Motion.

Open IronWall-Webcam.html in desktop Chrome or Edge. Start the camera, point with your index finger, pinch and release, then hold two fists for 280 ms. Open both hands for 150 ms to rearm the switch. The reticle follows the right hand by default, even when hands cross. Choose left-hand priority in the camera controls to reverse this preference. Either hand works alone. In cockpit view a V sign held for 200 ms by either hand fires the electric ball. Release the pose before repeating. The sensitivity slider adjusts thumb-to-index distance relative to palm size.

The app uses no microphone, network requests or persistent video storage. Closing the camera stops the stream. A standalone browser tab also stops when hidden. The desktop host continues tracking while the game is foregrounded. Check the live frame rate, unintentional actions while moving, and missed pinches before integrating with Unity.

## Rebuild the standalone file

Run these commands from this directory with Python 3 and curl. The model, WebAssembly runtime and notices are embedded locally. Keep the generated artifacts outside the source tree.

~~~powershell
New-Item -ItemType Directory -Force build
$base = "https://cdn.jsdelivr.net/npm/@mediapipe/tasks-vision@0.10.14"
curl.exe -fsSL "$base/vision_bundle.mjs" -o build/vision.mjs
curl.exe -fsSL "$base/wasm/vision_wasm_internal.js" -o build/loader.js
curl.exe -fsSL "$base/wasm/vision_wasm_internal.wasm" -o build/engine.wasm
curl.exe -fsSL https://storage.googleapis.com/mediapipe-models/hand_landmarker/hand_landmarker/float16/1/hand_landmarker.task -o build/hand2.task
curl.exe -fsSL https://www.apache.org/licenses/LICENSE-2.0.txt -o build/license.txt
node test.cjs
python build.py build build/IronWall-Webcam.html
~~~

The Node checks cover synthetic hand geometry, input timing and rearming. The browser model was separately checked with a sample image through a simulated stream. A real camera test is still required.
