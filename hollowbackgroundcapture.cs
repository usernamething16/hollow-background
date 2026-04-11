using System;
using System.Collections;
using System.IO;
using Modding;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace HollowBackgroundCapture
{
	public class GlobalSettings
	{
		public KeyCode ToggleUI	= KeyCode.T;
		public KeyCode Record = KeyCode.R;
		public int TargetFPS = 60;
		public string OutputDir = "";
	}
}
