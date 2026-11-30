using BepInEx; using System; using System.IO;  using System.Collections;  using UnityEngine;  using UnityEngine.Windows; using UnityEngine.InputSystem;
using static UnityEngine.GUI;
using JetBrains.Annotations;

namespace GorillaPong
{
    [BepInPlugin("com.mattrax.gorillapong", "Gorilla Pong", "1.0.0")]
    public sealed class Log : BaseUnityPlugin
    {
        int LScore, RScore , Countdown = 3 , LOffset, ROffset , Cx , Cy ,SpeedX, SpeedY; 
        bool gameStarted, wait = false;
        AudioSource sound;
        AudioClip pointSound, wallSound;
        private void Awake()
        {
            sound = gameObject.AddComponent<AudioSource>();
            pointSound = LoadSound("Point"); wallSound = LoadSound("Wall");
        }
        private AudioClip LoadSound(string name)
        {
            using var file = typeof(Log).Assembly.GetManifestResourceStream($"GorillaPong.Sounds.{name}.wav");
            using var reader = new BinaryReader(file);
            file.Position = 12;
            int channels = 1, rate = 8000;

            while (file.Position < file.Length)
            {
                string chunk = new string(reader.ReadChars(4));
                int size = reader.ReadInt32();
                long next = file.Position + size + (size & 1);

                if (chunk == "fmt ")
                {
                    reader.ReadUInt16();
                    channels = reader.ReadUInt16();
                    rate = reader.ReadInt32();
                }
                else if (chunk == "data")
                {
                    var samples = new float[size];
                    for (int i = 0; i < size; i++) samples[i] = (reader.ReadByte() - 128) / 128f;

                    var clip = AudioClip.Create(name, size / channels, channels, rate, false);
                    clip.SetData(samples, 0);
                    return clip;
                }

                file.Position = next;
            }

            return null;
        }
        public void OnGUI()
        {
            GUIStyle SMenu = new GUIStyle(GUI.skin.label);
            SMenu.alignment = TextAnchor.MiddleCenter;
            SMenu.fontSize = 40;
            if (!gameStarted)
            {
                Rect Menu = new Rect(Screen.width / 2 - 150, Screen.height / 2 - 100, 300, 200);
                GUI.DrawTexture(Menu, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, Color.black, 0f, 8f);
                GUI.color = Color.white;
                GUI.Label(new Rect(Menu.center.x - 150, Menu.y, 300f, 100f), "Gorilla Pong", SMenu);
                if (GUI.Button(new Rect(Menu.center.x - 75f, Menu.y + 125, 150f, 30f), "Start The Game")) { gameStarted = true; SMenu.fontSize = 100; }
            }
            else
            {
                Rect LBar = new Rect(100, Screen.height / 2 - 175 + LOffset, 75, 350);
                Rect RBar = new Rect(Screen.width - 175, Screen.height / 2 - 175 + ROffset, 75, 350);
                Rect Sbar = new Rect(Screen.width / 2 - 125, 25, 250, 50);
                Rect Cube = new Rect(Screen.width / 2 - 12.5f + Cx, Screen.height / 2 - 12.5f + Cy, 25, 25);
                GUI.DrawTexture(LBar, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, Color.white, 0f, 8f);
                GUI.DrawTexture(RBar, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, Color.white, 0f, 8f);
                GUI.DrawTexture(Sbar, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, Color.black, 0f, 8f);
                GUI.DrawTexture(Cube, Texture2D.whiteTexture);
                GUI.Label(new Rect(Sbar.center.x - 150, Sbar.y - 25, 300f, 100f), "L:" + (LScore) + "  " + (RScore) + ":R", SMenu);
                if (Countdown > 0)
                {
                    GUI.Label(new Rect(Screen.width / 2 - 150, Screen.height / 2 - 200, 300f, 100f), "Starting in : " + (Countdown), SMenu);
                    if (!wait) { StartCoroutine(AttendrePuisDemarrer()); }
                }
            }
        }
        public void Update()
        {
            if (Keyboard.current.wKey.isPressed && LOffset > -600) { LOffset -= 20; }
            if (Keyboard.current.sKey.isPressed && LOffset < 600) { LOffset += 20; }
            if (Keyboard.current.upArrowKey.isPressed && ROffset > -600) { ROffset -= 20; }
            if (Keyboard.current.downArrowKey.isPressed && ROffset < 600) { ROffset += 20; }

            if (Countdown <= 0)
            {
                if (SpeedX == 0 && SpeedY == 0) { SpeedX = 8; SpeedY = 8; }
                Cx += SpeedX; Cy += SpeedY;

                Rect cube = new Rect(Screen.width / 2 - 12.5f + Cx,Screen.height / 2 - 12.5f + Cy, 25f, 25f);
                Rect gauche = new Rect(100f, Screen.height / 2 - 175 + LOffset, 75f, 350f);
                Rect droite = new Rect(Screen.width - 175f, Screen.height / 2 - 175 + ROffset, 75f, 350f);

                if ((SpeedX < 0 && cube.Overlaps(gauche)) || (SpeedX > 0 && cube.Overlaps(droite))) { SpeedX = -SpeedX; WallS(); }
                if (Cy > 750 || Cy < -750) { SpeedY = -SpeedY; WallS();  }
                if (Cx > 1200) { LScore++; PointS(); Cx = 0; Cy = 0; Countdown = 3; }
                if (Cx < -1200) { RScore++; PointS(); Cx = 0; Cy = 0; Countdown = 3; }
            }
        }
        public IEnumerator AttendrePuisDemarrer()
        {
            wait = true; yield return new WaitForSecondsRealtime(1f); Countdown--; wait = false;
        }
        public void WallS() { sound.PlayOneShot(wallSound); }
        public void PointS() { sound.PlayOneShot(pointSound); }
    }
}