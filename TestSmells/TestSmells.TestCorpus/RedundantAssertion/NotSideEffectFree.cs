using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace Corpus
{
    public record RedundantAssertion_NotSideEffectFree_Pt(int X, int Y);

    public class RedundantAssertion_NotSideEffectFree_Singleton
    {
        private static RedundantAssertion_NotSideEffectFree_Singleton instance;

        public static RedundantAssertion_NotSideEffectFree_Singleton Instance => instance ??= new RedundantAssertion_NotSideEffectFree_Singleton();
    }

    [TestClass]
    public class RedundantAssertion_NotSideEffectFree
    {
        [TestMethod]
        public void TestMethod1()
        {
            var i = 0;
            var list = new List<int> { 1 };
            Assert.AreEqual(new RedundantAssertion_NotSideEffectFree_Pt(1, 2), new RedundantAssertion_NotSideEffectFree_Pt(1, 2));
            Assert.AreNotEqual(Guid.NewGuid(), Guid.NewGuid());
            Assert.AreSame(RedundantAssertion_NotSideEffectFree_Singleton.Instance, RedundantAssertion_NotSideEffectFree_Singleton.Instance);
            Assert.AreNotEqual(i++, i++);
            Assert.AreNotSame(new object(), new object());
            Assert.AreNotSame(Make(), Make());
            Assert.AreEqual(list.ToArray().Length, list.ToArray().Length);
            Assert.AreEqual(list.Count, list.Count);
            Assert.AreEqual(list[0], list[0]);
            Assert.AreEqual($"{i}", $"{i}");
        }

        private static object Make() => new object();
    }
}