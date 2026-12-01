using System;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class BillingRefundPenalty : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("penaltyCount")]
		public int penaltyCount;

		[global::MessagePack.KeyAttribute("penaltyEndAt")]
		public ulong penaltyEndAt;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime EndTime { get; private set; }

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			EndTime = TimeUtility.TimestampToDateTime(penaltyEndAt);
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}
	}
}
