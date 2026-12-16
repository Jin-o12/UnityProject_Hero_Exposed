using System;
using System.IO;
using UnityEngine;

#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;
#endif

public static class GeminiApiKeyStore
{
    public static bool IsSupported =>
        Application.platform == RuntimePlatform.WindowsEditor ||
        Application.platform == RuntimePlatform.WindowsPlayer;

    private static string KeyPath => Path.Combine(Application.persistentDataPath, "gemini-api-key.dat");

    // true + null은 저장된 키가 없는 상태입니다.
    public static bool TryRead(out string apiKey)
    {
        apiKey = null;
#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
        if (!IsSupported)
            return true;

        try
        {
            byte[] plaintext = Transform(File.ReadAllBytes(KeyPath), protect: false);
            try
            {
                apiKey = Encoding.UTF8.GetString(plaintext);
                return !string.IsNullOrWhiteSpace(apiKey);
            }
            finally
            {
                Array.Clear(plaintext, 0, plaintext.Length);
            }
        }
        catch (FileNotFoundException)
        {
            return true;
        }
        catch (DirectoryNotFoundException)
        {
            return true;
        }
        catch (Exception error) when (IsStorageError(error))
        {
            return false;
        }
#else
        return true;
#endif
    }

    public static bool TrySave(string apiKey)
    {
#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
        if (!IsSupported || string.IsNullOrWhiteSpace(apiKey))
            return false;

        string path = KeyPath;
        string temporaryPath = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        byte[] plaintext = Encoding.UTF8.GetBytes(apiKey);
        try
        {
            byte[] encrypted = Transform(plaintext, protect: true);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllBytes(temporaryPath, encrypted);

            if (File.Exists(path))
                File.Replace(temporaryPath, path, null);
            else
                File.Move(temporaryPath, path);

            return true;
        }
        catch (Exception error) when (IsStorageError(error))
        {
            TryDelete(temporaryPath);
            return false;
        }
        finally
        {
            Array.Clear(plaintext, 0, plaintext.Length);
        }
#else
        return false;
#endif
    }

    public static bool TryRemove()
    {
#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
        return IsSupported && TryDelete(KeyPath);
#else
        return false;
#endif
    }

#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
    private const uint UiForbidden = 0x1;

    [StructLayout(LayoutKind.Sequential)]
    private struct DataBlob
    {
        public int Length;
        public IntPtr Data;
    }

    [DllImport("Crypt32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool CryptProtectData(ref DataBlob input, IntPtr description, IntPtr entropy,
        IntPtr reserved, IntPtr prompt, uint flags, out DataBlob output);

    [DllImport("Crypt32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool CryptUnprotectData(ref DataBlob input, IntPtr description, IntPtr entropy,
        IntPtr reserved, IntPtr prompt, uint flags, out DataBlob output);

    [DllImport("Kernel32.dll")]
    private static extern IntPtr LocalFree(IntPtr memory);

    private static byte[] Transform(byte[] data, bool protect)
    {
        GCHandle pinned = GCHandle.Alloc(data, GCHandleType.Pinned);
        var input = new DataBlob { Length = data.Length, Data = pinned.AddrOfPinnedObject() };
        DataBlob output = default;
        try
        {
            bool succeeded = protect
                ? CryptProtectData(ref input, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, UiForbidden, out output)
                : CryptUnprotectData(ref input, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, UiForbidden, out output);
            if (!succeeded)
                throw new Win32Exception(Marshal.GetLastWin32Error());

            var result = new byte[output.Length];
            Marshal.Copy(output.Data, result, 0, result.Length);
            return result;
        }
        finally
        {
            if (output.Data != IntPtr.Zero)
            {
                if (!protect)
                {
                    for (int i = 0; i < output.Length; i++)
                        Marshal.WriteByte(output.Data, i, 0);
                }

                LocalFree(output.Data);
            }

            pinned.Free();
        }
    }

    private static bool TryDelete(string path)
    {
        try
        {
            File.Delete(path);
            return true;
        }
        catch (DirectoryNotFoundException)
        {
            return true;
        }
        catch (Exception error) when (IsStorageError(error))
        {
            return false;
        }
    }

    private static bool IsStorageError(Exception error)
    {
        return error is IOException || error is UnauthorizedAccessException || error is Win32Exception;
    }
#endif
}
