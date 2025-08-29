using System;
using System.Runtime.InteropServices;

namespace Microsoft.Tools.RegAsm
{
	// Token: 0x02000010 RID: 16
	internal sealed class RegAsmOptions
	{
		// Token: 0x04000071 RID: 113
		internal string m_strAssemblyName;

		// Token: 0x04000072 RID: 114
		internal string m_strTypeLibName;

		// Token: 0x04000073 RID: 115
		internal bool m_bRegister = true;

		// Token: 0x04000074 RID: 116
		internal bool m_bSetCodeBase;

		// Token: 0x04000075 RID: 117
		internal string m_strRegFileName;

		// Token: 0x04000076 RID: 118
		internal bool m_bNoLogo;

		// Token: 0x04000077 RID: 119
		internal bool m_bSilentMode;

		// Token: 0x04000078 RID: 120
		internal bool m_bVerboseMode;

		// Token: 0x04000079 RID: 121
		internal bool m_bTypeLibSpecified;

		// Token: 0x0400007A RID: 122
		internal bool m_bRegFileSpecified;

		// Token: 0x0400007B RID: 123
		internal TypeLibExporterFlags m_Flags;

		// Token: 0x0400007C RID: 124
		internal string m_strAsmPath;
	}
}
