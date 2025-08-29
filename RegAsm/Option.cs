using System;

namespace Microsoft.Tools.RegAsm
{
	// Token: 0x02000006 RID: 6
	internal class Option
	{
		// Token: 0x06000008 RID: 8 RVA: 0x00002128 File Offset: 0x00000328
		internal Option(string strName, string strValue)
		{
			this.m_strName = strName;
			this.m_strValue = strValue;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000009 RID: 9 RVA: 0x0000213E File Offset: 0x0000033E
		internal string Name
		{
			get
			{
				return this.m_strName;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000A RID: 10 RVA: 0x00002146 File Offset: 0x00000346
		internal string Value
		{
			get
			{
				return this.m_strValue;
			}
		}

		// Token: 0x04000051 RID: 81
		private string m_strName;

		// Token: 0x04000052 RID: 82
		private string m_strValue;
	}
}
