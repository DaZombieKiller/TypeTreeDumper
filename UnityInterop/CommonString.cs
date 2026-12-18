using System;
using System.Runtime.InteropServices;

namespace Unity
{
    public unsafe class CommonString
    {
        public sbyte* BufferBegin { get; }

        public sbyte* BufferEnd { get; }

        public int Length
        {
            get
            {
                if (BufferBegin == null || BufferEnd == null)
                    return 0;

                int length = (int)(BufferEnd - BufferBegin - 1);
                return int.Max(length, 0);
            }
        }

        public bool IsEmpty => Length == 0;

        public CommonString(SymbolResolver resolver)
        {
            if (resolver.TryResolve($"?BufferBegin@CommonString@Unity@@3Q{NameMangling.Ptr64}BD{NameMangling.Ptr64}B", out void* begin))
                BufferBegin = *(sbyte**)begin;

            if (resolver.TryResolve($"?BufferEnd@CommonString@Unity@@3Q{NameMangling.Ptr64}BD{NameMangling.Ptr64}B", out void* end))
                BufferEnd = *(sbyte**)end;
        }

        public ReadOnlySpan<byte> GetData()
        {
            if (IsEmpty)
                return [];

            return new ReadOnlySpan<byte>((byte*)BufferBegin, Length);
        }
    }
}
