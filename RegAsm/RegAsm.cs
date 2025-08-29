using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Runtime.Remoting;
using System.Text;
using System.Threading;

namespace Microsoft.Tools.RegAsm
{
	// Token: 0x0200000A RID: 10
	internal class RegAsm
	{
		// Token: 0x06000012 RID: 18 RVA: 0x00002508 File Offset: 0x00000708
		internal static int Main(string[] aArgs)
		{
			RegAsm.SetConsoleUI();

            int result = 0;
            RegAsmOptions regAsmOptions = new RegAsmOptions();

            if (!RegAsm.ParseArguments(aArgs, ref regAsmOptions, ref result))
			{
				return result;
			}
			RegAsm.PrintLogo(regAsmOptions);
			return RegAsm.Run(regAsmOptions);
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002538 File Offset: 0x00000738
		internal static int Run(RegAsmOptions regAsmOptions)
		{
			int result = 0;
			try
			{
				string fullPath = Path.GetFullPath(regAsmOptions.m_strAssemblyName);
				if (!File.Exists(fullPath))
				{
					StringBuilder stringBuilder = new StringBuilder(261);
					if (RegAsm.SearchPath(null, regAsmOptions.m_strAssemblyName, null, stringBuilder.Capacity + 1, stringBuilder, null) == 0)
					{
						throw new ApplicationException(Resource.FormatString("Err_InputFileNotFound", regAsmOptions.m_strAssemblyName));
					}
					regAsmOptions.m_strAssemblyName = stringBuilder.ToString();
				}
				else
				{
					regAsmOptions.m_strAssemblyName = fullPath;
				}
				regAsmOptions.m_strAssemblyName = new FileInfo(regAsmOptions.m_strAssemblyName).FullName;
				if (regAsmOptions.m_strRegFileName != null)
				{
					regAsmOptions.m_strRegFileName = new FileInfo(regAsmOptions.m_strRegFileName).FullName;
				}
				string directoryName = Path.GetDirectoryName(regAsmOptions.m_strAssemblyName);
				if (regAsmOptions.m_strTypeLibName != null)
				{
					if (Path.GetDirectoryName(regAsmOptions.m_strTypeLibName) == "")
					{
						regAsmOptions.m_strTypeLibName = Path.Combine(directoryName, regAsmOptions.m_strTypeLibName);
					}
					else
					{
						regAsmOptions.m_strTypeLibName = new FileInfo(regAsmOptions.m_strTypeLibName).FullName;
					}
				}
				if (regAsmOptions.m_bTypeLibSpecified)
				{
					if (regAsmOptions.m_strTypeLibName == null)
					{
						if (RegAsm.ContainsEmbeddedTlb(regAsmOptions.m_strAssemblyName))
						{
							regAsmOptions.m_strTypeLibName = regAsmOptions.m_strAssemblyName;
						}
						else if (regAsmOptions.m_strAssemblyName.Length >= 4 && 
							(string.Compare(regAsmOptions.m_strAssemblyName.Substring(regAsmOptions.m_strAssemblyName.Length - 4), ".dll", StringComparison.OrdinalIgnoreCase) == 0 
						     || string.Compare(regAsmOptions.m_strAssemblyName.Substring(regAsmOptions.m_strAssemblyName.Length - 4), ".exe", StringComparison.OrdinalIgnoreCase) == 0))
						{
							regAsmOptions.m_strTypeLibName = regAsmOptions.m_strAssemblyName.Substring(0, regAsmOptions.m_strAssemblyName.Length - 4) + ".tlb";
						}
						else
						{
							regAsmOptions.m_strTypeLibName = regAsmOptions.m_strAssemblyName + ".tlb";
						}
						if (!Directory.Exists(Path.GetDirectoryName(regAsmOptions.m_strTypeLibName)))
						{
							Directory.CreateDirectory(Path.GetDirectoryName(regAsmOptions.m_strTypeLibName));
						}
					}
					else
					{
						if (!Directory.Exists(Path.GetDirectoryName(regAsmOptions.m_strTypeLibName)))
						{
							Directory.CreateDirectory(Path.GetDirectoryName(regAsmOptions.m_strTypeLibName));
						}
						if (RegAsm.ContainsEmbeddedTlb(regAsmOptions.m_strAssemblyName))
						{
							throw new ApplicationException(Resource.FormatString("Err_TlbNameNotAllowedWithEmbedded"));
						}
					}
				}
				if (regAsmOptions.m_bRegFileSpecified && regAsmOptions.m_strRegFileName == null)
				{
					if (regAsmOptions.m_strAssemblyName.Length >= 4 && 
						(string.Compare(regAsmOptions.m_strAssemblyName.Substring(regAsmOptions.m_strAssemblyName.Length - 4), ".dll", StringComparison.OrdinalIgnoreCase) == 0 
						|| string.Compare(regAsmOptions.m_strAssemblyName.Substring(regAsmOptions.m_strAssemblyName.Length - 4), ".exe", StringComparison.OrdinalIgnoreCase) == 0))
					{
						regAsmOptions.m_strRegFileName = regAsmOptions.m_strAssemblyName.Substring(0, regAsmOptions.m_strAssemblyName.Length - 4) + ".reg";
					}
					else
					{
						regAsmOptions.m_strRegFileName = regAsmOptions.m_strAssemblyName + ".reg";
					}
				}
				if (regAsmOptions.m_bRegFileSpecified && !Directory.Exists(Path.GetDirectoryName(regAsmOptions.m_strRegFileName)))
				{
					Directory.CreateDirectory(Path.GetDirectoryName(regAsmOptions.m_strRegFileName));
				}
				string currentDirectory = Environment.CurrentDirectory;
				AppDomain appDomain = AppDomain.CreateDomain("RegAsm", null, new AppDomainSetup
				{
					ApplicationBase = directoryName
				});
				if (appDomain == null)
				{
					throw new ApplicationException(Resource.FormatString("Err_CannotCreateAppDomain"));
				}
				ObjectHandle objectHandle = appDomain.CreateInstanceFrom(Assembly.GetExecutingAssembly().CodeBase, "Microsoft.Tools.RegAsm.RemoteRegAsm");
				if (objectHandle == null)
				{
					throw new ApplicationException(Resource.FormatString("Err_CannotCreateRemoteRegAsm"));
				}
				RemoteRegAsm remoteRegAsm = (RemoteRegAsm)objectHandle.Unwrap();
				if (remoteRegAsm != null)
				{
					result = remoteRegAsm.Run(regAsmOptions.m_strAssemblyName, regAsmOptions.m_strTypeLibName, 
						regAsmOptions.m_bRegister, regAsmOptions.m_bSetCodeBase, regAsmOptions.m_strRegFileName, 
						regAsmOptions.m_bNoLogo, regAsmOptions.m_bSilentMode, regAsmOptions.m_bVerboseMode, 
						regAsmOptions.m_bTypeLibSpecified, regAsmOptions.m_bRegFileSpecified, regAsmOptions.m_Flags, 
						regAsmOptions.m_strAsmPath);
				}
			}
			catch (Exception e)
			{
				Output.WriteError(e);
				result = 100;
			}
			return result;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002A44 File Offset: 0x00000C44
		private static void SetConsoleUI()
		{
			Thread currentThread = Thread.CurrentThread;
			currentThread.CurrentUICulture = CultureInfo.CurrentUICulture.GetConsoleFallbackUICulture();
			if (Environment.OSVersion.Platform != PlatformID.Win32Windows && Console.OutputEncoding.CodePage != currentThread.CurrentUICulture.TextInfo.OEMCodePage && Console.OutputEncoding.CodePage != currentThread.CurrentUICulture.TextInfo.ANSICodePage)
			{
				currentThread.CurrentUICulture = new CultureInfo("en-US");
			}
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002ABC File Offset: 0x00000CBC
		private static bool ContainsEmbeddedTlb(string strFileName)
		{
			ITypeLib result = null;
			try
			{
				RegAsm.LoadTypeLibEx(strFileName, REGKIND.REGKIND_NONE, out result);
			}
			catch (Exception)
			{
			}
			return result != null;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002AF0 File Offset: 0x00000CF0
		private static bool ParseArguments(string[] aArgs, ref RegAsmOptions Options, ref int ReturnCode)
		{
			Options = new RegAsmOptions();
			CommandLine commandLine;
			try
			{
				commandLine = new CommandLine(aArgs, new string[]
				{
					"+regfile",
					"+tlb",
					"unregister",
					"registered",
					"codebase",
					"nologo",
					"silent",
					"verbose",
					"?",
					"help",
					"*asmpath"
				});
			}
			catch (ApplicationException e)
			{
				RegAsm.PrintLogo(Options);
				Output.WriteError(e);
				ReturnCode = 100;
				return false;
			}
			if (commandLine.NumArgs + commandLine.NumOpts < 1)
			{
				RegAsm.PrintUsage(Options);
				ReturnCode = 0;
				return false;
			}
			Options.m_strAssemblyName = commandLine.GetNextArg();
			Option nextOption;
			while ((nextOption = commandLine.GetNextOption()) != null)
			{
				if (nextOption.Name.Equals("regfile"))
				{
					Options.m_strRegFileName = nextOption.Value;
					Options.m_bRegFileSpecified = true;
				}
				else if (nextOption.Name.Equals("tlb"))
				{
					Options.m_strTypeLibName = nextOption.Value;
					Options.m_bTypeLibSpecified = true;
				}
				else if (nextOption.Name.Equals("codebase"))
				{
					Options.m_bSetCodeBase = true;
				}
				else if (nextOption.Name.Equals("unregister"))
				{
					Options.m_bRegister = false;
				}
				else if (nextOption.Name.Equals("registered"))
				{
					Options.m_Flags |= TypeLibExporterFlags.OnlyReferenceRegistered;
				}
				else if (nextOption.Name.Equals("asmpath"))
				{
					if (Options.m_strAsmPath == null)
					{
						Options.m_strAsmPath = nextOption.Value;
					}
					else
					{
						Options.m_strAsmPath = Options.m_strAsmPath + ";" + nextOption.Value;
					}
				}
				else if (nextOption.Name.Equals("nologo"))
				{
					Options.m_bNoLogo = true;
				}
				else if (nextOption.Name.Equals("silent"))
				{
					Output.SetSilent(true);
					Options.m_bSilentMode = true;
				}
				else if (nextOption.Name.Equals("verbose"))
				{
					Options.m_bVerboseMode = true;
				}
				else
				{
					if (nextOption.Name.Equals("?") || nextOption.Name.Equals("help"))
					{
						RegAsm.PrintUsage(Options);
						ReturnCode = 0;
						return false;
					}
					RegAsm.PrintLogo(Options);
					Output.WriteError(Resource.FormatString("Err_InvalidOption"));
					ReturnCode = 100;
					return false;
				}
			}
			if (!Options.m_bRegister && Options.m_bRegFileSpecified)
			{
				RegAsm.PrintLogo(Options);
				Output.WriteError(Resource.FormatString("Err_CannotGenRegFileForUnregister"));
				ReturnCode = 100;
				return false;
			}
			if (Options.m_bTypeLibSpecified && Options.m_bRegFileSpecified)
			{
				RegAsm.PrintLogo(Options);
				Output.WriteError(Resource.FormatString("Err_CannotGenRegFileAndExpTlb"));
				ReturnCode = 100;
				return false;
			}
			if (Options.m_strAsmPath != null && !Options.m_bRegFileSpecified)
			{
				RegAsm.PrintLogo(Options);
				Output.WriteError(Resource.FormatString("Err_AsmPathCanOnlyBeUsedWithRegFile"));
				ReturnCode = 100;
				return false;
			}
			if (Options.m_strAssemblyName == null)
			{
				RegAsm.PrintLogo(Options);
				Output.WriteError(Resource.FormatString("Err_NoInputFile"));
				ReturnCode = 100;
				return false;
			}
			return true;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002E2C File Offset: 0x0000102C
		private static void PrintLogo(RegAsmOptions regAsmOptions)
		{
			if (!regAsmOptions.m_bNoLogo)
			{
				Output.WriteInfo(Resource.FormatString("Msg_Copyright", "4.8.9037.0"));
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002E50 File Offset: 0x00001050
		private static void PrintUsage(RegAsmOptions regAsmOptions)
		{
			RegAsm.PrintLogo(regAsmOptions);
			string str = "Msg_Usage_";
			string text = "temp";
			int num = 0;
			while (text != null)
			{
				string key;
				if (num < 10)
				{
					key = str + "0" + num.ToString();
				}
				else
				{
					key = str + num.ToString();
				}
				text = Resource.GetStringIfExists(key);
				if (text != null)
				{
					Output.WriteInfo(text);
				}
				num++;
			}
		}

		// Token: 0x06000019 RID: 25
		[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		internal static extern int SearchPath(string path, string fileName, string extension, int numBufferChars, StringBuilder buffer, int[] filePart);

		// Token: 0x0600001A RID: 26
		[DllImport("oleaut32.dll", CharSet = CharSet.Unicode, PreserveSig = false)]
		private static extern void LoadTypeLibEx(string strTypeLibName, REGKIND regKind, out ITypeLib TypeLib);

		// Token: 0x0400005F RID: 95
		private const string strDocStringPrefix = "";

		// Token: 0x04000060 RID: 96
		private const string strManagedTypeThreadingModel = "Both";

		// Token: 0x04000061 RID: 97
		private const string strClassesRootRegKey = "HKEY_CLASSES_ROOT";

		// Token: 0x04000062 RID: 98
		private const int SuccessReturnCode = 0;

		// Token: 0x04000063 RID: 99
		private const int ErrorReturnCode = 100;

		// Token: 0x04000064 RID: 100
		private const int MAX_PATH = 260;

	}
}
