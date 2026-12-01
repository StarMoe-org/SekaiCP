using System;
using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserCardEpisode : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("cardEpisodeId")]
		public int cardEpisodeId;

		[global::MessagePack.KeyAttribute("scenarioStatus")]
		public string scenarioStatus;

		[global::MessagePack.KeyAttribute("scenarioStatusReasons")]
		public string[] scenarioStatusReasons;

		[global::MessagePack.KeyAttribute("isNotSkipped")]
		public bool isNotSkipped;

		[global::MessagePack.IgnoreMemberAttribute]
		public EpisodeStatus ScenarioStatus { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsReleased => ScenarioStatus == EpisodeStatus.released;

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsAlreadyRead => ScenarioStatus == EpisodeStatus.already_read;

		[global::MessagePack.IgnoreMemberAttribute]
		public EpisodeStatusReason[] ScenarioStatusReasons
		{
			get
			{
				string[] array = scenarioStatusReasons;
				if (array != null)
				{
					return global::System.Array.ConvertAll(array, (string reason) => global::CP.TextUtility.StringToEnum(reason, EpisodeStatusReason.unread_before_scenario));
				}
				return null;
			}
		}

		public UserCardEpisode(UserCardEpisode source)
		{
			cardEpisodeId = source.cardEpisodeId;
			scenarioStatus = ((!string.IsNullOrEmpty(source.scenarioStatus)) ? string.Intern(source.scenarioStatus) : string.Empty);
			ScenarioStatus = global::CP.TextUtility.StringToEnum(scenarioStatus, EpisodeStatus.unreleased);
			scenarioStatusReasons = new string[source.scenarioStatusReasons.Length];
			string[] array = scenarioStatusReasons;
			long num = 0L;
			while (true)
			{
				int num2 = array.Length;
				if (num >= num2)
				{
					break;
				}
				string[] array2 = source.scenarioStatusReasons;
				if ((uint)num >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)num >= (uint)num2)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[(nint)num] = array2[(nint)num];
				array = scenarioStatusReasons;
				num++;
			}
			isNotSkipped = source.isNotSkipped;
		}

		public UserCardEpisode()
		{
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			scenarioStatus = ((!string.IsNullOrEmpty(scenarioStatus)) ? string.Intern(scenarioStatus) : string.Empty);
			ScenarioStatus = global::CP.TextUtility.StringToEnum(scenarioStatus, EpisodeStatus.unreleased);
		}

		public void OnBeforeSerialize()
		{
		}
	}
}
