using System;
using System.Buffers.Binary;
using System.Text;

namespace StringHash
{
    /// <summary>
    /// Warcraft III 的 StringHash（SStrHash2，Bob Jenkins lookup2 的 32 位变体）实现。
    /// </summary>
    public static class War3StringHash
    {
        private const uint GoldenRatio = 0x9E3779B9u;
        private const int StackBufferLimit = 1024;

        /// <summary>
        /// 计算 Warcraft III StringHash。
        /// 输入会先做规范化：'/' 替换为 '\'，并转换为大写，然后按 UTF-8 编码进行哈希。
        /// </summary>
        /// <remarks>
        /// 当前使用 ToUpperInvariant() 做 Unicode 大写；经典 SStrHash2 参考实现只对 ASCII a-z 转大写。
        /// </remarks>
        /// <param name="inputs">要计算哈希的字符串。</param>
        /// <returns>32 位有符号整数，与 JASS StringHash 的返回值一致。</returns>
        /// <exception cref="ArgumentNullException"><paramref name="inputs"/> 为 null 时抛出。</exception>
        public static int StringHash(string inputs)
        {
            if (inputs is null)
            {
                throw new ArgumentNullException(nameof(inputs));
            }

            string normalized = inputs.Replace('/', '\\').ToUpperInvariant();

            if (normalized.Length == 0)
            {
                return ComputeHash(ReadOnlySpan<byte>.Empty);
            }

            int maxByteCount = Encoding.UTF8.GetMaxByteCount(normalized.Length);

            if (maxByteCount <= StackBufferLimit)
            {
                Span<byte> buffer = stackalloc byte[maxByteCount];
                int byteCount = Encoding.UTF8.GetBytes(normalized, buffer);
                return ComputeHash(buffer.Slice(0, byteCount));
            }

            return ComputeHash(Encoding.UTF8.GetBytes(normalized));
        }

        /// <summary>
        /// 对已编码为 UTF-8 的字节序列执行 SStrHash2 混合。
        /// </summary>
        private static int ComputeHash(ReadOnlySpan<byte> data)
        {
            unchecked
            {
                uint a = GoldenRatio;
                uint b = GoldenRatio;
                uint c = 0;

                int offset = 0;
                int remaining = data.Length;

                while (remaining >= 12)
                {
                    a += BinaryPrimitives.ReadUInt32LittleEndian(data.Slice(offset, 4));
                    b += BinaryPrimitives.ReadUInt32LittleEndian(data.Slice(offset + 4, 4));
                    c += BinaryPrimitives.ReadUInt32LittleEndian(data.Slice(offset + 8, 4));
                    Mix(ref a, ref b, ref c);

                    offset += 12;
                    remaining -= 12;
                }

                c += (uint)data.Length;

                switch (remaining)
                {
                    case 11: c += (uint)data[offset + 10] << 24; goto case 10;
                    case 10: c += (uint)data[offset + 9] << 16; goto case 9;
                    case 9: c += (uint)data[offset + 8] << 8; goto case 8;
                    case 8: b += (uint)data[offset + 7] << 24; goto case 7;
                    case 7: b += (uint)data[offset + 6] << 16; goto case 6;
                    case 6: b += (uint)data[offset + 5] << 8; goto case 5;
                    case 5: b += data[offset + 4]; goto case 4;
                    case 4: a += (uint)data[offset + 3] << 24; goto case 3;
                    case 3: a += (uint)data[offset + 2] << 16; goto case 2;
                    case 2: a += (uint)data[offset + 1] << 8; goto case 1;
                    case 1: a += data[offset]; break;
                }

                Mix(ref a, ref b, ref c);
                return (int)c;
            }
        }

        /// <summary>
        /// Bob Jenkins lookup2 的 mix 步骤（uint 模 2^32 运算）。
        /// </summary>
        private static void Mix(ref uint a, ref uint b, ref uint c)
        {
            unchecked
            {
                a = (c >> 13) ^ (a - b - c);
                b = (a << 8) ^ (b - c - a);
                c = (b >> 13) ^ (c - a - b);
                a = (c >> 12) ^ (a - b - c);
                b = (a << 16) ^ (b - c - a);
                c = (b >> 5) ^ (c - a - b);
                a = (c >> 3) ^ (a - b - c);
                b = (a << 10) ^ (b - c - a);
                c = (b >> 15) ^ (c - a - b);
            }
        }
    }
}
