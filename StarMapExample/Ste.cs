using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace StarMapExample
{
    public unsafe static class Ste
    {
        private const string _enterPoint = "libStarMap";

        static Ste()
        {
            NativeLibrary.SetDllImportResolver(typeof(Ste).Assembly, ImportResolver);
        }

        private static IntPtr ImportResolver(string libraryName, Assembly assembly, DllImportSearchPath? searchPath)
        {
            if (libraryName == _enterPoint)
            {
                string actualLibName = GetCurrentPlatformLibName();
                return NativeLibrary.Load(actualLibName, assembly, searchPath);
            }
            return IntPtr.Zero;
        }

        private static string GetCurrentPlatformLibName()
        {
            if (OperatingSystem.IsWindows())
                return _enterPoint + ".dll";
            else if (OperatingSystem.IsAndroid())
                return _enterPoint + ".so";  // Android 使用 .so
            else if (OperatingSystem.IsIOS())
                return _enterPoint + ".dylib"; // iOS 使用 .dylib
            else if (OperatingSystem.IsMacOS())
                return _enterPoint + ".dylib"; // macOS 使用 .dylib
            else if (OperatingSystem.IsLinux())
                return _enterPoint + ".so";   // Linux 使用 .so
            else if (OperatingSystem.IsBrowser())
            {
                // Browser/WASM 平台可能需要特殊处理
                return _enterPoint + ".wasm";
            }
            else
            {
                // 默认回退，或抛出异常
                throw new PlatformNotSupportedException($"Unsupported platform: {Environment.OSVersion.Platform}");
            }
        }

        [DllImport(_enterPoint, EntryPoint = "ste_initScene", CallingConvention = CallingConvention.Cdecl)]
        internal static extern int ste_initScene(int win_width, int win_height, byte* url, double dpi);

        [DllImport(_enterPoint, EntryPoint = "ste_render", CallingConvention = CallingConvention.Cdecl)]
        internal static extern int ste_render(int win_width, int win_height, double dpi);

        [DllImport(_enterPoint, EntryPoint = "ste_onMouse", CallingConvention = CallingConvention.Cdecl)]
        internal static extern int ste_onMouse(int id, int state, double x, double y, int buttons);

        [DllImport(_enterPoint, EntryPoint = "ste_onZoom", CallingConvention = CallingConvention.Cdecl)]
        internal static extern int ste_onZoom(double k, double x, double y);

        [DllImport(_enterPoint, EntryPoint = "ste_setMoudulePropertyDouble", CallingConvention = CallingConvention.Cdecl)]
        public static extern int SetMoudulePropertyDouble(string type, [MarshalAs(UnmanagedType.LPUTF8Str)] string pro_name, double value);

        [DllImport(_enterPoint, EntryPoint = "ste_setMoudulePropertyInt", CallingConvention = CallingConvention.Cdecl)]
        public static extern int SetMoudulePropertyInt(string type, [MarshalAs(UnmanagedType.LPUTF8Str)] string pro_name, int value);

        [DllImport(_enterPoint, EntryPoint = "ste_setMoudulePropertyBool", CallingConvention = CallingConvention.Cdecl)]
        public static extern int SetMoudulePropertyBool(string type, [MarshalAs(UnmanagedType.LPUTF8Str)] string pro_name, bool value);

        [DllImport(_enterPoint, EntryPoint = "ste_setMoudulePropertyString", CallingConvention = CallingConvention.Cdecl)]
        public static extern int SetMoudulePropertyString(string type, [MarshalAs(UnmanagedType.LPUTF8Str)] string pro_name, string value);

        [DllImport(_enterPoint, EntryPoint = "ste_setMoudulePropertyPtr", CallingConvention = CallingConvention.Cdecl)]
        public static extern int SetMoudulePropertyPtr(string type, [MarshalAs(UnmanagedType.LPUTF8Str)] string pro_name, IntPtr value);

        [DllImport(_enterPoint, EntryPoint = "ste_setMoudulePropertyVec2", CallingConvention = CallingConvention.Cdecl)]
        public static extern int SetMoudulePropertyVec2(string type, [MarshalAs(UnmanagedType.LPUTF8Str)] string pro_name, double* value);

        [DllImport(_enterPoint, EntryPoint = "ste_setMoudulePropertyVec3", CallingConvention = CallingConvention.Cdecl)]
        public static extern int SetMoudulePropertyVec3(string type, [MarshalAs(UnmanagedType.LPUTF8Str)] string pro_name, double* value);

        [DllImport(_enterPoint, EntryPoint = "ste_setMoudulePropertyVec4", CallingConvention = CallingConvention.Cdecl)]
        public static extern int SetMoudulePropertyVec4(string type, [MarshalAs(UnmanagedType.LPUTF8Str)] string pro_name, double* value);

        public static int InitScene(int win_width, int win_height, string url, double dpi)
        {
            byte[] urlBytes = System.Text.Encoding.UTF8.GetBytes(url);
            fixed (byte* pUrl = urlBytes)
            {
                return ste_initScene(win_width, win_height, pUrl, dpi);
            }
        }

        public static int Render(int win_width, int win_height, double dpi)
        {
            return ste_render(win_width, win_height, dpi);
        }

        public static int OnMouse(int id, int state, double x, double y, int buttons)
        {
            return ste_onMouse(id, state, x, y, buttons);
        }

        public static int OnZoom(double k, double x, double y)
        {
            return ste_onZoom(k, x, y);
        }

    }
}
