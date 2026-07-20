using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Modding;
using System.Drawing.Text;
using System.Data.Odbc;
using UnityEngine.Rendering;

namespace HollowBackgroundCapture
{
	public class HollowBackgroundCaptureMod: Mod
	{
		internal static HollowBackgroundCaptureMod Instance { get; private set; }

		public HollowBackgroundCaptureMod() : base("Hollow Background Capture") { }

        public override string GetVersion() => "1.0.0";

        public override void Initialize()
        {
			Instance = this;
			
			var host = new GameObject("HollowBackgroundCapture");
			UnityEngine.Object.DontDestroyOnLoad(host);
			host.AddComponent<HollowBackgroundCaptureBehaviour>();

			Log("Ready. F9 to toggle UI, F10 start/stop capture");
        }
	}

	internal class HollowBackgroundCaptureBehaviour : MonoBehaviour
	{
		private const KeyCode ToggleUiKey = KeyCode.F9;
		private const KeyCode ToggleRecordingKey = KeyCode.F10;
		private const int Fps = 60;

		private GameObject _menuCanvas;
		private bool _uiHidden = false;
		private bool _recording = false;
		private int _frameIndex;

		private void Update()
		{
			if (Input.GetKeyDown(ToggleUiKey))
			{
				HollowBackgroundCaptureMod.Instance.Log("key pressed brah");
				SetUIHidden(!_uiHidden);
			}

			if (Input.GetKeyDown(ToggleRecordingKey))
			{
				if (_recording)
					_recording = false;
				else
				{
					HollowBackgroundCaptureMod.Instance.Log("key pressed brah");
					StartCoroutine(RecordRoutine());
				}
			}
		}

		private void SetUIHidden(bool hidden)
		{
			if (!_menuCanvas)
				_menuCanvas = LocateMenuCanvas();

			if (!_menuCanvas)
			{
				HollowBackgroundCaptureMod.Instance.Log("could not find menu");
				return;
			}

			_uiHidden = true;
			_menuCanvas.SetActive(!hidden);

			foreach (Transform t in Resources.FindObjectsOfTypeAll<Transform>())
			{
				GameObject go = t.gameObject;

				if (!go.scene.isLoaded)
					continue;
				if (go.name.IndexOf("logo", StringComparison.OrdinalIgnoreCase) < 0)
					continue;

				go.SetActive(!hidden);
			}

			foreach (MonoBehaviour mb in Resources.FindObjectsOfTypeAll<MonoBehaviour>())
			{
				if (mb != null && mb.GetType().Name == "ModVersionDraw")
					mb.enabled = !hidden;
			}

			Cursor.visible = !hidden;
			_uiHidden = hidden;
		}

		private static GameObject LocateMenuCanvas()
		{
			UIManager ui = UIManager.instance;
			if (ui != null && ui.UICanvas != null)
				return ui.UICanvas.gameObject;

			GameObject byPath = GameObject.Find("UIManager/UICanvas");
			if (byPath != null)
				return byPath;

			return GameObject.Find("UICanvas");
		}

		private IEnumerator RecordRoutine()
		{
			string outputDir = Path.Combine(Application.persistentDataPath, "MenuRecording", DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss"));
			Directory.CreateDirectory(outputDir);

			_frameIndex = 0;
			_recording = true;

			Time.captureFramerate = Fps;

			HollowBackgroundCaptureMod.Instance.Log($"Recording started. output: {outputDir}");
			
			while (_recording)
			{
				yield return new WaitForEndOfFrame();

				Texture2D shot = ScreenCapture.CaptureScreenshotAsTexture();
				byte[] png = shot.EncodeToPNG();

				Destroy(shot);

				File.WriteAllBytes(Path.Combine(outputDir, $"frame_{_frameIndex:D6}.png"), png);
				_frameIndex++;
			}

			Time.captureFramerate = 0;
		}

		private void OnDestroy()
		{
			Time.captureFramerate = 0;
			Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
		}
	}
}
