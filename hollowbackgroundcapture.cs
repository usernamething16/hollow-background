using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Modding;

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
		private void Update()
		{
			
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
