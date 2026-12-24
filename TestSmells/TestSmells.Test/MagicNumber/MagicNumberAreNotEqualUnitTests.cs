using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using static TestSmells.Test.SmellVerifier;

namespace TestSmells.Test.MagicNumber
{
    [TestClass]
    public class MagicNumberAreNotEqualUnitTests
    {
        private const string Smell = "MagicNumber";

        private static string Source(string file) => Corpus.Read(Smell, "AreNotEqual", file);

        // Tests are named by the type of value given to the assertion method.
        // L means the value is a literal. For example, IntLInt means the assertion method is given an integer literal value,
        // then an integer value (in a variable).
        // Types that don't have a literal suffix are cast inside the method (Ex: Assert.AreNotEqual((byte)1, b)).

        [TestMethod]
        public Task ObjObj() =>
            VerifyAsync(Smell, Source("ObjObj.cs"));

        [TestMethod]
        public Task StringString() =>
            VerifyAsync(Smell, Source("StrStr.cs"));

        [TestMethod]
        public Task StringStringL() =>
            VerifyAsync(Smell, Source("StrStrL.cs"));

        [TestMethod]
        public Task StringLString() =>
            VerifyAsync(Smell, Source("StrLStr.cs"));

        [TestMethod]
        public Task StringLStringL() =>
            VerifyAsync(Smell, Source("StrLStrL.cs"));

        [TestMethod]
        public Task DoubleDouble() =>
            VerifyAsync(Smell, Source("DoubleDouble.cs"),
                Diag(Smell, At(13, 38, 13, 41), "AreNotEqual", "0.2"));

        [TestMethod]
        public Task DoubleDoubleL() =>
            VerifyAsync(Smell, Source("DoubleDoubleL.cs"),
                Diag(Smell, At(12, 35, 12, 39), "AreNotEqual", "2.5d"),
                Diag(Smell, At(12, 41, 12, 44), "AreNotEqual", "0.2"));

        [TestMethod]
        public Task DoubleLDouble() =>
            VerifyAsync(Smell, Source("DoubleLDouble.cs"),
                Diag(Smell, At(12, 32, 12, 36), "AreNotEqual", "1.5d"),
                Diag(Smell, At(12, 41, 12, 44), "AreNotEqual", "0.2"));

        [TestMethod]
        public Task DoubleLDoubleL() =>
            VerifyAsync(Smell, Source("DoubleLDoubleL.cs"),
                Diag(Smell, At(12, 32, 12, 36), "AreNotEqual", "1.5d"),
                Diag(Smell, At(12, 38, 12, 42), "AreNotEqual", "2.5d"),
                Diag(Smell, At(12, 44, 12, 47), "AreNotEqual", "0.2"));

        [TestMethod]
        public Task FloatFloat() =>
            VerifyAsync(Smell, Source("FloatFloat.cs"),
                Diag(Smell, At(13, 38, 13, 41), "AreNotEqual", "0.2"));

        [TestMethod]
        public Task FloatFloatL() =>
            VerifyAsync(Smell, Source("FloatFloatL.cs"),
                Diag(Smell, At(12, 35, 12, 39), "AreNotEqual", "2.5F"),
                Diag(Smell, At(12, 41, 12, 44), "AreNotEqual", "0.2"));

        [TestMethod]
        public Task FloatLFloat() =>
            VerifyAsync(Smell, Source("FloatLFloat.cs"),
                Diag(Smell, At(12, 32, 12, 36), "AreNotEqual", "1.5F"),
                Diag(Smell, At(12, 41, 12, 44), "AreNotEqual", "0.2"));

        [TestMethod]
        public Task FloatLFloatL() =>
            VerifyAsync(Smell, Source("FloatLFloatL.cs"),
                Diag(Smell, At(12, 32, 12, 36), "AreNotEqual", "1.5F"),
                Diag(Smell, At(12, 38, 12, 42), "AreNotEqual", "2.5F"),
                Diag(Smell, At(12, 44, 12, 47), "AreNotEqual", "0.2"));

        [TestMethod]
        public Task SbyteSbyte() =>
            VerifyAsync(Smell, Source("SbyteSbyte.cs"));

        [TestMethod]
        public Task SbyteSbyteL() =>
            VerifyAsync(Smell, Source("SbyteSbyteL.cs"),
                Diag(Smell, At(12, 35, 12, 43), "AreNotEqual", "(sbyte)2"));

        [TestMethod]
        public Task SbyteLSbyte() =>
            VerifyAsync(Smell, Source("SbyteLSbyte.cs"),
                Diag(Smell, At(12, 32, 12, 40), "AreNotEqual", "(sbyte)1"));

        [TestMethod]
        public Task SbyteLSbyteL() =>
            VerifyAsync(Smell, Source("SbyteLSbyteL.cs"),
                Diag(Smell, At(12, 32, 12, 40), "AreNotEqual", "(sbyte)1"),
                Diag(Smell, At(12, 42, 12, 50), "AreNotEqual", "(sbyte)2"));

        [TestMethod]
        public Task ByteByte() =>
            VerifyAsync(Smell, Source("ByteByte.cs"));

        [TestMethod]
        public Task ByteByteL() =>
            VerifyAsync(Smell, Source("ByteByteL.cs"),
                Diag(Smell, At(12, 35, 12, 42), "AreNotEqual", "(byte)2"));

        [TestMethod]
        public Task ByteLByte() =>
            VerifyAsync(Smell, Source("ByteLByte.cs"),
                Diag(Smell, At(12, 32, 12, 39), "AreNotEqual", "(byte)1"));

        [TestMethod]
        public Task ByteLByteL() =>
            VerifyAsync(Smell, Source("ByteLByteL.cs"),
                Diag(Smell, At(12, 32, 12, 39), "AreNotEqual", "(byte)1"),
                Diag(Smell, At(12, 41, 12, 48), "AreNotEqual", "(byte)2"));

        [TestMethod]
        public Task ShortShort() =>
            VerifyAsync(Smell, Source("ShortShort.cs"));

        [TestMethod]
        public Task ShortShortL() =>
            VerifyAsync(Smell, Source("ShortShortL.cs"),
                Diag(Smell, At(12, 35, 12, 43), "AreNotEqual", "(short)2"));

        [TestMethod]
        public Task ShortLShort() =>
            VerifyAsync(Smell, Source("ShortLShort.cs"),
                Diag(Smell, At(12, 32, 12, 40), "AreNotEqual", "(short)1"));

        [TestMethod]
        public Task ShortLShortL() =>
            VerifyAsync(Smell, Source("ShortLShortL.cs"),
                Diag(Smell, At(12, 32, 12, 40), "AreNotEqual", "(short)1"),
                Diag(Smell, At(12, 42, 12, 50), "AreNotEqual", "(short)2"));

        [TestMethod]
        public Task UshortUshort() =>
            VerifyAsync(Smell, Source("UshortUshort.cs"));

        [TestMethod]
        public Task UshortUshortL() =>
            VerifyAsync(Smell, Source("UshortUshortL.cs"),
                Diag(Smell, At(12, 35, 12, 44), "AreNotEqual", "(ushort)2"));

        [TestMethod]
        public Task UshortLUshort() =>
            VerifyAsync(Smell, Source("UshortLUshort.cs"),
                Diag(Smell, At(12, 32, 12, 41), "AreNotEqual", "(ushort)1"));

        [TestMethod]
        public Task UshortLUshortL() =>
            VerifyAsync(Smell, Source("UshortLUshortL.cs"),
                Diag(Smell, At(12, 32, 12, 41), "AreNotEqual", "(ushort)1"),
                Diag(Smell, At(12, 43, 12, 52), "AreNotEqual", "(ushort)2"));

        [TestMethod]
        public Task IntInt() =>
            VerifyAsync(Smell, Source("IntInt.cs"));

        [TestMethod]
        public Task IntIntL() =>
            VerifyAsync(Smell, Source("IntIntL.cs"),
                Diag(Smell, At(12, 35, 12, 36), "AreNotEqual", "2"));

        [TestMethod]
        public Task IntLInt() =>
            VerifyAsync(Smell, Source("IntLInt.cs"),
                Diag(Smell, At(12, 32, 12, 33), "AreNotEqual", "1"));

        [TestMethod]
        public Task IntLIntL() =>
            VerifyAsync(Smell, Source("IntLIntL.cs"),
                Diag(Smell, At(12, 32, 12, 33), "AreNotEqual", "1"),
                Diag(Smell, At(12, 35, 12, 36), "AreNotEqual", "2"));

        [TestMethod]
        public Task UintUint() =>
            VerifyAsync(Smell, Source("UintUint.cs"));

        [TestMethod]
        public Task UintUintL() =>
            VerifyAsync(Smell, Source("UintUintL.cs"),
                Diag(Smell, At(12, 35, 12, 37), "AreNotEqual", "2u"));

        [TestMethod]
        public Task UintLUint() =>
            VerifyAsync(Smell, Source("UintLUint.cs"),
                Diag(Smell, At(12, 32, 12, 34), "AreNotEqual", "1u"));

        [TestMethod]
        public Task UintLUintL() =>
            VerifyAsync(Smell, Source("UintLUintL.cs"),
                Diag(Smell, At(12, 32, 12, 34), "AreNotEqual", "1u"),
                Diag(Smell, At(12, 36, 12, 38), "AreNotEqual", "2u"));

        [TestMethod]
        public Task LongLong() =>
            VerifyAsync(Smell, Source("LongLong.cs"));

        [TestMethod]
        public Task LongLongL() =>
            VerifyAsync(Smell, Source("LongLongL.cs"),
                Diag(Smell, At(12, 35, 12, 37), "AreNotEqual", "2l"));

        [TestMethod]
        public Task LongLLong() =>
            VerifyAsync(Smell, Source("LongLLong.cs"),
                Diag(Smell, At(12, 32, 12, 34), "AreNotEqual", "1l"));

        [TestMethod]
        public Task LongLLongL() =>
            VerifyAsync(Smell, Source("LongLLongL.cs"),
                Diag(Smell, At(12, 32, 12, 34), "AreNotEqual", "1l"),
                Diag(Smell, At(12, 36, 12, 38), "AreNotEqual", "2l"));

        [TestMethod]
        public Task UlongUlong() =>
            VerifyAsync(Smell, Source("UlongUlong.cs"));

        [TestMethod]
        public Task UlongUlongL() =>
            VerifyAsync(Smell, Source("UlongUlongL.cs"),
                Diag(Smell, At(12, 35, 12, 38), "AreNotEqual", "2ul"));

        [TestMethod]
        public Task UlongLUlong() =>
            VerifyAsync(Smell, Source("UlongLUlong.cs"),
                Diag(Smell, At(12, 32, 12, 35), "AreNotEqual", "1ul"));

        [TestMethod]
        public Task UlongLUlongL() =>
            VerifyAsync(Smell, Source("UlongLUlongL.cs"),
                Diag(Smell, At(12, 32, 12, 35), "AreNotEqual", "1ul"),
                Diag(Smell, At(12, 37, 12, 40), "AreNotEqual", "2ul"));

        [TestMethod]
        public Task NintNint() =>
            VerifyAsync(Smell, Source("NintNint.cs"));

        [TestMethod]
        public Task NintNintL() =>
            VerifyAsync(Smell, Source("NintNintL.cs"),
                Diag(Smell, At(12, 35, 12, 42), "AreNotEqual", "(nint)2"));

        [TestMethod]
        public Task NintLNint() =>
            VerifyAsync(Smell, Source("NintLNint.cs"),
                Diag(Smell, At(12, 32, 12, 39), "AreNotEqual", "(nint)1"));

        [TestMethod]
        public Task NintLNintL() =>
            VerifyAsync(Smell, Source("NintLNintL.cs"),
                Diag(Smell, At(12, 32, 12, 39), "AreNotEqual", "(nint)1"),
                Diag(Smell, At(12, 41, 12, 48), "AreNotEqual", "(nint)2"));

        [TestMethod]
        public Task NuintNuint() =>
            VerifyAsync(Smell, Source("NuintNuint.cs"));

        [TestMethod]
        public Task NuintNuintL() =>
            VerifyAsync(Smell, Source("NuintNuintL.cs"),
                Diag(Smell, At(12, 35, 12, 43), "AreNotEqual", "(nuint)2"));

        [TestMethod]
        public Task NuintLNuint() =>
            VerifyAsync(Smell, Source("NuintLNuint.cs"),
                Diag(Smell, At(12, 32, 12, 40), "AreNotEqual", "(nuint)1"));

        [TestMethod]
        public Task NuintLNuintL() =>
            VerifyAsync(Smell, Source("NuintLNuintL.cs"),
                Diag(Smell, At(12, 32, 12, 40), "AreNotEqual", "(nuint)1"),
                Diag(Smell, At(12, 42, 12, 50), "AreNotEqual", "(nuint)2"));
    }
}
