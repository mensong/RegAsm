using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;

namespace Microsoft.Tools.RegAsm
{
	// Token: 0x0200000B RID: 11
	[ComVisible(false)]
	internal static class RegCode
	{
		// Token: 0x0600001C RID: 28 RVA: 0x00002EBC File Offset: 0x000010BC
		internal static int Run(RegAsmOptions options)
		{
			RegCode.s_Options = options;
			Output.SetSilent(options.m_bSilentMode);
			int result = 0;
			try
			{
				bool flag = RegCode.s_Options.m_strRegFileName != null;
				if (flag)
				{
					RegCode.s_Resolver = new AssemblyResolver(RegCode.s_Options.m_strAsmPath);
				}
				Assembly assembly = null;
				try
				{
					if (flag)
					{
						assembly = Assembly.ReflectionOnlyLoadFrom(RegCode.s_Options.m_strAssemblyName);
					}
					else
					{
						assembly = Assembly.UnsafeLoadFrom(RegCode.s_Options.m_strAssemblyName);
					}
				}
				catch (BadImageFormatException innerException)
				{
					throw new ApplicationException(Resource.FormatString("Err_InvalidAssembly", RegCode.s_Options.m_strAssemblyName), innerException);
				}
				catch (FileNotFoundException innerException2)
				{
					throw new ApplicationException(Resource.FormatString("Err_InputFileNotFound", RegCode.s_Options.m_strAssemblyName), innerException2);
				}
				if (RegCode.s_Options.m_strRegFileName != null)
				{
					if (string.Compare(RegCode.s_Options.m_strAssemblyName, RegCode.s_Options.m_strRegFileName, StringComparison.OrdinalIgnoreCase) == 0)
					{
						throw new ApplicationException(Resource.FormatString("Err_RegFileWouldOverwriteInput"));
					}
					if (RegCode.s_Options.m_bSetCodeBase && assembly.GetName().GetPublicKey().Length == 0)
					{
						Output.WriteWarning(Resource.FormatString("Wrn_CodeBaseWithNoStrongName"));
					}
					bool flag2 = RegCode.GenerateRegFile(RegCode.s_Options.m_strRegFileName, assembly);
					if (flag2)
					{
						Output.WriteInfo(Resource.FormatString("Msg_RegScriptGenerated", RegCode.s_Options.m_strRegFileName));
					}
					else
					{
						Output.WriteWarning(Resource.FormatString("Wrn_NoRegScriptGenerated"));
					}
				}
				else if (RegCode.s_Options.m_bRegister)
				{
					if (RegCode.s_Options.m_bSetCodeBase && assembly.GetName().GetPublicKey().Length == 0)
					{
						Output.WriteWarning(Resource.FormatString("Wrn_CodeBaseWithNoStrongName"));
					}
					try
					{
						AssemblyRegistrationFlags flags = RegCode.s_Options.m_bSetCodeBase ? AssemblyRegistrationFlags.SetCodeBase : AssemblyRegistrationFlags.None;
						bool flag3 = RegCode.s_RegistrationServices.RegisterAssembly(assembly, flags);
						if (flag3)
						{
							Output.WriteInfo(Resource.FormatString("Msg_TypesRegistered"));
						}
						else if (!RegCode.s_Options.m_bTypeLibSpecified)
						{
							Output.WriteWarning(Resource.FormatString("Wrn_NoTypesRegistered"));
						}
					}
					catch (UnauthorizedAccessException innerException3)
					{
						throw new ApplicationException(Resource.FormatString("Err_CannotWriteToRegistry"), innerException3);
					}
					if (RegCode.s_Options.m_strTypeLibName != null)
					{
						RegCode.RegisterMainTypeLib(assembly);
					}
				}
				else
				{
					bool flag4 = RegCode.s_RegistrationServices.UnregisterAssembly(assembly);
					if (flag4)
					{
						Output.WriteInfo(Resource.FormatString("Msg_TypesUnRegistered"));
					}
					else
					{
						Output.WriteWarning(Resource.FormatString("Wrn_NoTypesUnRegistered"));
					}
					if (RegCode.s_Options.m_strTypeLibName != null)
					{
						if (RegCode.IsAssemblyImportedFromCom(assembly))
						{
							Output.WriteWarning(Resource.FormatString("Wrn_ComTypelibNotUnregistered"));
						}
						else
						{
							RegCode.UnRegisterMainTypeLib();
						}
					}
				}
			}
			catch (TargetInvocationException ex)
			{
				string str = Resource.FormatString("Err_ErrorInUserDefFunc");
				Exception innerException4 = ex.InnerException;
				Output.WriteError(str + ((innerException4 != null) ? innerException4.ToString() : null));
				result = 100;
			}
			catch (ReflectionTypeLoadException ex2)
			{
				Output.WriteError(Resource.FormatString("Err_TypeLoadExceptions"));
				Exception[] loaderExceptions = ex2.LoaderExceptions;
				for (int i = 0; i < loaderExceptions.Length; i++)
				{
					try
					{
						Output.WriteError(Resource.FormatString("Msg_DisplayException", i, loaderExceptions[i]));
					}
					catch (Exception a)
					{
						Output.WriteError(Resource.FormatString("Msg_DisplayNestedException", i, a));
					}
				}
				result = 100;
			}
			catch (Exception e)
			{
				Output.WriteError(e);
				result = 100;
			}
			return result;
		}

		// Token: 0x0600001D RID: 29 RVA: 0x0000327C File Offset: 0x0000147C
		internal static ITypeLib DoExportAndRegister(Assembly asm, string strTypeLibName)
		{
			ITypeLibConverter typeLibConverter = new TypeLibConverter();
			ExporterCallback notifySink = new ExporterCallback();
			ITypeLib typeLib = (ITypeLib)typeLibConverter.ConvertAssemblyToTypeLib(asm, strTypeLibName, RegCode.s_Options.m_Flags, notifySink);
			try
			{
				ICreateITypeLib createITypeLib = (ICreateITypeLib)typeLib;
				createITypeLib.SaveAllChanges();
			}
			catch (Exception e)
			{
				RegCode.ThrowAppException(Resource.FormatString("Err_TypelibSaveFailed"), e);
			}
			try
			{
				RegCode.RegisterTypeLib(typeLib, strTypeLibName, Path.GetDirectoryName(strTypeLibName));
			}
			catch (Exception e2)
			{
				RegCode.ThrowAppException(Resource.FormatString("Err_TypelibRegisterFailed"), e2);
			}
			return typeLib;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00003314 File Offset: 0x00001514
		private static bool GenerateRegFile(string strRegFileName, Assembly asm)
		{
			Type[] registrableTypesInAssembly = RegCode.s_RegistrationServices.GetRegistrableTypesInAssembly(asm);
			int num = registrableTypesInAssembly.Length;
			IList<CustomAttributeData> customAttributes = CustomAttributeData.GetCustomAttributes(asm);
			int count = customAttributes.Count;
			bool flag = false;
			for (int i = 0; i < count; i++)
			{
				if (!(customAttributes[i].Constructor.DeclaringType != typeof(PrimaryInteropAssemblyAttribute)))
				{
					flag = true;
					break;
				}
			}
			if (num == 0 && !flag)
			{
				return false;
			}
			Stream stream = File.Create(strRegFileName);
			RegCode.WriteUTFChars(stream, "REGEDIT4" + Environment.NewLine);
			string fullName = asm.FullName;
			string strAsmVersion = asm.GetName().Version.ToString();
			string imageRuntimeVersion = asm.ImageRuntimeVersion;
			string text = null;
			if (RegCode.s_Options.m_bSetCodeBase)
			{
				text = asm.CodeBase;
				if (text == null)
				{
					throw new ApplicationException(Resource.FormatString("Err_NoAsmCodeBase", RegCode.s_Options.m_strAssemblyName));
				}
			}
			for (int j = 0; j < num; j++)
			{
				if (RegCode.IsRegisteredAsValueType(registrableTypesInAssembly[j]))
				{
					RegCode.AddValueTypeToRegFile(registrableTypesInAssembly[j], fullName, strAsmVersion, text, imageRuntimeVersion, stream);
				}
				else if (RegCode.s_RegistrationServices.TypeRepresentsComType(registrableTypesInAssembly[j]))
				{
					RegCode.AddComImportedTypeToRegFile(registrableTypesInAssembly[j], fullName, strAsmVersion, text, imageRuntimeVersion, stream);
				}
				else
				{
					RegCode.AddManagedTypeToRegFile(registrableTypesInAssembly[j], fullName, strAsmVersion, text, imageRuntimeVersion, stream);
				}
			}
			for (int k = 0; k < count; k++)
			{
				if (!(customAttributes[k].Constructor.DeclaringType != typeof(PrimaryInteropAssemblyAttribute)))
				{
					RegCode.AddPrimaryInteropAssemblyToRegFile(Marshal.GetTypeLibGuidForAssembly(asm).ToString().ToUpper(CultureInfo.InvariantCulture), fullName, text, customAttributes[k], stream);
				}
			}
			stream.Close();
			return true;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000034D0 File Offset: 0x000016D0
		private static void AddValueTypeToRegFile(Type type, string strAsmName, string strAsmVersion, string strAsmCodeBase, string strRuntimeVersion, Stream regFile)
		{
			string text = "{" + Marshal.GenerateGuidForType(type).ToString().ToUpper(CultureInfo.InvariantCulture) + "}";
			RegCode.WriteUTFChars(regFile, Environment.NewLine);
			RegCode.WriteUTFChars(regFile, string.Concat(new string[]
			{
				"[HKEY_CLASSES_ROOT\\Record\\",
				text,
				"\\",
				strAsmVersion,
				"]",
				Environment.NewLine
			}));
			RegCode.WriteUTFChars(regFile, "\"Class\"=\"" + type.FullName + "\"" + Environment.NewLine);
			RegCode.WriteUTFChars(regFile, "\"Assembly\"=\"" + strAsmName + "\"" + Environment.NewLine);
			RegCode.WriteUTFChars(regFile, "\"RuntimeVersion\"=\"" + strRuntimeVersion + "\"" + Environment.NewLine);
			if (strAsmCodeBase != null)
			{
				RegCode.WriteUTFChars(regFile, "\"CodeBase\"=\"" + strAsmCodeBase + "\"" + Environment.NewLine);
			}
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000035CC File Offset: 0x000017CC
		private static void AddManagedTypeToRegFile(Type type, string strAsmName, string strAsmVersion, string strAsmCodeBase, string strRuntimeVersion, Stream regFile)
		{
			string str = type.FullName ?? "";
			string text = "{" + Marshal.GenerateGuidForType(type).ToString().ToUpper(CultureInfo.InvariantCulture) + "}";
			string progIdForType = RegCode.s_RegistrationServices.GetProgIdForType(type);
			if (progIdForType != string.Empty)
			{
				RegCode.WriteUTFChars(regFile, Environment.NewLine);
				RegCode.WriteUTFChars(regFile, "[HKEY_CLASSES_ROOT\\" + progIdForType + "]" + Environment.NewLine);
				RegCode.WriteUTFChars(regFile, "@=\"" + str + "\"" + Environment.NewLine);
				RegCode.WriteUTFChars(regFile, Environment.NewLine);
				RegCode.WriteUTFChars(regFile, "[HKEY_CLASSES_ROOT\\" + progIdForType + "\\CLSID]" + Environment.NewLine);
				RegCode.WriteUTFChars(regFile, "@=\"" + text + "\"" + Environment.NewLine);
			}
			RegCode.WriteUTFChars(regFile, Environment.NewLine);
			RegCode.WriteUTFChars(regFile, "[HKEY_CLASSES_ROOT\\CLSID\\" + text + "]" + Environment.NewLine);
			RegCode.WriteUTFChars(regFile, "@=\"" + str + "\"" + Environment.NewLine);
			RegCode.WriteUTFChars(regFile, Environment.NewLine);
			RegCode.WriteUTFChars(regFile, "[HKEY_CLASSES_ROOT\\CLSID\\" + text + "\\InprocServer32]" + Environment.NewLine);
			RegCode.WriteUTFChars(regFile, "@=\"mscoree.dll\"" + Environment.NewLine);
			RegCode.WriteUTFChars(regFile, "\"ThreadingModel\"=\"Both\"" + Environment.NewLine);
			RegCode.WriteUTFChars(regFile, "\"Class\"=\"" + type.FullName + "\"" + Environment.NewLine);
			RegCode.WriteUTFChars(regFile, "\"Assembly\"=\"" + strAsmName + "\"" + Environment.NewLine);
			RegCode.WriteUTFChars(regFile, "\"RuntimeVersion\"=\"" + strRuntimeVersion + "\"" + Environment.NewLine);
			if (strAsmCodeBase != null)
			{
				RegCode.WriteUTFChars(regFile, "\"CodeBase\"=\"" + strAsmCodeBase + "\"" + Environment.NewLine);
			}
			RegCode.WriteUTFChars(regFile, Environment.NewLine);
			RegCode.WriteUTFChars(regFile, string.Concat(new string[]
			{
				"[HKEY_CLASSES_ROOT\\CLSID\\",
				text,
				"\\InprocServer32\\",
				strAsmVersion,
				"]",
				Environment.NewLine
			}));
			RegCode.WriteUTFChars(regFile, "\"Class\"=\"" + type.FullName + "\"" + Environment.NewLine);
			RegCode.WriteUTFChars(regFile, "\"Assembly\"=\"" + strAsmName + "\"" + Environment.NewLine);
			RegCode.WriteUTFChars(regFile, "\"RuntimeVersion\"=\"" + strRuntimeVersion + "\"" + Environment.NewLine);
			if (strAsmCodeBase != null)
			{
				RegCode.WriteUTFChars(regFile, "\"CodeBase\"=\"" + strAsmCodeBase + "\"" + Environment.NewLine);
			}
			if (progIdForType != string.Empty)
			{
				RegCode.WriteUTFChars(regFile, Environment.NewLine);
				RegCode.WriteUTFChars(regFile, "[HKEY_CLASSES_ROOT\\CLSID\\" + text + "\\ProgId]" + Environment.NewLine);
				RegCode.WriteUTFChars(regFile, "@=\"" + progIdForType + "\"" + Environment.NewLine);
			}
			RegCode.WriteUTFChars(regFile, Environment.NewLine);
			RegCode.WriteUTFChars(regFile, string.Concat(new string[]
			{
				"[HKEY_CLASSES_ROOT\\CLSID\\",
				text,
				"\\Implemented Categories\\{",
				RegCode.s_RegistrationServices.GetManagedCategoryGuid().ToString().ToUpper(CultureInfo.InvariantCulture),
				"}]",
				Environment.NewLine
			}));
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00003944 File Offset: 0x00001B44
		private static void AddComImportedTypeToRegFile(Type type, string strAsmName, string strAsmVersion, string strAsmCodeBase, string strRuntimeVersion, Stream regFile)
		{
			string text = "{" + Marshal.GenerateGuidForType(type).ToString().ToUpper(CultureInfo.InvariantCulture) + "}";
			RegCode.WriteUTFChars(regFile, Environment.NewLine);
			RegCode.WriteUTFChars(regFile, "[HKEY_CLASSES_ROOT\\CLSID\\" + text + "\\InprocServer32]" + Environment.NewLine);
			RegCode.WriteUTFChars(regFile, "\"Class\"=\"" + type.FullName + "\"" + Environment.NewLine);
			RegCode.WriteUTFChars(regFile, "\"Assembly\"=\"" + strAsmName + "\"" + Environment.NewLine);
			RegCode.WriteUTFChars(regFile, "\"RuntimeVersion\"=\"" + strRuntimeVersion + "\"" + Environment.NewLine);
			if (strAsmCodeBase != null)
			{
				RegCode.WriteUTFChars(regFile, "\"CodeBase\"=\"" + strAsmCodeBase + "\"" + Environment.NewLine);
			}
			RegCode.WriteUTFChars(regFile, Environment.NewLine);
			RegCode.WriteUTFChars(regFile, string.Concat(new string[]
			{
				"[HKEY_CLASSES_ROOT\\CLSID\\",
				text,
				"\\InprocServer32\\",
				strAsmVersion,
				"]",
				Environment.NewLine
			}));
			RegCode.WriteUTFChars(regFile, "\"Class\"=\"" + type.FullName + "\"" + Environment.NewLine);
			RegCode.WriteUTFChars(regFile, "\"Assembly\"=\"" + strAsmName + "\"" + Environment.NewLine);
			RegCode.WriteUTFChars(regFile, "\"RuntimeVersion\"=\"" + strRuntimeVersion + "\"" + Environment.NewLine);
			if (strAsmCodeBase != null)
			{
				RegCode.WriteUTFChars(regFile, "\"CodeBase\"=\"" + strAsmCodeBase + "\"" + Environment.NewLine);
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00003AE0 File Offset: 0x00001CE0
		private static void AddPrimaryInteropAssemblyToRegFile(string strAsmGuid, string strAsmName, string strAsmCodeBase, CustomAttributeData attr, Stream regFile)
		{
			string text = "{" + strAsmGuid + "}";
			int num = (int)attr.ConstructorArguments[0].Value;
			int num2 = (int)attr.ConstructorArguments[1].Value;
			string text2 = num.ToString("x", CultureInfo.InvariantCulture) + "." + num2.ToString("x", CultureInfo.InvariantCulture);
			RegCode.WriteUTFChars(regFile, Environment.NewLine);
			RegCode.WriteUTFChars(regFile, string.Concat(new string[]
			{
				"[HKEY_CLASSES_ROOT\\TypeLib\\",
				text,
				"\\",
				text2,
				"]",
				Environment.NewLine
			}));
			RegCode.WriteUTFChars(regFile, "\"PrimaryInteropAssemblyName\"=\"" + strAsmName + "\"" + Environment.NewLine);
			if (strAsmCodeBase != null)
			{
				RegCode.WriteUTFChars(regFile, "\"PrimaryInteropAssemblyCodeBase\"=\"" + strAsmCodeBase + "\"" + Environment.NewLine);
			}
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00003BE4 File Offset: 0x00001DE4
		private static void WriteUTFChars(Stream s, string value)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(value);
			s.Write(bytes, 0, bytes.Length);
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00003C08 File Offset: 0x00001E08
		private static void RegisterMainTypeLib(Assembly asm)
		{
			ITypeLib typeLib = null;
			if (RegCode.s_Options.m_strAssemblyName == RegCode.s_Options.m_strTypeLibName)
			{
				try
				{
					RegCode.LoadTypeLibEx(RegCode.s_Options.m_strTypeLibName, REGKIND.REGKIND_NONE, out typeLib);
					if (typeLib != null)
					{
						RegCode.RegisterTypeLib(typeLib, RegCode.s_Options.m_strTypeLibName, Path.GetDirectoryName(RegCode.s_Options.m_strTypeLibName));
						Output.WriteInfo(Resource.FormatString("Msg_EmbeddedTypelibReg", RegCode.s_Options.m_strTypeLibName));
					}
				}
				catch (Exception)
				{
				}
			}
			if (typeLib == null)
			{
				typeLib = RegCode.DoExportAndRegister(asm, RegCode.s_Options.m_strTypeLibName);
				Output.WriteInfo(Resource.FormatString("Msg_AssemblyExportedAndReg", RegCode.s_Options.m_strTypeLibName));
			}
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00003CC4 File Offset: 0x00001EC4
		private static void UnRegisterMainTypeLib()
		{
			ITypeLib typeLib = null;
			IntPtr intPtr = (IntPtr)0;
			try
			{
				RegCode.LoadTypeLibEx(RegCode.s_Options.m_strTypeLibName, REGKIND.REGKIND_NONE, out typeLib);
				typeLib.GetLibAttr(out intPtr);
				System.Runtime.InteropServices.ComTypes.TYPELIBATTR typelibattr = (System.Runtime.InteropServices.ComTypes.TYPELIBATTR)Marshal.PtrToStructure(intPtr, typeof(System.Runtime.InteropServices.ComTypes.TYPELIBATTR));
				RegCode.UnRegisterTypeLib(ref typelibattr.guid, typelibattr.wMajorVerNum, typelibattr.wMinorVerNum, typelibattr.lcid, typelibattr.syskind);
			}
			catch (COMException ex)
			{
				if (ex.ErrorCode != -2147319780)
				{
					RegCode.ThrowAppException(Resource.FormatString("Err_UnregistrationFailed"), ex);
				}
			}
			catch (Exception e)
			{
				RegCode.ThrowAppException(Resource.FormatString("Err_UnregistrationFailed"), e);
			}
			finally
			{
				if (intPtr != (IntPtr)0)
				{
					typeLib.ReleaseTLibAttr(intPtr);
				}
			}
			Output.WriteInfo(Resource.FormatString("Msg_TypelibUnregistered", RegCode.s_Options.m_strTypeLibName));
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00003DBC File Offset: 0x00001FBC
		private static bool IsAssemblyImportedFromCom(Assembly asm)
		{
			IList<CustomAttributeData> customAttributes = CustomAttributeData.GetCustomAttributes(asm);
			for (int i = 0; i < customAttributes.Count; i++)
			{
				if (customAttributes[i].Constructor.DeclaringType == typeof(ImportedFromTypeLibAttribute))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00003E06 File Offset: 0x00002006
		private static bool IsRegisteredAsValueType(Type type)
		{
			return type.IsValueType;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00003E13 File Offset: 0x00002013
		private static void ThrowAppException(string strPrefix, Exception e)
		{
			if (strPrefix == null)
			{
				strPrefix = "";
			}
			if (e.Message != null)
			{
				throw new ApplicationException(strPrefix + e.Message);
			}
			throw new ApplicationException(strPrefix + e.GetType().ToString());
		}

		// Token: 0x06000029 RID: 41
		[DllImport("oleaut32.dll", CharSet = CharSet.Unicode, PreserveSig = false)]
		private static extern void LoadTypeLibEx(string strTypeLibName, REGKIND regKind, out ITypeLib TypeLib);

		// Token: 0x0600002A RID: 42
		[DllImport("oleaut32.dll", CharSet = CharSet.Unicode, PreserveSig = false)]
		private static extern void RegisterTypeLib(ITypeLib TypeLib, string szFullPath, string szHelpDirs);

		// Token: 0x0600002B RID: 43
		[DllImport("oleaut32.dll", CharSet = CharSet.Unicode, PreserveSig = false)]
		private static extern void UnRegisterTypeLib(ref Guid libID, short wVerMajor, short wVerMinor, int lcid, System.Runtime.InteropServices.ComTypes.SYSKIND syskind);

		// Token: 0x04000066 RID: 102
		private const string strDocStringPrefix = "";

		// Token: 0x04000067 RID: 103
		private const string strManagedTypeThreadingModel = "Both";

		// Token: 0x04000068 RID: 104
		private const string strClassesRootRegKey = "HKEY_CLASSES_ROOT";

		// Token: 0x04000069 RID: 105
		private const string strMsCorEEFileName = "mscoree.dll";

		// Token: 0x0400006A RID: 106
		private const int SuccessReturnCode = 0;

		// Token: 0x0400006B RID: 107
		private const int ErrorReturnCode = 100;

		// Token: 0x0400006C RID: 108
		private const int MAX_PATH = 260;

		// Token: 0x0400006D RID: 109
		internal static RegAsmOptions s_Options = null;

		// Token: 0x0400006E RID: 110
		internal static RegistrationServices s_RegistrationServices = new RegistrationServices();

		// Token: 0x0400006F RID: 111
		private static AssemblyResolver s_Resolver;
	}
}
