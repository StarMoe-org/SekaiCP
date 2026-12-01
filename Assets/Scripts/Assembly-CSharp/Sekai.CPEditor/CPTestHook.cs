using System;
using System.Collections;
using System.IO;
using UnityEngine;

namespace Sekai.CPEditor
{
	/// <summary>
	/// Only with "-cptest DIR" on the command line: saves a screenshot of the game's own frame when DIR\shot.req
	/// appears (its text is the file name). Lets a test script see the window while it stays in the background,
	/// where desktop capture of an OpenGL window comes out black.
	/// </summary>
	public class CPTestHook : MonoBehaviour
	{
		private string directory;
		private float nextCheck;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Boot()
		{
			string[] args = Environment.GetCommandLineArgs();
			int index = Array.IndexOf(args, "-cptest");
			if (index < 0 || index + 1 >= args.Length)
			{
				return;
			}
			GameObject go = new GameObject("CPTestHook");
			DontDestroyOnLoad(go);
			go.AddComponent<CPTestHook>().directory = args[index + 1];
			Screen.SetResolution(1600, 900, FullScreenMode.Windowed);
			Debug.Log("[CPTestHook] watching " + args[index + 1]);
		}

		private float longestFrame;

		private void Update()
		{
			longestFrame = Mathf.Max(longestFrame, Time.unscaledDeltaTime);
			if (Time.unscaledTime < nextCheck)
			{
				return;
			}
			nextCheck = Time.unscaledTime + 0.2f;
			string command = Path.Combine(directory, "cmd.req");
			if (File.Exists(command))
			{
				string text = File.ReadAllText(command).Trim();
				File.Delete(command);
				Run(text);
			}
			string request = Path.Combine(directory, "shot.req");
			if (!File.Exists(request))
			{
				return;
			}
			string name = File.ReadAllText(request).Trim();
			File.Delete(request);
			StartCoroutine(Shot(name));
		}

		/// <summary>Test commands: "enter" (open the card screens), "title", "screens" (log the active screen layers).</summary>
		private void Run(string text)
		{
			try
			{
				switch (text)
				{
				case "enter":
					CP.SingletonMonoBehaviour<SceneManager>.Instance.RequestScene(SceneManager.Scene.OutGame);
					break;
				case "title":
					CP.SingletonMonoBehaviour<SceneManager>.Instance.RequestScene(SceneManager.Scene.Title);
					break;
				case "screens":
					var names = new System.Collections.Generic.List<string>();
					foreach (MonoBehaviour b in FindObjectsOfType<MonoBehaviour>())
					{
						string n = b.GetType().Name;
						if (n.StartsWith("ScreenLayer") || n.StartsWith("CPL") || n.EndsWith("Dialog"))
						{
							names.Add(n);
						}
					}
					names.Sort();
					Debug.Log($"[CPTestHook] scene={UnityEngine.SceneManagement.SceneManager.GetActiveScene().name} active={string.Join(",", names)}");
					break;
				case "shaders":
					LogShaders();
					break;
				case "status":
					// Longest frame since the last status: a hang or a hitch shows up here even when screenshots can't.
					AssetBundleManager abm = CP.SingletonMonoBehaviour<AssetBundleManager>.Instance;
					Debug.Log($"[CPTestHook] status frame={Time.frameCount} longestFrame={longestFrame:F2}s downloads={abm.OnDemandCount} converting={CPBundlePatcher.PreparingCount}");
					longestFrame = 0f;
					break;
				default:
					if (text.StartsWith("click "))
					{
						string[] xy = text.Split(' ');
						Click(float.Parse(xy[1]), float.Parse(xy[2]));
						break;
					}
					if (text.StartsWith("template "))
					{
						// template N: pick layout N in the open "new card" dialog (0 = blank), as its button would.
						var dialog = FindObjectOfType<CustomProfile.SelectProfileTemplateWindowDialog>();
						var field = typeof(CustomProfile.SelectProfileTemplateWindowDialog).GetField("layoutButtons", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
						var buttons = dialog != null ? field?.GetValue(dialog) as System.Collections.Generic.List<CustomProfile.TemplateLayoutButton> : null;
						int index = int.Parse(text.Substring(9));
						Debug.Log($"[CPTestHook] template {index} of {(buttons != null ? buttons.Count : -1)}");
						if (buttons != null && index < buttons.Count)
						{
							buttons[index].OnSelected.Invoke();
						}
						break;
					}
					if (text == "limits" || text.StartsWith("limits "))
					{
						// limits [ELEMENTS TEXT]: set the editor limits as the start panel does, then log what the editor sees.
						string[] parts = text.Split(' ');
						if (parts.Length > 2)
						{
							CPLimits.ElementsOverride = int.Parse(parts[1]);
							CPLimits.TextOverride = int.Parse(parts[2]);
						}
						var input = FindObjectOfType<CustomProfile.EditTextParameterViewController>();
						var field = typeof(CustomProfile.EditTextParameterViewController).GetField("inputField", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
						var inputField = input != null ? field?.GetValue(input) as UI.CustomInputFieldTextMesh : null;
						Debug.Log($"[CPTestHook] limits elements={CustomProfile.CustomProfileUtility.MaxPlaceContentCount} text={CPLimits.TextLength(CPLimits.GameTextLimit)} openInput={(inputField != null ? inputField.characterLimit.ToString() : "-")}");
						break;
					}
					if (text.StartsWith("dumptex "))
					{
						// dumptex RESOURCES_PATH: draw a Resources texture through the GPU into DIR\tex.png, to see what its build format did to it.
						string resPath = text.Substring(8).Trim();
						Texture2D tex = Resources.Load<Texture2D>(resPath);
						if (tex == null)
						{
							Debug.Log("[CPTestHook] dumptex not found " + resPath);
							break;
						}
						RenderTexture rt = RenderTexture.GetTemporary(tex.width, tex.height, 0, RenderTextureFormat.ARGB32);
						Graphics.Blit(tex, rt);
						RenderTexture previous = RenderTexture.active;
						RenderTexture.active = rt;
						Texture2D copy = new Texture2D(tex.width, tex.height, TextureFormat.RGBA32, false);
						copy.ReadPixels(new Rect(0, 0, tex.width, tex.height), 0, 0);
						copy.Apply();
						RenderTexture.active = previous;
						RenderTexture.ReleaseTemporary(rt);
						File.WriteAllBytes(Path.Combine(directory, "tex.png"), copy.EncodeToPNG());
						Destroy(copy);
						Debug.Log($"[CPTestHook] dumptex {resPath} {tex.width}x{tex.height} format={tex.format}");
						break;
					}
					if (text == "edittext")
					{
						// edittext: open the parameter window for the first text element on the card, as a double tap would.
						var editor = FindObjectOfType<CustomProfile.ScreenLayerCustomProfileCardEditor>();
						CustomProfile.ProfileContentViewBase target = null;
						for (int i = 0; editor != null && i < editor.PlacedContentCount && target == null; i++)
						{
							CustomProfile.ProfileContentViewBase content = editor.GetPlacedContentOf(i);
							if (content != null && content.Type == CustomProfile.ContentType.Text)
							{
								target = content;
							}
						}
						Debug.Log($"[CPTestHook] edittext editor={(editor != null)} elements={(editor != null ? editor.PlacedContentCount : -1)} text={(target != null)}");
						if (target != null)
						{
							editor.SelectEditTarget(target, false, false);
							editor.SafeOpenEditParamScreen(target);
						}
						break;
					}
					if (text.StartsWith("tap "))
					{
						// tap X Y: play the touch effect there (it reads touches, which a background window never gets).
						string[] xy = text.Split(' ');
						ScreenLayerTouchEffect layer = FindObjectOfType<ScreenLayerTouchEffect>();
						System.Reflection.MethodInfo play = typeof(ScreenLayerTouchEffect).GetMethod("PlayTapEffect", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
						play?.Invoke(layer, new object[] { 0, new Vector3(float.Parse(xy[1]), Screen.height - float.Parse(xy[2]), 0f) });
						Debug.Log($"[CPTestHook] tap layer={(layer != null)} method={(play != null)}");
						break;
					}
					if (text.StartsWith("invoke "))
					{
						// invoke TYPE METHOD [INT]: call a method on the active instance of TYPE, with no argument or one int or enum.
						string[] parts = text.Split(' ');
						bool hasArg = parts.Length > 3;
						foreach (MonoBehaviour b in FindObjectsOfType<MonoBehaviour>())
						{
							if (b.GetType().Name != parts[1])
							{
								continue;
							}
							System.Reflection.MethodInfo m = null;
							foreach (System.Reflection.MethodInfo candidate in b.GetType().GetMethods(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic))
							{
								System.Reflection.ParameterInfo[] ps = candidate.GetParameters();
								if (candidate.Name == parts[2] && ps.Length == (hasArg ? 1 : 0) && (!hasArg || ps[0].ParameterType == typeof(int) || ps[0].ParameterType.IsEnum))
								{
									m = candidate;
									break;
								}
							}
							Debug.Log($"[CPTestHook] invoke {parts[1]}.{parts[2]} found={m != null}");
							if (m != null)
							{
								Type argType = hasArg ? m.GetParameters()[0].ParameterType : null;
								object arg = hasArg ? (argType.IsEnum ? Enum.ToObject(argType, int.Parse(parts[3])) : (object)int.Parse(parts[3])) : null;
								m.Invoke(b, hasArg ? new[] { arg } : null);
							}
							break;
						}
						break;
					}
					Debug.Log("[CPTestHook] unknown command " + text);
					break;
				}
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
			}
		}

		/// <summary>
		/// Clicks the UI at (x, y) in screenshot pixels (origin top left) through the EventSystem: raycast, then pointer
		/// down, up and click on the hit object. A window in the background gets no mouse state from posted messages.
		/// </summary>
		private static void Click(float x, float y)
		{
			var es = UnityEngine.EventSystems.EventSystem.current;
			if (es == null)
			{
				Debug.Log("[CPTestHook] click: no EventSystem");
				return;
			}
			var data = new UnityEngine.EventSystems.PointerEventData(es) { position = new Vector2(x, Screen.height - y), button = UnityEngine.EventSystems.PointerEventData.InputButton.Left };
			var hits = new System.Collections.Generic.List<UnityEngine.EventSystems.RaycastResult>();
			es.RaycastAll(data, hits);
			if (hits.Count == 0)
			{
				Debug.Log($"[CPTestHook] click {x},{y}: nothing hit");
				return;
			}
			GameObject target = hits[0].gameObject;
			data.pointerCurrentRaycast = hits[0];
			data.pointerPressRaycast = hits[0];
			data.eligibleForClick = true;
			data.rawPointerPress = target;
			GameObject down = UnityEngine.EventSystems.ExecuteEvents.ExecuteHierarchy(target, data, UnityEngine.EventSystems.ExecuteEvents.pointerDownHandler);
			GameObject click = UnityEngine.EventSystems.ExecuteEvents.GetEventHandler<UnityEngine.EventSystems.IPointerClickHandler>(target);
			data.pointerPress = down ?? click;
			if (data.pointerPress != null)
			{
				UnityEngine.EventSystems.ExecuteEvents.Execute(data.pointerPress, data, UnityEngine.EventSystems.ExecuteEvents.pointerUpHandler);
			}
			if (click != null)
			{
				UnityEngine.EventSystems.ExecuteEvents.Execute(click, data, UnityEngine.EventSystems.ExecuteEvents.pointerClickHandler);
			}
			Debug.Log($"[CPTestHook] click {x},{y}: hit={NodePath(target.transform)} down={(down ? down.name : "-")} click={(click ? click.name : "-")}");
		}

		/// <summary>Logs every shader drawn by active UI graphics and renderers; unsupported ones first.</summary>
		private static void LogShaders()
		{
			var seen = new System.Collections.Generic.Dictionary<string, string>();
			void Add(Material m, Transform where)
			{
				if (m == null)
				{
					return;
				}
				Shader s = m.shader;
				string key = (s == null ? "<null>" : s.name) + (s != null && !s.isSupported ? " UNSUPPORTED" : "");
				if (!seen.ContainsKey(key))
				{
					seen[key] = $"mat={m.name} at {NodePath(where)}";
				}
			}
			foreach (UnityEngine.UI.Graphic g in FindObjectsOfType<UnityEngine.UI.Graphic>())
			{
				if (g.isActiveAndEnabled)
				{
					Add(g.materialForRendering, g.transform);
				}
			}
			foreach (Renderer r in FindObjectsOfType<Renderer>(true))
			{
				foreach (Material m in r.sharedMaterials)
				{
					if (m == null)
					{
						if (!r.enabled)
						{
							// Emitter-only roots in the original effects have no material and never draw.
							continue;
						}
						// A material the crop removed: Unity draws it with the magenta error shader.
						seen["<missing material> UNSUPPORTED " + NodePath(r.transform)] = r.GetType().Name;
						continue;
					}
					Add(m, r.transform);
				}
			}
			var keys = new System.Collections.Generic.List<string>(seen.Keys);
			keys.Sort((a, b) => (b.Contains("UNSUPPORTED") ? 1 : 0) - (a.Contains("UNSUPPORTED") ? 1 : 0));
			foreach (string k in keys)
			{
				Debug.Log($"[CPTestHook] shader {k} | {seen[k]}");
			}
		}

		private static string NodePath(Transform t)
		{
			string p = t.name;
			for (int i = 0; i < 3 && t.parent != null; i++)
			{
				t = t.parent;
				p = t.name + "/" + p;
			}
			return p;
		}

		private int repaints;

		private void OnGUI()
		{
			if (Event.current.type == EventType.Repaint)
			{
				repaints++;
			}
		}

		private IEnumerator Shot(string name)
		{
			yield return new WaitForEndOfFrame();
			int w = Screen.width;
			int h = Screen.height;
			RenderTexture.active = null;
			Texture2D texture = new Texture2D(w, h, TextureFormat.RGB24, false);
			texture.ReadPixels(new Rect(0, 0, w, h), 0, 0);
			texture.Apply();
			File.WriteAllBytes(Path.Combine(directory, name + ".png"), texture.EncodeToPNG());
			Destroy(texture);
			string info = $"{w}x{h} frame={Time.frameCount} repaints={repaints} focused={Application.isFocused}";
			Debug.Log("[CPTestHook] " + name + " " + info);
			File.WriteAllText(Path.Combine(directory, name + ".done"), info);
		}
	}
}
