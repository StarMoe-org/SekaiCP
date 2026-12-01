using System;
using CP;
using Sekai.ApiData;

namespace Sekai
{
	public sealed class MasterCharacterArchiveVoiceTagModel
	{
		private readonly global::Sekai.ApiData.MasterCharacterArchiveVoiceTag _master;

		public int Id => _master.id;

		public int Seq => _master.seq;

		public CharacterArchiveVoiceTagType VoiceTagType { get; }

		public string TagName => _master.name;

		public MasterCharacterArchiveVoiceTagModel(int tagId)
		{
			global::Sekai.ApiData.MasterCharacterArchiveVoiceTag masterCharacterArchiveVoiceTag = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCharacterArchiveVoiceTag(tagId);
			if (masterCharacterArchiveVoiceTag != null)
			{
				_master = masterCharacterArchiveVoiceTag;
				VoiceTagType = ConvertTagType();
			}
			else
			{
				global::CP.LogUtility.LogError("MasterCharacterArchiveVoiceTagModelがnullです");
			}
		}

		private CharacterArchiveVoiceTagType ConvertTagType()
		{
			if (global::System.Enum.TryParse<CharacterArchiveVoiceTagType>(_master.characterArchiveVoiceTagType, ignoreCase: true, out var result))
			{
				return result;
			}
			global::CP.LogUtility.LogError("不正なタグ種別です > " + _master.characterArchiveVoiceTagType);
			return CharacterArchiveVoiceTagType.live_cutin;
		}
	}
}
