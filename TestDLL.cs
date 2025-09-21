using System;
using System.Runtime.InteropServices;

class TestDLL
{
    [DllImport("test.dll", CallingConvention = CallingConvention.Cdecl)]
    static extern IntPtr Encrypt(string input, int lengthOfInputString, out int errorCode, int nAlgorithmVersionToUse);

    public static string Encrypt(string input, int version = 5)
    {
        int errorCode = 0;
        var result = Marshal.PtrToStringAnsi(Encrypt(input, input.Length, out errorCode, version));
        if (errorCode != 0)
        {
            throw new InvalidOperationException($"Error code {errorCode} when encrypting");
        }
        return result;
    }

    static void Main()
    {
        try
        {
            string encrypted = Encrypt("test1234", 5);
            Console.WriteLine($"DLL Encrypted: {encrypted}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}