namespace Sekai.CustomProfile
{
	public class ShapeCommand : EditCommandBase
	{
		private readonly ColorShapeContentViewBase content;

		private readonly GenerateShapeData prevData;

		private readonly GenerateShapeData newData;

		public ShapeCommand(ColorShapeContentViewBase content, GenerateShapeData prevData)
		{
			this.content = content;
			this.prevData = prevData;
			newData = new GenerateShapeData(this.content);
		}

		public ShapeCommand(ColorShapeContentViewBase content, GenerateShapeData prevData, GenerateShapeData newData)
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
