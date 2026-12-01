using System;
using System.Collections.Generic;
using Sekai.FSM;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class EditorTopState : global::Sekai.FSM.IState
	{
		private readonly ScreenLayerCustomProfileCardEditor owner;

		private global::UnityEngine.Vector2 inputScreenPosition = global::UnityEngine.Vector2.zero;

		public EditorTopState(ScreenLayerCustomProfileCardEditor owner)
		{
			this.owner = owner;
		}

		public void OnEnter()
		{
			owner.RemoveScreenEditParameterIfActive();
		}

		public void OnExit()
		{
		}

		public void OnUpdate()
		{
			if (global::Sekai.NativeInput.Touches.Length == 0)
			{
				return;
			}
			long num = 0L;
			bool flag = false;
			while (true)
			{
				if (num >= global::Sekai.NativeInput.Touches.Length || flag)
				{
					return;
				}
				global::UnityEngine.Touch[] touches = global::Sekai.NativeInput.Touches;
				if ((uint)num >= (uint)touches.Length)
				{
					break;
				}
				global::UnityEngine.Touch touch = touches[(nint)num];
				global::UnityEngine.TouchPhase phase = touch.phase;
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileContentViewBase> list;
				if (phase != global::UnityEngine.TouchPhase.Ended)
				{
					if (phase == global::UnityEngine.TouchPhase.Moved)
					{
						if (!owner.TryGetRaycastHitAllContent(touch.position, enableLockAnimation: true, out var hitContents, out var _, out var hitMenu))
						{
							flag = false;
							goto IL_036a;
						}
						if (hitMenu)
						{
							flag = false;
							goto IL_036a;
						}
						list = hitContents;
						goto IL_0319;
					}
					if (phase == global::UnityEngine.TouchPhase.Began)
					{
						inputScreenPosition = touch.position;
						flag = false;
						goto IL_036a;
					}
				}
				else
				{
					if (!owner.TryGetRaycastHitAllContent(touch.position, enableLockAnimation: true, out var hitContents2, out var _, out var hitMenu2))
					{
						flag = false;
						goto IL_036a;
					}
					if (hitMenu2)
					{
						flag = false;
						goto IL_036a;
					}
					global::UnityEngine.Vector2 position = touch.position;
					float x = inputScreenPosition.x;
					float y = inputScreenPosition.y;
					if ((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y) + 0f < 0.1f)
					{
						list = hitContents2;
						goto IL_0319;
					}
				}
				flag = false;
				goto IL_036a;
				IL_0319:
				owner.SelectEditTarget(list[0], isPlaySound: true, isSelectFromHierarchy: false);
				flag = true;
				IL_036a:
				num++;
			}
			throw new global::System.IndexOutOfRangeException();
		}
	}
}
