using System;
using System.Globalization;

namespace Microsoft.Tools.RegAsm
{
	// Token: 0x02000007 RID: 7
	internal class Abbrevs
	{
		// Token: 0x0600000B RID: 11 RVA: 0x00002150 File Offset: 0x00000350
		internal Abbrevs(string[] aOptions)
		{
			this.m_aOptions = new string[aOptions.Length];
			this.m_bRequiresValue = new bool[aOptions.Length];
			this.m_bCanHaveValue = new bool[aOptions.Length];
			for (int i = 0; i < aOptions.Length; i++)
			{
				string text = aOptions[i].ToLower(CultureInfo.InvariantCulture);
				if (text.StartsWith("*", StringComparison.Ordinal))
				{
					this.m_bRequiresValue[i] = true;
					this.m_bCanHaveValue[i] = true;
					text = text.Substring(1);
				}
				else if (text.StartsWith("+", StringComparison.Ordinal))
				{
					this.m_bRequiresValue[i] = false;
					this.m_bCanHaveValue[i] = true;
					text = text.Substring(1);
				}
				this.m_aOptions[i] = text;
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002204 File Offset: 0x00000404
		internal string Lookup(string strOpt, out bool bRequiresValue, out bool bCanHaveValue)
		{
			bool flag = false;
			int num = -1;
			for (int i = 0; i < this.m_aOptions.Length; i++)
			{
				if (strOpt.Equals(this.m_aOptions[i], StringComparison.OrdinalIgnoreCase))
				{
					bRequiresValue = this.m_bRequiresValue[i];
					bCanHaveValue = this.m_bCanHaveValue[i];
					return this.m_aOptions[i];
				}
				if (this.m_aOptions[i].StartsWith(strOpt, StringComparison.OrdinalIgnoreCase))
				{
					if (flag)
					{
						throw new ApplicationException(Resource.FormatString("Err_AmbigousOption", strOpt));
					}
					flag = true;
					num = i;
				}
			}
			if (flag)
			{
				bRequiresValue = this.m_bRequiresValue[num];
				bCanHaveValue = this.m_bCanHaveValue[num];
				return this.m_aOptions[num];
			}
			throw new ApplicationException(Resource.FormatString("Err_UnknownOption", strOpt));
		}

		// Token: 0x04000053 RID: 83
		private string[] m_aOptions;

		// Token: 0x04000054 RID: 84
		private bool[] m_bRequiresValue;

		// Token: 0x04000055 RID: 85
		private bool[] m_bCanHaveValue;
	}
}
