using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Microsoft.Tools.RegAsm
{
	// Token: 0x0200000E RID: 14
	internal class ExporterCallback : ITypeLibExporterNotifySink
	{
		// Token: 0x06000039 RID: 57 RVA: 0x00003FE4 File Offset: 0x000021E4
		public void ReportEvent(ExporterEventKind EventKind, int EventCode, string EventMsg)
		{
			if (EventKind == ExporterEventKind.NOTIF_TYPECONVERTED)
			{
				if (RegCode.s_Options.m_bVerboseMode)
				{
					Output.WriteInfo(EventMsg);
					return;
				}
			}
			else
			{
				Output.WriteInfo(EventMsg);
			}
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00004004 File Offset: 0x00002204
		public object ResolveRef(Assembly asm)
		{
			string directoryName = Path.GetDirectoryName(asm.Location);
			string name = asm.GetName().Name;
			string text = Path.Combine(directoryName, name) + ".tlb";
			if (RegCode.s_Options.m_bVerboseMode)
			{
				Output.WriteInfo(Resource.FormatString("Msg_AutoExpAndRegAssembly", name, text));
			}
			return RegCode.DoExportAndRegister(asm, text);
		}
	}
}
