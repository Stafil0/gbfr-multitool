using System.Runtime.InteropServices;

namespace RelinkMulti.GemMixing;

[StructLayout(LayoutKind.Explicit)]
public struct UnorderedMap
{
    [FieldOffset(0x00)]
    public nint Head;

    [FieldOffset(0x08)]
    public uint Count;
}

public static class MapInterop
{
    [StructLayout(LayoutKind.Explicit)]
    private unsafe struct Node32
    {
        [FieldOffset(0)]
        public Node32* Next;

        [FieldOffset(0x10)]
        public uint Key;

        [FieldOffset(0x18)]
        public IntPtr Val;
    }

    [StructLayout(LayoutKind.Explicit)]
    private unsafe struct Node64
    {
        [FieldOffset(0)]
        public Node64* Next;

        [FieldOffset(0x10)]
        public ulong Key;

        [FieldOffset(0x18)]
        public IntPtr Val;
    }

    public static unsafe Dictionary<uint, IntPtr> CreateDictionaryUInt32(in UnorderedMap unorderedMap)
    {
        var nodePtr = (Node32*)unorderedMap.Head;

        Dictionary<uint, IntPtr> dict = [];
        var count = 0;
        while (count < unorderedMap.Count)
        {
            nodePtr = nodePtr->Next;
            dict[nodePtr->Key] = nodePtr->Val;
            count++;
        }

        return dict;
    }

    public static unsafe Dictionary<ulong, IntPtr> CreateDictionaryUInt64(in UnorderedMap unorderedMap)
    {
        var nodePtr = (Node64*)unorderedMap.Head;

        Dictionary<ulong, IntPtr> dict = [];
        var count = 0;
        while (count < unorderedMap.Count)
        {
            nodePtr = nodePtr->Next;
            dict[nodePtr->Key] = nodePtr->Val;
            count++;
        }

        return dict;
    }
}
