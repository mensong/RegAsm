using System;
using System.Runtime.InteropServices;

namespace Microsoft.Tools.RegAsm
{
	// Token: 0x0200000F RID: 15
	internal class RemoteRegAsm : MarshalByRefObject
	{
		// Token: 0x0600003C RID: 60 RVA: 0x00004060 File Offset: 0x00002260
		internal int Run(string strAssemblyName, string strTypeLibName, 
			bool bRegister, bool bSetCodeBase, string strRegFileName, 
			bool bNoLogo, bool bSilentMode, bool bVerboseMode, bool bTypeLibSpecified, 
			bool bRegFileSpecified, TypeLibExporterFlags Flags, string strAsmPath)
		{
			return RegCode.Run(new RegAsmOptions
			{
				m_strAssemblyName = strAssemblyName,
				m_strTypeLibName = strTypeLibName,
				m_bRegister = bRegister,
				m_bSetCodeBase = bSetCodeBase,
				m_strRegFileName = strRegFileName,
				m_bNoLogo = bNoLogo,
				m_bSilentMode = bSilentMode,
				m_bVerboseMode = bVerboseMode,
				m_bTypeLibSpecified = bTypeLibSpecified,
				m_bRegFileSpecified = bRegFileSpecified,
				m_Flags = Flags,
				m_strAsmPath = strAsmPath
			});
		}
	}
}
