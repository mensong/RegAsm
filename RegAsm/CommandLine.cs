using System;

namespace Microsoft.Tools.RegAsm
{
	// Token: 0x02000008 RID: 8
	internal class CommandLine
	{
		// Token: 0x0600000D RID: 13 RVA: 0x000022B0 File Offset: 0x000004B0
		internal CommandLine(string[] aArgs, string[] aValidOpts)
		{
			this.m_sValidOptions = new Abbrevs(aValidOpts);
			string[] array = new string[aArgs.Length];
			Option[] array2 = new Option[aArgs.Length];
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < aArgs.Length; i++)
			{
				if (aArgs[i].StartsWith("/", StringComparison.Ordinal) || aArgs[i].StartsWith("-", StringComparison.Ordinal))
				{
					string strValue = null;
					int num3 = aArgs[i].IndexOfAny(new char[]
					{
						':',
						'='
					});
					string text;
					if (num3 == -1)
					{
						text = aArgs[i].Substring(1);
					}
					else
					{
						text = aArgs[i].Substring(1, num3 - 1);
					}
					bool flag;
					bool flag2;
					text = this.m_sValidOptions.Lookup(text, out flag, out flag2);
					if (!flag2 && num3 != -1)
					{
						throw new ApplicationException(Resource.FormatString("Err_NoValueRequired", text));
					}
					if (flag && num3 == -1)
					{
						throw new ApplicationException(Resource.FormatString("Err_ValueRequired", text));
					}
					if (flag2 && num3 != -1)
					{
						if (num3 == aArgs[i].Length - 1)
						{
							if (i + 1 == aArgs.Length)
							{
								throw new ApplicationException(Resource.FormatString("Err_ValueRequired", text));
							}
							if (aArgs[i + 1].StartsWith("/", StringComparison.Ordinal) || aArgs[i + 1].StartsWith("-", StringComparison.Ordinal))
							{
								throw new ApplicationException(Resource.FormatString("Err_ValueRequired", text));
							}
							strValue = aArgs[i + 1];
							i++;
						}
						else
						{
							strValue = aArgs[i].Substring(num3 + 1);
						}
					}
					array2[num2++] = new Option(text, strValue);
				}
				else
				{
					array[num++] = aArgs[i];
				}
			}
			this.m_aArgList = new string[num];
			this.m_aOptList = new Option[num2];
			Array.Copy(array, this.m_aArgList, num);
			Array.Copy(array2, this.m_aOptList, num2);
			this.m_iArgCursor = 0;
			this.m_iOptCursor = 0;
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000E RID: 14 RVA: 0x00002484 File Offset: 0x00000684
		internal int NumArgs
		{
			get
			{
				return this.m_aArgList.Length;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000F RID: 15 RVA: 0x0000248E File Offset: 0x0000068E
		internal int NumOpts
		{
			get
			{
				return this.m_aOptList.Length;
			}
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002498 File Offset: 0x00000698
		internal string GetNextArg()
		{
			if (this.m_iArgCursor >= this.m_aArgList.Length)
			{
				return null;
			}
			string[] aArgList = this.m_aArgList;
			int iArgCursor = this.m_iArgCursor;
			this.m_iArgCursor = iArgCursor + 1;
			return aArgList[iArgCursor];
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000024D0 File Offset: 0x000006D0
		internal Option GetNextOption()
		{
			if (this.m_iOptCursor >= this.m_aOptList.Length)
			{
				return null;
			}
			Option[] aOptList = this.m_aOptList;
			int iOptCursor = this.m_iOptCursor;
			this.m_iOptCursor = iOptCursor + 1;
			return aOptList[iOptCursor];
		}

		// Token: 0x04000056 RID: 86
		private string[] m_aArgList;

		// Token: 0x04000057 RID: 87
		private Option[] m_aOptList;

		// Token: 0x04000058 RID: 88
		private int m_iArgCursor;

		// Token: 0x04000059 RID: 89
		private int m_iOptCursor;

		// Token: 0x0400005A RID: 90
		private Abbrevs m_sValidOptions;
	}
}
