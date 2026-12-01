using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class EventStoryEpisodeFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.EventStoryEpisode>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public EventStoryEpisodeFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "eventStoryId", 1 },
				{ "gameCharacterId", 2 },
				{ "episodeNo", 3 },
				{ "title", 4 },
				{ "assetbundleName", 5 },
				{ "scenarioId", 6 },
				{ "releaseConditionId", 7 },
				{ "episodeRewards", 8 }
			};
			____stringByteKeys = new byte[9][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventStoryId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("episodeNo"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("title"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("assetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("scenarioId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("releaseConditionId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("episodeRewards")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.EventStoryEpisode value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)value).OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 9) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.eventStoryId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.gameCharacterId, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.episodeNo);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.title, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.assetbundleName, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.scenarioId, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.releaseConditionId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
				return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.EpisodeReward[]>().Serialize(ref bytes, num, value.episodeRewards, formatterResolver);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.EventStoryEpisode Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.EventStoryEpisode eventStoryEpisode;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				eventStoryEpisode = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.EpisodeReward[] episodeRewards;
				int releaseConditionId;
				string scenarioId;
				string assetbundleName;
				string title;
				int episodeNo;
				int? gameCharacterId;
				int eventStoryId;
				int id;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					episodeRewards = null;
					releaseConditionId = 0;
					scenarioId = null;
					assetbundleName = null;
					title = null;
					episodeNo = 0;
					gameCharacterId = null;
					eventStoryId = 0;
					id = 0;
					int num4 = 0;
					int num5 = num3;
					int num6;
					int num7;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num5, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num6 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 8u)
						{
							switch (value)
							{
							case 8:
								episodeRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.EpisodeReward[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 7:
								releaseConditionId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 6:
								scenarioId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 5:
								assetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 4:
								title = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 3:
								episodeNo = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 2:
								gameCharacterId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 1:
								eventStoryId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							default:
								id = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
						}
						num7 = readSize;
						if (num4 + 1 == num)
						{
							break;
						}
						num5 = num7 + (num6 + num5);
						num4++;
					}
					num8 = num7 + (num6 + num5);
				}
				else
				{
					int num9 = num2 + offset;
					episodeRewards = null;
					releaseConditionId = 0;
					scenarioId = null;
					assetbundleName = null;
					title = null;
					episodeNo = 0;
					gameCharacterId = null;
					eventStoryId = 0;
					id = 0;
					num8 = num9;
				}
				readSize = num8 - offset;
				eventStoryEpisode = new global::Sekai.EventStoryEpisode();
				eventStoryEpisode.id = id;
				eventStoryEpisode.eventStoryId = eventStoryId;
				eventStoryEpisode.gameCharacterId = gameCharacterId;
				eventStoryEpisode.episodeNo = episodeNo;
				eventStoryEpisode.title = title;
				eventStoryEpisode.assetbundleName = assetbundleName;
				eventStoryEpisode.scenarioId = scenarioId;
				eventStoryEpisode.releaseConditionId = releaseConditionId;
				eventStoryEpisode.episodeRewards = episodeRewards;
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)eventStoryEpisode).OnAfterDeserialize();
			}
			return eventStoryEpisode;
		}
	}
}
