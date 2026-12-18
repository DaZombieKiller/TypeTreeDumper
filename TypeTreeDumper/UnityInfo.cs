using System.Collections.Generic;
using Unity;

namespace TypeTreeDumper
{
    internal class UnityInfo
    {
        public List<UnityString> Strings { get; set; }
        public List<UnityClass> Classes { get; set; }

        public static UnityInfo Create(UnityEngine engine,
            TransferInstructionFlags releaseFlags = TransferInstructionFlags.SerializeGameRelease,
            TransferInstructionFlags editorFlags = TransferInstructionFlags.None)
        {
            var result = new UnityInfo();
            result.Strings = UnityString.MakeList(engine.CommonString);
            result.Classes = UnityClass.MakeList(engine, releaseFlags, editorFlags);
            return result;
        }
    }
}
