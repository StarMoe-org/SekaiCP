using System;
using System.Collections.Generic;
using Sekai.UI;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class FullComboContentView : GeneralContentViewBase
	{
		private readonly string ZERO = "0";

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh fullComboEasy;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh fullComboNormal;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh fullComboHard;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh fullComboExpert;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh fullComboMaster;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh fullComboAppend;

		public override void Setup(global::Sekai.GetUserProfileResponse source)
		{
			global::Sekai.UserMusicResult[] array = CustomProfileUtility.ExcludeLimitedTimeMusic(source.userMusicResults);
			global::System.Collections.Generic.HashSet<(int, global::Sekai.MusicDifficulty)> calculatedMusicSet = new global::System.Collections.Generic.HashSet<(int, global::Sekai.MusicDifficulty)>();
			global::Sekai.UI.CustomTextMesh customTextMesh = fullComboEasy;
			string text = array?.Count((global::Sekai.UserMusicResult x) =>
			{
				FullComboContentView fullComboContentView = this;
				if (fullComboContentView is null)
				{
					throw new global::System.NullReferenceException();
				}
				if (fullComboContentView.IsMusicFullCombo(x, global::Sekai.MusicDifficulty.easy))
				{
					global::System.Collections.Generic.HashSet<(int, global::Sekai.MusicDifficulty)> hashSet = calculatedMusicSet;
					int musicId = x.musicId;
					global::Sekai.MusicDifficulty musicDifficulty = x.MusicDifficulty;
					(int, global::Sekai.MusicDifficulty) tuple = default;
					return hashSet.Add((musicId, musicDifficulty));
				}
				return false;
			}).ToString();
			if (text == null)
			{
				text = ZERO;
			}
			customTextMesh.text = text;
			global::Sekai.UI.CustomTextMesh customTextMesh2 = fullComboNormal;
			string text2 = array?.Count((global::Sekai.UserMusicResult x) =>
			{
				FullComboContentView fullComboContentView = this;
				if (fullComboContentView is null)
				{
					throw new global::System.NullReferenceException();
				}
				if (fullComboContentView.IsMusicFullCombo(x, global::Sekai.MusicDifficulty.normal))
				{
					global::System.Collections.Generic.HashSet<(int, global::Sekai.MusicDifficulty)> hashSet = calculatedMusicSet;
					int musicId = x.musicId;
					global::Sekai.MusicDifficulty musicDifficulty = x.MusicDifficulty;
					(int, global::Sekai.MusicDifficulty) tuple = default;
					return hashSet.Add((musicId, musicDifficulty));
				}
				return false;
			}).ToString();
			if (text2 == null)
			{
				text2 = ZERO;
			}
			customTextMesh2.text = text2;
			global::Sekai.UI.CustomTextMesh customTextMesh3 = fullComboHard;
			string text3 = array?.Count((global::Sekai.UserMusicResult x) =>
			{
				FullComboContentView fullComboContentView = this;
				if (fullComboContentView is null)
				{
					throw new global::System.NullReferenceException();
				}
				if (fullComboContentView.IsMusicFullCombo(x, global::Sekai.MusicDifficulty.hard))
				{
					global::System.Collections.Generic.HashSet<(int, global::Sekai.MusicDifficulty)> hashSet = calculatedMusicSet;
					int musicId = x.musicId;
					global::Sekai.MusicDifficulty musicDifficulty = x.MusicDifficulty;
					(int, global::Sekai.MusicDifficulty) tuple = default;
					return hashSet.Add((musicId, musicDifficulty));
				}
				return false;
			}).ToString();
			if (text3 == null)
			{
				text3 = ZERO;
			}
			customTextMesh3.text = text3;
			global::Sekai.UI.CustomTextMesh customTextMesh4 = fullComboExpert;
			string text4 = array?.Count((global::Sekai.UserMusicResult x) =>
			{
				FullComboContentView fullComboContentView = this;
				if (fullComboContentView is null)
				{
					throw new global::System.NullReferenceException();
				}
				if (fullComboContentView.IsMusicFullCombo(x, global::Sekai.MusicDifficulty.expert))
				{
					global::System.Collections.Generic.HashSet<(int, global::Sekai.MusicDifficulty)> hashSet = calculatedMusicSet;
					int musicId = x.musicId;
					global::Sekai.MusicDifficulty musicDifficulty = x.MusicDifficulty;
					(int, global::Sekai.MusicDifficulty) tuple = default;
					return hashSet.Add((musicId, musicDifficulty));
				}
				return false;
			}).ToString();
			if (text4 == null)
			{
				text4 = ZERO;
			}
			customTextMesh4.text = text4;
			global::Sekai.UI.CustomTextMesh customTextMesh5 = fullComboMaster;
			string text5 = array?.Count((global::Sekai.UserMusicResult x) =>
			{
				FullComboContentView fullComboContentView = this;
				if (fullComboContentView is null)
				{
					throw new global::System.NullReferenceException();
				}
				if (fullComboContentView.IsMusicFullCombo(x, global::Sekai.MusicDifficulty.master))
				{
					global::System.Collections.Generic.HashSet<(int, global::Sekai.MusicDifficulty)> hashSet = calculatedMusicSet;
					int musicId = x.musicId;
					global::Sekai.MusicDifficulty musicDifficulty = x.MusicDifficulty;
					(int, global::Sekai.MusicDifficulty) tuple = default;
					return hashSet.Add((musicId, musicDifficulty));
				}
				return false;
			}).ToString();
			if (text5 == null)
			{
				text5 = ZERO;
			}
			customTextMesh5.text = text5;
			global::Sekai.UI.CustomTextMesh customTextMesh6 = fullComboAppend;
			string text6 = array?.Count((global::Sekai.UserMusicResult x) =>
			{
				FullComboContentView fullComboContentView = this;
				if (fullComboContentView is null)
				{
					throw new global::System.NullReferenceException();
				}
				if (fullComboContentView.IsMusicFullCombo(x, global::Sekai.MusicDifficulty.append))
				{
					global::System.Collections.Generic.HashSet<(int, global::Sekai.MusicDifficulty)> hashSet = calculatedMusicSet;
					int musicId = x.musicId;
					global::Sekai.MusicDifficulty musicDifficulty = x.MusicDifficulty;
					(int, global::Sekai.MusicDifficulty) tuple = default;
					return hashSet.Add((musicId, musicDifficulty));
				}
				return false;
			}).ToString();
			if (text6 == null)
			{
				text6 = ZERO;
			}
			customTextMesh6.text = text6;
		}

		private bool IsMusicFullCombo(global::Sekai.UserMusicResult result, global::Sekai.MusicDifficulty difficulty)
		{
			if (result.MusicDifficulty == difficulty)
			{
				if (result.fullComboFlg)
				{
					return true;
				}
				return result.fullPerfectFlg;
			}
			return false;
		}

		public override void Setup(global::Sekai.GetAnotherProfileResponse source)
		{
			global::Sekai.AnotherUserMusicDifficultyClearCount[] userMusicDifficultyClearCount = source.userMusicDifficultyClearCount;
			global::Sekai.UI.CustomTextMesh customTextMesh = fullComboEasy;
			string text;
			if (userMusicDifficultyClearCount != null)
			{
				global::Sekai.AnotherUserMusicDifficultyClearCount anotherUserMusicDifficultyClearCount = userMusicDifficultyClearCount.FirstOrDefault((global::Sekai.AnotherUserMusicDifficultyClearCount x) => x.musicDifficultyType == global::Sekai.MusicDifficulty.easy.ToString());
				if (anotherUserMusicDifficultyClearCount == null)
				{
					text = ZERO;
				}
				else
				{
					text = anotherUserMusicDifficultyClearCount.fullCombo.ToString();
					if (text == null)
					{
						customTextMesh = ((userMusicDifficultyClearCount != null) ? customTextMesh : null);
						text = ZERO;
					}
					else
					{
						customTextMesh = ((userMusicDifficultyClearCount != null) ? customTextMesh : null);
					}
				}
			}
			else
			{
				text = ZERO;
			}
			customTextMesh.text = text;
			global::Sekai.AnotherUserMusicDifficultyClearCount[] userMusicDifficultyClearCount2 = source.userMusicDifficultyClearCount;
			global::Sekai.UI.CustomTextMesh customTextMesh2 = fullComboNormal;
			string text2;
			if (userMusicDifficultyClearCount2 != null)
			{
				global::Sekai.AnotherUserMusicDifficultyClearCount anotherUserMusicDifficultyClearCount2 = userMusicDifficultyClearCount2.FirstOrDefault((global::Sekai.AnotherUserMusicDifficultyClearCount x) => x.musicDifficultyType == global::Sekai.MusicDifficulty.normal.ToString());
				if (anotherUserMusicDifficultyClearCount2 == null)
				{
					text2 = ZERO;
				}
				else
				{
					text2 = anotherUserMusicDifficultyClearCount2.fullCombo.ToString();
					if (text2 == null)
					{
						customTextMesh2 = ((userMusicDifficultyClearCount2 != null) ? customTextMesh2 : null);
						text2 = ZERO;
					}
					else
					{
						customTextMesh2 = ((userMusicDifficultyClearCount2 != null) ? customTextMesh2 : null);
					}
				}
			}
			else
			{
				text2 = ZERO;
			}
			customTextMesh2.text = text2;
			global::Sekai.AnotherUserMusicDifficultyClearCount[] userMusicDifficultyClearCount3 = source.userMusicDifficultyClearCount;
			global::Sekai.UI.CustomTextMesh customTextMesh3 = fullComboHard;
			string text3;
			if (userMusicDifficultyClearCount3 != null)
			{
				global::Sekai.AnotherUserMusicDifficultyClearCount anotherUserMusicDifficultyClearCount3 = userMusicDifficultyClearCount3.FirstOrDefault((global::Sekai.AnotherUserMusicDifficultyClearCount x) => x.musicDifficultyType == global::Sekai.MusicDifficulty.hard.ToString());
				if (anotherUserMusicDifficultyClearCount3 == null)
				{
					text3 = ZERO;
				}
				else
				{
					text3 = anotherUserMusicDifficultyClearCount3.fullCombo.ToString();
					if (text3 == null)
					{
						customTextMesh3 = ((userMusicDifficultyClearCount3 != null) ? customTextMesh3 : null);
						text3 = ZERO;
					}
					else
					{
						customTextMesh3 = ((userMusicDifficultyClearCount3 != null) ? customTextMesh3 : null);
					}
				}
			}
			else
			{
				text3 = ZERO;
			}
			customTextMesh3.text = text3;
			global::Sekai.AnotherUserMusicDifficultyClearCount[] userMusicDifficultyClearCount4 = source.userMusicDifficultyClearCount;
			global::Sekai.UI.CustomTextMesh customTextMesh4 = fullComboExpert;
			string text4;
			if (userMusicDifficultyClearCount4 != null)
			{
				global::Sekai.AnotherUserMusicDifficultyClearCount anotherUserMusicDifficultyClearCount4 = userMusicDifficultyClearCount4.FirstOrDefault((global::Sekai.AnotherUserMusicDifficultyClearCount x) => x.musicDifficultyType == global::Sekai.MusicDifficulty.expert.ToString());
				if (anotherUserMusicDifficultyClearCount4 == null)
				{
					text4 = ZERO;
				}
				else
				{
					text4 = anotherUserMusicDifficultyClearCount4.fullCombo.ToString();
					if (text4 == null)
					{
						customTextMesh4 = ((userMusicDifficultyClearCount4 != null) ? customTextMesh4 : null);
						text4 = ZERO;
					}
					else
					{
						customTextMesh4 = ((userMusicDifficultyClearCount4 != null) ? customTextMesh4 : null);
					}
				}
			}
			else
			{
				text4 = ZERO;
			}
			customTextMesh4.text = text4;
			global::Sekai.AnotherUserMusicDifficultyClearCount[] userMusicDifficultyClearCount5 = source.userMusicDifficultyClearCount;
			global::Sekai.UI.CustomTextMesh customTextMesh5 = fullComboMaster;
			string text5;
			if (userMusicDifficultyClearCount5 != null)
			{
				global::Sekai.AnotherUserMusicDifficultyClearCount anotherUserMusicDifficultyClearCount5 = userMusicDifficultyClearCount5.FirstOrDefault((global::Sekai.AnotherUserMusicDifficultyClearCount x) => x.musicDifficultyType == global::Sekai.MusicDifficulty.master.ToString());
				if (anotherUserMusicDifficultyClearCount5 == null)
				{
					text5 = ZERO;
				}
				else
				{
					text5 = anotherUserMusicDifficultyClearCount5.fullCombo.ToString();
					if (text5 == null)
					{
						customTextMesh5 = ((userMusicDifficultyClearCount5 != null) ? customTextMesh5 : null);
						text5 = ZERO;
					}
					else
					{
						customTextMesh5 = ((userMusicDifficultyClearCount5 != null) ? customTextMesh5 : null);
					}
				}
			}
			else
			{
				text5 = ZERO;
			}
			customTextMesh5.text = text5;
			global::Sekai.AnotherUserMusicDifficultyClearCount[] userMusicDifficultyClearCount6 = source.userMusicDifficultyClearCount;
			global::Sekai.UI.CustomTextMesh customTextMesh6 = fullComboAppend;
			string text6;
			if (userMusicDifficultyClearCount6 != null)
			{
				global::Sekai.AnotherUserMusicDifficultyClearCount anotherUserMusicDifficultyClearCount6 = userMusicDifficultyClearCount6.FirstOrDefault((global::Sekai.AnotherUserMusicDifficultyClearCount x) => x.musicDifficultyType == global::Sekai.MusicDifficulty.append.ToString());
				if (anotherUserMusicDifficultyClearCount6 == null)
				{
					text6 = ZERO;
				}
				else
				{
					text6 = anotherUserMusicDifficultyClearCount6.fullCombo.ToString();
					if (text6 == null)
					{
						customTextMesh6 = ((userMusicDifficultyClearCount6 != null) ? customTextMesh6 : null);
						text6 = ZERO;
					}
					else
					{
						customTextMesh6 = ((userMusicDifficultyClearCount6 != null) ? customTextMesh6 : null);
					}
				}
			}
			else
			{
				text6 = ZERO;
			}
			customTextMesh6.text = text6;
		}

		public override void Release()
		{
		}
	}
}
