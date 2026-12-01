using System;
using Sekai.Constants;

namespace Sekai.Extensions
{
	public static class VirtualLiveCurrencyTypeExtensions
	{
		public static global::Sekai.Constants.ResourceType ToResourceType(this global::Sekai.VirtualLiveCurrencyType self)
		{
			if ((uint)self <= 3u)
			{
				return self switch
				{
					global::Sekai.VirtualLiveCurrencyType.VirtualCoin => (global::Sekai.Constants.ResourceType)self, 
					global::Sekai.VirtualLiveCurrencyType.OverrideCost => throw new global::System.ArgumentException($"上書きコストのリソース種別はマスタから解決してください {(global::Sekai.VirtualLiveCurrencyType.OverrideCost)}"), 
					global::Sekai.VirtualLiveCurrencyType.ColorfulPass => global::Sekai.Constants.ResourceType.colorful_pass_benefit, 
					_ => global::Sekai.Constants.ResourceType.jewel, 
				};
			}
			throw new global::System.ArgumentOutOfRangeException("self", self, $"unknown VirtualLiveCurrencyType {self}");
		}

		public static global::Sekai.CheerMessageResourceType ToCheerMessageResourceType(this global::Sekai.VirtualLiveCurrencyType self)
		{
			if ((uint)self <= 3u)
			{
				switch (self)
				{
				default:
					return (global::Sekai.CheerMessageResourceType)self;
				case global::Sekai.VirtualLiveCurrencyType.Jewel:
					return (global::Sekai.CheerMessageResourceType)self;
				case global::Sekai.VirtualLiveCurrencyType.ColorfulPass:
					throw new global::System.ArgumentException($"カラフルパスは応援メッセージのリソース種別に対応しません {(global::Sekai.VirtualLiveCurrencyType.ColorfulPass)}", "self");
				case global::Sekai.VirtualLiveCurrencyType.VirtualCoin:
				case global::Sekai.VirtualLiveCurrencyType.OverrideCost:
					return global::Sekai.CheerMessageResourceType.virtual_coin;
				}
			}
			throw new global::System.ArgumentOutOfRangeException("self", self, $"unknown VirtualLiveCurrencyType {self}");
		}
	}
}
