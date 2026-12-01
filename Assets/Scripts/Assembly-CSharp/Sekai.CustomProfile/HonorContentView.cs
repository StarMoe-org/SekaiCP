using UnityEngine;

namespace Sekai.CustomProfile
{
	public class HonorContentView : ProfileContentViewBase
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup canvasGroup;

		public override ContentType Type => ContentType.Honor;

		public override bool IsLoadResource => Honor?.IsLoading ?? false;

		public override float Alpha
		{
			get
			{
				return canvasGroup.alpha;
			}
			set
			{
				canvasGroup.alpha = value;
			}
		}

		public override bool Editable
		{
			get
			{
				return canvasGroup.blocksRaycasts;
			}
			set
			{
				canvasGroup.blocksRaycasts = true;
			}
		}

		public override bool Duplicatable => true;

		public int DataId => Honor.Id;

		public bool FullSize { get; private set; }

		public global::Sekai.IUIPartsHonor Honor { get; private set; }

		public int MissionProgress { get; private set; }

		public global::Sekai.HonorCustomize Customize { get; private set; }

		public void Refresh(global::Sekai.MasterHonor masterData, int level, int missionProgress, bool fullSize, global::Sekai.HonorCustomize customize = default(global::Sekai.HonorCustomize))
		{
			MissionProgress = missionProgress;
			Customize = customize;
			Honor = global::Sekai.HonorUtility.Instantiate(transform: transform, master: masterData, level: level, missionProgress: missionProgress, slot: fullSize ? global::Sekai.HonorSlot.main : global::Sekai.HonorSlot.sub1, size: global::Sekai.UIPartsHonorImage.Size.L, emitEffect: true, customize: customize);
			FullSize = fullSize;
			RectTransform.sizeDelta = Honor.SizeDelta;
		}

		public void Refresh(global::Sekai.MasterBondsHonor masterData, int level, int wordId, bool fullSize, bool inverse, bool configurableUnitVirtualSinger)
		{
			Honor = global::Sekai.HonorUtility.Instantiate(transform: transform, master: masterData, viewType: configurableUnitVirtualSinger ? ((!inverse) ? global::Sekai.HonorViewType.normal_unit_virtual_singer : global::Sekai.HonorViewType.reverse_unit_virtual_singer) : (inverse ? global::Sekai.HonorViewType.reverse : global::Sekai.HonorViewType.normal), level: level, wordId: wordId, slot: fullSize ? global::Sekai.HonorSlot.main : global::Sekai.HonorSlot.sub1, size: global::Sekai.UIPartsHonorImage.Size.L, emitEffect: false);
			FullSize = fullSize;
			RectTransform.sizeDelta = Honor.SizeDelta;
		}
	}
}
