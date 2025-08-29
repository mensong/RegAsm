using System;

namespace Microsoft.Tools.RegAsm
{
	// Token: 0x02000011 RID: 17
	internal static class Output
	{
		// Token: 0x0600003F RID: 63 RVA: 0x000040ED File Offset: 0x000022ED
		internal static void WriteError(string message)
		{
			Output.WriteError(message, 0);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x000040F8 File Offset: 0x000022F8
		internal static void WriteError(string message, int errorNumber)
		{
			string format = "RegAsm : error RA{1:0000} : {0}";
			Console.Error.WriteLine(format, message, errorNumber);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00004120 File Offset: 0x00002320
		internal static void WriteError(Exception e)
		{
			string text = "";
			if (e.Message != null)
			{
				text += e.Message;
			}
			else
			{
				text += e.GetType().ToString();
			}
			Output.WriteError(text);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00004164 File Offset: 0x00002364
		internal static void WriteWarning(string message)
		{
			if (!Output.s_bSilent)
			{
				string format = "RegAsm : warning RA0000 : {0}";
				Console.Error.WriteLine(format, message);
			}
		}

		// Token: 0x06000043 RID: 67 RVA: 0x0000418A File Offset: 0x0000238A
		internal static void WriteInfo(string message)
		{
			if (!Output.s_bSilent)
			{
				Console.WriteLine(message);
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00004199 File Offset: 0x00002399
		internal static void SetSilent(bool silent)
		{
			Output.s_bSilent = silent;
		}

		// Token: 0x0400007D RID: 125
		private static bool s_bSilent;
	}
}
