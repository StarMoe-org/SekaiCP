using Sekai.Core;
using Sekai.Core.Live;

namespace Sekai
{
	public static class AnotherCutInUtility
	{

		public static bool GetAnotherCutInSupported(BootDataBase bootData)
		{
			if (bootData != null)
			{
				return true;
			}
			return false;
		}

		public static int GetParentId(int cutInId)
		{
			long num = ((long)((ulong)(cutInId * 1717986919L) >> 34 << 34) >> 34) & 0xFFFFFFFFL;
			long num2 = ((int)num + (int)((ulong)(cutInId * 1717986919L) >> 63)) * 1759218605L;
			return (int)num + (int)((ulong)(cutInId * 1717986919L) >> 63) - ((int)(((long)((ulong)num2 >> 44 << 44) >> 44) & 0xFFFFFFFFL) + (int)((ulong)num2 >> 63)) * 10000;
		}
	}
}
