using System;
using System.Runtime.InteropServices;

namespace Microsoft.Tools.RegAsm
{
	// Token: 0x0200000D RID: 13
	[Guid("00020406-0000-0000-C000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComVisible(false)]
	[ComImport]
	internal interface ICreateITypeLib
	{
		// Token: 0x0600002F RID: 47
		void CreateTypeInfo();

		// Token: 0x06000030 RID: 48
		void SetName();

		// Token: 0x06000031 RID: 49
		void SetVersion();

		// Token: 0x06000032 RID: 50
		void SetGuid();

		// Token: 0x06000033 RID: 51
		void SetDocString();

		// Token: 0x06000034 RID: 52
		void SetHelpFileName();

		// Token: 0x06000035 RID: 53
		void SetHelpContext();

		// Token: 0x06000036 RID: 54
		void SetLcid();

		// Token: 0x06000037 RID: 55
		void SetLibFlags();

		// Token: 0x06000038 RID: 56
		void SaveAllChanges();
	}
}
