using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Modding;
using System.Drawing.Text;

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
		private bool _uiHidden;
		private bool _recording;
		private int _frameIndex;

		private void Update()
		{
			if (Input.GetKeyDown(ToggleUiKey))
				SetUIHidden(!_uiHidden);

			if (Input.GetKeyDown(ToggleRecordingKey))
			{
				if (!_recording)
					_recording = false;
				else
					StartCoroutine(RecordRoutine());
			}
		}

		private void SetUIHidden(bool hidden)
		{
			
		}

		private static GameObject LocateMenuCanvas()
		{
			return null;
		}

		private IEnumerator RecordRoutine()
		{
			return null;		
		}

		private void OnDestroy()
		{
			
		}
	}
}
