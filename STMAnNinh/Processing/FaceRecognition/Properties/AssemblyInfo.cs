using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
#if NET10_0_OR_GREATER
using System.Runtime.Versioning;
[assembly: SupportedOSPlatform("windows")]
#endif

// General Information about an assembly is controlled through the following 
// set of attributes. Change these attribute values to modify the information
// associated with an assembly.
//[assembly: AssemblyTitle("FaceRecognition_T17")]
#if EDITION_PLATE
[assembly: AssemblyTitle("CMS-AIS - Nhận diện biển số")]
#elif EDITION_FIRESMOKE
[assembly: AssemblyTitle("CMS-AIS - Nhận dạng khói, cháy")]
#else
[assembly: AssemblyTitle("CMS-AIS - Xử lý")]
#endif
[assembly: AssemblyDescription("Silver Sea Software")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyCompany("Silver Sea Software")]
[assembly: AssemblyProduct("CMS-AIS")]
[assembly: AssemblyCopyright("Copyright © Silver Sea Software 2010 - 2026")]
[assembly: AssemblyTrademark("")]
[assembly: AssemblyCulture("")]

// Setting ComVisible to false makes the types in this assembly not visible 
// to COM components.  If you need to access a type in this assembly from 
// COM, set the ComVisible attribute to true on that type.
[assembly: ComVisible(false)]

// The following GUID is for the ID of the typelib if this project is exposed to COM
[assembly: Guid("3ca69e5e-e9e1-466e-b35d-e152c5ecbfc9")]

// Version information for an assembly consists of the following four values:
//
//      Major Version
//      Minor Version 
//      Build Number
//      Revision
//
[assembly: AssemblyVersion("12.5")]
[assembly: AssemblyFileVersion("12.5")]
