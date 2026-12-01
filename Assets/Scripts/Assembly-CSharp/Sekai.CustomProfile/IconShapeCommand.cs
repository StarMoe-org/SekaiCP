namespace Sekai.CustomProfile
{
	public class IconShapeCommand : EditCommandBase
	{
		private readonly IconShapeContentView content;

		private readonly GenerateIconShapeData prevData;

		private readonly GenerateIconShapeData newData;

		public IconShapeCommand(IconShapeContentView content, GenerateIconShapeData prevData, GenerateIconShapeData newData)
		{
			this.content = content;
			this.prevData = prevData;
			this.newData = newData;
		}

		public override void Execute()
		{
		}

		public override void Undo()
		{
			content.Refresh(prevData);
		}

		public override void Redo()
		{
			content.Refresh(newData);
		}

		public override void Dispose()
		{
		}
	}
}
