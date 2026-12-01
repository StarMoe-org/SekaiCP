using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;

namespace Sekai
{
	public sealed class MasterCharacterArchiveVoiceModel
	{
		private readonly global::Sekai.ApiData.MasterCharacterArchiveVoice _master;

		public int Id => _master.id;

		public int GroupId => _master.groupId;

		public int GameCharacterId => _master.gameCharacterId;

		public CharacterArchiveVoiceType VoiceType { get; }

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.MasterCharacterArchiveVoiceTagModel> VoiceTags { get; }

		public string DisplayPhrase => _master.displayPhrase;

		public string DisplayPhrase2 => _master.displayPhrase2;

		public int ExternalId => _master.externalId;

		public string AssetName => _master.assetName;

		public bool IsNextGrade => _master.isNextGrade;

		public long DisplayStartAt => _master.displayStartAt;

		public UnitType UnitType { get; }

		public bool ExistsUnitType => _master.unit != null;

		public bool ExistsVoiceTags
		{
			get
			{
				global::System.Collections.Generic.IReadOnlyList<global::Sekai.MasterCharacterArchiveVoiceTagModel> readOnlyList = VoiceTags;
				if (readOnlyList != null)
				{
					return readOnlyList.Count > 0;
				}
				return false;
			}
		}

		public bool ExistsMaster => _master != null;

		public static MasterCharacterArchiveVoiceModel CreateMasterCharacterArchiveVoiceModel(MasterLiveClearVoiceModel liveClearVoice)
		{
			global::System.Collections.Generic.IReadOnlyList<global::Sekai.ApiData.MasterCharacterArchiveVoice> masterCharacterArchiveVoices = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCharacterArchiveVoices();
			if (masterCharacterArchiveVoices != null)
			{
				global::Sekai.ApiData.MasterCharacterArchiveVoice masterCharacterArchiveVoice = masterCharacterArchiveVoices.FirstOrDefault((global::Sekai.ApiData.MasterCharacterArchiveVoice voice) =>
				{
					if (voice.characterArchiveVoiceType == CharacterArchiveVoiceType.live_result.ToString())
					{
						MasterLiveClearVoiceModel masterLiveClearVoiceModel = liveClearVoice;
						return voice.externalId == masterLiveClearVoiceModel.Id;
					}
					return false;
				});
				if (masterCharacterArchiveVoice != null)
				{
					return new MasterCharacterArchiveVoiceModel(masterCharacterArchiveVoice);
				}
			}
			global::CP.LogUtility.LogError($"MasterCharacterArchiveVoiceが存在しません > liveClearVoiceId : {liveClearVoice.Id}");
			return null;
		}

		public MasterCharacterArchiveVoiceModel(int archiveVoiceId)
			: this(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCharacterArchiveVoice(archiveVoiceId))
		{
		}

		public MasterCharacterArchiveVoiceModel(global::Sekai.ApiData.MasterCharacterArchiveVoice master)
		{
			if (master != null)
			{
				_master = master;
				VoiceType = ConvertVoiceType();
				VoiceTags = CreateVoiceTags();
				UnitType = ((_master.unit != null) ? ConvertUnitType() : UnitType.none);
			}
			else
			{
				global::CP.LogUtility.LogError("MasterCharacterArchiveVoiceModelがnullです");
			}
		}

		public bool ContainsTag(CharacterArchiveVoiceTagType tagType)
		{
			return VoiceTags.Any((MasterCharacterArchiveVoiceTagModel tag) => tag.VoiceTagType == tagType);
		}

		private CharacterArchiveVoiceType ConvertVoiceType()
		{
			if (global::System.Enum.TryParse<CharacterArchiveVoiceType>(_master.characterArchiveVoiceType, ignoreCase: true, out var result))
			{
				return result;
			}
			global::CP.LogUtility.LogError("不正なボイス種別です > " + _master.characterArchiveVoiceType);
			return CharacterArchiveVoiceType.live_cutin_normal;
		}

		private global::System.Collections.Generic.IReadOnlyList<global::Sekai.MasterCharacterArchiveVoiceTagModel> CreateVoiceTags()
		{
			global::System.Collections.Generic.List<global::Sekai.MasterCharacterArchiveVoiceTagModel> list = new global::System.Collections.Generic.List<global::Sekai.MasterCharacterArchiveVoiceTagModel>();
			int characterArchiveVoiceTagId = _master.characterArchiveVoiceTagId;
			if (characterArchiveVoiceTagId != 0)
			{
				list.Add(new MasterCharacterArchiveVoiceTagModel(characterArchiveVoiceTagId));
			}
			return list;
		}

		private UnitType ConvertUnitType()
		{
			if (global::System.Enum.TryParse<UnitType>(_master.unit, ignoreCase: true, out var result))
			{
				return result;
			}
			global::CP.LogUtility.LogError("不正なユニット種別です > " + _master.unit);
			return UnitType.none;
		}
	}
}
