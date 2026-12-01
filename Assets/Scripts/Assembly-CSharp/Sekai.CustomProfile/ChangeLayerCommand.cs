namespace Sekai.CustomProfile
{
	public class ChangeLayerCommand : EditCommandBase
	{
		private readonly IContentAccesable accesable;

		private readonly int prevLayer;

		private readonly int newLayer;

		public ChangeLayerCommand(IContentAccesable accesable, int newLayer)
		{
			this.accesable = accesable;
			IContentAccesable contentAccesable = this.accesable;
			this.newLayer = newLayer;
			prevLayer = contentAccesable.Layer;
		}

		public ChangeLayerCommand(IContentAccesable accesable, int prevLayer, int newLayer)
		{
			this.accesable = accesable;
			this.prevLayer = prevLayer;
			this.newLayer = newLayer;
		}

		public override void Execute()
		{
			accesable.Layer = newLayer;
		}

		public override void Undo()
		{
			accesable.Layer = prevLayer;
		}

		public override void Redo()
		{
			accesable.Layer = newLayer;
		}

		public override void Dispose()
		{
		}
	}
}
