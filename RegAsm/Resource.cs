using System;
using System.Globalization;
using System.Reflection;
using System.Resources;

namespace Microsoft.Tools.RegAsm
{
	// Token: 0x02000005 RID: 5
	internal static class Resource
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002048 File Offset: 0x00000248
		private static void InitResourceManager()
		{
			if (Resource._resmgr == null)
			{
				Resource._resmgr = new ResourceManager("RegAsm", Assembly.GetAssembly(typeof(RegAsm)));
			}
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002070 File Offset: 0x00000270
		internal static string GetString(string key)
		{
			string stringIfExists = Resource.GetStringIfExists(key);
			if (stringIfExists == null)
			{
				//throw new ApplicationException("FATAL: Resource string for '" + key + "' is null");
				return "";
			}
			return stringIfExists;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020A0 File Offset: 0x000002A0
		internal static string GetStringIfExists(string key)
		{
			Resource.InitResourceManager();
			return Resource._resmgr.GetString(key, null);
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000020C0 File Offset: 0x000002C0
		internal static string FormatString(string key)
		{
			try
			{
                return Resource.GetString(key);
            }
			catch (Exception ex)
			{
				return "";
			}
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000020C8 File Offset: 0x000002C8
		internal static string FormatString(string key, object a1)
		{
            try
            {
                return string.Format(CultureInfo.CurrentCulture, Resource.GetString(key), new object[]
				{
					a1
				});
            }
            catch (Exception ex)
            {
                return "";
            }
        }

		// Token: 0x06000006 RID: 6 RVA: 0x000020E4 File Offset: 0x000002E4
		internal static string FormatString(string key, object a1, object a2)
		{
			return string.Format(CultureInfo.CurrentCulture, Resource.GetString(key), new object[]
			{
				a1,
				a2
			});
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002104 File Offset: 0x00000304
		internal static string FormatString(string key, object a1, object a2, object a3)
		{
			return string.Format(CultureInfo.CurrentCulture, Resource.GetString(key), new object[]
			{
				a1,
				a2,
				a3
			});
		}

		// Token: 0x04000050 RID: 80
		private static ResourceManager _resmgr;
	}
}
