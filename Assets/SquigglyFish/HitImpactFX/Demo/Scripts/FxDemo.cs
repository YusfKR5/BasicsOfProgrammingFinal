using System;
using UnityEngine;

namespace SquigglyFish.FX.Demo
{
    /// <summary>
    /// Runs the demo scene: plays the effects one after another (or all at once in a grid), each at the
    /// height and rotation it is meant to be used at, and spawns the current one where you click the ground.
    /// It only uses IMGUI events, so it does not depend on the project's input settings.
    /// The Demo folder is optional: delete it if you don't need it.
    /// </summary>
    public class FxDemo : MonoBehaviour
    {
        [Serializable]
        public class Effect
        {
            public string name;
            public GameObject prefab;
            [Tooltip("Height above the ground the effect is meant for, in metres.")]
            public float height = 1.2f;
            [Tooltip("Rotation the effect is shown with (euler angles).")]
            public Vector3 rotation;
            [Tooltip("How far away the camera sits for this effect, in metres.")]
            public float distance = 4f;
        }

        public Effect[] effects = new Effect[0];
        [Tooltip("The camera that frames the effects. Empty: the main camera.")]
        public Camera viewCamera;
        [Tooltip("Go to the next effect by itself.")]
        public bool auto = true;
        [Tooltip("Seconds each effect gets in auto mode.")]
        [Min(0.2f)] public float interval = 1.5f;
        [Tooltip("Metres between effects in the Show all grid.")]
        [Min(1f)] public float gridSpacing = 4.5f;
        public bool showUI = true;
        [Tooltip("Extra line under the effect name. Empty: none.")]
        public string note = "";

        int _index;
        bool _showAll, _snapCamera = true;
        float _timer;
        GameObject _current;
        GUIStyle _title, _text, _hint, _button, _tag;

        public int Index => _index;
        public bool ShowAll => _showAll;

        void Start()
        {
            if (!viewCamera) viewCamera = Camera.main;
            if (viewCamera) EnableDepthTexture(viewCamera);
            Replay();
        }

        // Soft Fade reads the camera depth texture: ask for it in whichever pipeline the project uses.
        static void EnableDepthTexture(Camera cam)
        {
            cam.depthTextureMode |= DepthTextureMode.Depth; // Built-in Render Pipeline
#if FX_URP
            UnityEngine.Rendering.Universal.CameraExtensions.GetUniversalAdditionalCameraData(cam).requiresDepthTexture = true;
#endif
        }

        void Update()
        {
            if (effects.Length == 0) return;
            _timer += Time.deltaTime;
            if (auto && _timer >= (_showAll ? interval + 1f : interval))
            {
                if (_showAll) Replay();
                else Next();
            }
            MoveCamera();
        }

        public void Next() => Select(_index + 1);
        public void Previous() => Select(_index - 1);

        /// <summary>Shows one effect on its own and plays it.</summary>
        public void Select(int index)
        {
            if (effects.Length == 0) return;
            _index = (index % effects.Length + effects.Length) % effects.Length;
            _showAll = false;
            Replay();
        }

        public void SetShowAll(bool on)
        {
            _showAll = on;
            Replay();
        }

        /// <summary>Plays the current effect again (or every effect, in the grid).</summary>
        public void Replay()
        {
            _timer = 0f;
            if (effects.Length == 0) return;
            if (_current) Destroy(_current);
            if (_showAll)
                for (int i = 0; i < effects.Length; i++) Spawn(i, GridPosition(i), true);
            else
                _current = Spawn(_index, Vector3.zero, false);
        }

        /// <summary>Spawns the current effect on the ground under a screen point (pixels from the top-left corner).</summary>
        public void SpawnAtScreenPoint(Vector2 point)
        {
            if (!viewCamera || effects.Length == 0) return;
            var ray = viewCamera.ScreenPointToRay(new Vector3(point.x, Screen.height - point.y, 0f));
            if (new Plane(Vector3.up, Vector3.zero).Raycast(ray, out float hit) && hit < 200f)
                Spawn(_index, ray.GetPoint(hit), false);
        }

        GameObject Spawn(int i, Vector3 ground, bool muted)
        {
            var fx = effects[i];
            if (!fx.prefab) return null;
            var go = Instantiate(fx.prefab, ground + Vector3.up * fx.height, Quaternion.Euler(fx.rotation));
            if (muted) // two dozen sounds in the same instant would only be noise
                foreach (var source in go.GetComponentsInChildren<AudioSource>()) source.mute = true;
            return go;
        }

        int Columns => Mathf.CeilToInt(Mathf.Sqrt(effects.Length * 1.5f));
        int Rows => Mathf.CeilToInt(effects.Length / (float)Columns);

        Vector3 GridPosition(int i)
        {
            int column = i % Columns, row = i / Columns;
            return new Vector3((column - (Columns - 1) * 0.5f) * gridSpacing, 0f, ((Rows - 1) * 0.5f - row) * gridSpacing);
        }

        void MoveCamera()
        {
            if (!viewCamera) return;
            float tanHalf = Mathf.Tan(viewCamera.fieldOfView * 0.5f * Mathf.Deg2Rad);
            Vector3 target, offset;
            if (_showAll)
            {
                float back = Columns * gridSpacing * 0.5f / (tanHalf * viewCamera.aspect) + Rows * gridSpacing * 0.25f;
                target = new Vector3(0f, 0.5f, -gridSpacing * 0.25f);
                offset = new Vector3(0f, 0.62f, -0.78f) * back;
            }
            else
            {
                var fx = effects[_index];
                bool onGround = fx.height < 0.5f;
                target = new Vector3(0f, onGround ? 0.45f : fx.height, 0f);
                // A view about 3.4 m tall at the effect when its distance is 4 m, whatever the field of view.
                offset = new Vector3(0f, onGround ? 0.4f : 0.15f, -1f) * (fx.distance * 0.425f / tanHalf);
            }
            var position = target + offset;
            var rotation = Quaternion.LookRotation(target - position);
            float blend = _snapCamera ? 1f : 1f - Mathf.Exp(-8f * Time.deltaTime);
            _snapCamera = false;
            var t = viewCamera.transform;
            t.SetPositionAndRotation(Vector3.Lerp(t.position, position, blend), Quaternion.Slerp(t.rotation, rotation, blend));
        }

        void OnGUI()
        {
            if (effects.Length == 0) return;
            var e = Event.current;
            Vector2 mouse = e.mousePosition;
            if (e.type == EventType.KeyDown && OnKey(e.keyCode)) e.Use();

            float scale = Screen.height / 1080f;
            if (showUI)
            {
                var old = GUI.matrix;
                GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
                Draw(Screen.width / scale, scale);
                GUI.matrix = old;
            }
            // Buttons use up their own clicks, so what is left was a click on the scene.
            if (e.type == EventType.MouseDown && e.button == 0)
            {
                SpawnAtScreenPoint(mouse);
                e.Use();
            }
        }

        bool OnKey(KeyCode key)
        {
            switch (key)
            {
                case KeyCode.RightArrow: Next(); return true;
                case KeyCode.LeftArrow: Previous(); return true;
                case KeyCode.Space: Replay(); return true;
                case KeyCode.A: auto = !auto; _timer = 0f; return true;
                case KeyCode.G: SetShowAll(!_showAll); return true;
                case KeyCode.H: showUI = !showUI; return true;
                default: return false;
            }
        }

        void Draw(float width, float scale)
        {
            if (_title == null)
            {
                _title = new GUIStyle(GUI.skin.label) { fontSize = 46, fontStyle = FontStyle.Bold };
                _title.normal.textColor = Color.white;
                _text = new GUIStyle(GUI.skin.label) { fontSize = 22 };
                _text.normal.textColor = new Color(0.72f, 0.77f, 0.88f);
                _hint = new GUIStyle(_text) { fontSize = 18, alignment = TextAnchor.MiddleCenter };
                _tag = new GUIStyle(_hint) { fontSize = 16 };
                _button = new GUIStyle(GUI.skin.button) { fontSize = 22 };
            }

            GUI.Label(new Rect(40f, 26f, width - 80f, 62f), _showAll ? "All effects" : effects[_index].name, _title);
            GUI.Label(new Rect(42f, 88f, width - 80f, 32f),
                _showAll ? effects.Length + " effects, sound muted" : (_index + 1) + " / " + effects.Length, _text);
            if (!string.IsNullOrEmpty(note))
                GUI.Label(new Rect(42f, 122f, width - 80f, 32f), note, _text);

            if (_showAll && viewCamera)
                for (int i = 0; i < effects.Length; i++)
                {
                    var p = viewCamera.WorldToScreenPoint(GridPosition(i) + new Vector3(0f, 0f, -gridSpacing * 0.42f));
                    if (p.z > 0f)
                        GUI.Label(new Rect(p.x / scale - 150f, (Screen.height - p.y) / scale - 14f, 300f, 28f), effects[i].name, _tag);
                }

            const float w = 170f, h = 52f, gap = 12f;
            var r = new Rect((width - (5f * w + 4f * gap)) * 0.5f, 1080f - 124f, w, h);
            if (GUI.Button(r, "<  Prev", _button)) Previous();
            r.x += w + gap;
            if (GUI.Button(r, "Replay", _button)) Replay();
            r.x += w + gap;
            if (GUI.Button(r, "Next  >", _button)) Next();
            r.x += w + gap;
            bool wasAuto = auto;
            auto = GUI.Toggle(r, auto, auto ? "Auto: on" : "Auto: off", _button);
            if (auto != wasAuto) _timer = 0f;
            r.x += w + gap;
            bool all = GUI.Toggle(r, _showAll, "Show all", _button);
            if (all != _showAll) SetShowAll(all);

            GUI.Label(new Rect(0f, 1080f - 58f, width, 30f),
                "Click the ground to spawn   |   Left / Right: change   |   Space: replay   |   A: auto   |   G: show all   |   H: hide this",
                _hint);
        }
    }
}
