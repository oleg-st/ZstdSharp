using System;
using Xunit;

namespace ZstdSharp.Test
{
    public class ZstdAllocationTests
    {
        [Fact]
        public unsafe void AllocationFailureReturnsNull()
        {
            void* ptr = UnsafeHelper.malloc(ulong.MaxValue);
            Assert.True(ptr == null);
        }

        [Fact]
        public unsafe void ZeroedAllocationFailureReturnsNull()
        {
            void* ptr = UnsafeHelper.calloc(1, ulong.MaxValue);
            Assert.True(ptr == null);
        }
    }
}
