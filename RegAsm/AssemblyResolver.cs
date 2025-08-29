using System;
using System.IO;
using System.Reflection;

namespace Microsoft.Tools.RegAsm
{
	// Token: 0x0200000C RID: 12
	internal class AssemblyResolver
	{
		// Token: 0x0600002D RID: 45 RVA: 0x00003E64 File Offset: 0x00002064
		internal AssemblyResolver(string asmpaths)
		{
			if (asmpaths != null)
			{
				this.m_lstPaths = asmpaths.Split(new char[]
				{
					';'
				});
			}
			else
			{
				this.m_lstPaths = null;
			}
			AppDomain.CurrentDomain.ReflectionOnlyAssemblyResolve += this.ResolveAssembly;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00003EB0 File Offset: 0x000020B0
		private Assembly ResolveAssembly(object sender, ResolveEventArgs args)
		{
			string name = args.Name;
			Assembly assembly = null;
			if (this.m_lstPaths == null)
			{
				string assemblyString = AppDomain.CurrentDomain.ApplyPolicy(name);
				assembly = Assembly.ReflectionOnlyLoad(assemblyString);
			}
			else
			{
				AssemblyName assemblyName = new AssemblyName(name);
				name = assemblyName.Name;
				string str = name + ".dll";
				foreach (string str2 in this.m_lstPaths)
				{
					string text = str2 + "\\" + str;
					if (File.Exists(text))
					{
						assembly = Assembly.ReflectionOnlyLoadFrom(text);
						break;
					}
				}
				if (assembly == null)
				{
					string str3 = name + ".exe";
					foreach (string str4 in this.m_lstPaths)
					{
						string text2 = str4 + "\\" + str3;
						if (File.Exists(text2))
						{
							assembly = Assembly.ReflectionOnlyLoadFrom(text2);
							break;
						}
					}
				}
			}
			if (assembly == null)
			{
				throw new FileNotFoundException(Resource.FormatString("Err_RefAsmNotInAsmPath", name));
			}
			if (RegCode.s_Options.m_bVerboseMode)
			{
				Output.WriteInfo(Resource.FormatString("Msg_RefAsmResolvedToAsm", name, assembly.FullName, assembly.CodeBase));
			}
			return assembly;
		}

		// Token: 0x04000070 RID: 112
		private string[] m_lstPaths;
	}
}
