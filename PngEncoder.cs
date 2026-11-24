using System;
using System.IO;
using System.IO.Compression;

namespace FirestoneCardsRenderer
{
    /// <summary>
    /// Minimal managed PNG encoder (8-bit RGB / RGBA), so encoding can run on worker threads.
    /// Unity's ImageConversion.EncodeArrayToPNG never completes when called off the main thread in the HS client.
    /// </summary>
    public static class PngEncoder
    {
        private static readonly uint[] CrcTable = BuildCrcTable();

        /// <param name="raw">Unity raw texture data: tightly packed rows, bottom row first</param>
        /// <param name="channels">3 for RGB24, 4 for RGBA32</param>
        public static byte[] Encode(byte[] raw, int width, int height, int channels)
        {
            int stride = width * channels;
            byte[] filtered = new byte[(stride + 1) * height];
            byte[] prev = new byte[stride];
            byte[] cur = new byte[stride];
            byte[] best = new byte[stride];
            byte[] candidate = new byte[stride];
            for (int y = 0; y < height; y++)
            {
                // PNG rows go top to bottom, Unity rows bottom to top
                Buffer.BlockCopy(raw, (height - 1 - y) * stride, cur, 0, stride);
                byte bestFilter = 0;
                long bestScore = long.MaxValue;
                for (byte filter = 0; filter < 5; filter++)
                {
                    long score = ApplyFilter(filter, cur, prev, candidate, channels);
                    if (score < bestScore)
                    {
                        bestScore = score;
                        bestFilter = filter;
                        Buffer.BlockCopy(candidate, 0, best, 0, stride);
                    }
                }
                int offset = y * (stride + 1);
                filtered[offset] = bestFilter;
                Buffer.BlockCopy(best, 0, filtered, offset + 1, stride);
                var tmp = prev; prev = cur; cur = tmp;
            }

            using (var ms = new MemoryStream())
            {
                ms.Write(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }, 0, 8);
                byte[] ihdr = new byte[13];
                WriteBigEndian(ihdr, 0, (uint)width);
                WriteBigEndian(ihdr, 4, (uint)height);
                ihdr[8] = 8; // bit depth
                ihdr[9] = (byte)(channels == 4 ? 6 : 2); // color type: RGBA or RGB
                WriteChunk(ms, "IHDR", ihdr);
                WriteChunk(ms, "IDAT", Zlib(filtered));
                WriteChunk(ms, "IEND", new byte[0]);
                return ms.ToArray();
            }
        }

        // Returns the sum of absolute values of the filtered bytes (libpng's heuristic for picking a filter)
        private static long ApplyFilter(byte filter, byte[] cur, byte[] prev, byte[] output, int bpp)
        {
            long sum = 0;
            for (int i = 0; i < cur.Length; i++)
            {
                int a = i >= bpp ? cur[i - bpp] : 0;
                int b = prev[i];
                int c = i >= bpp ? prev[i - bpp] : 0;
                int predictor;
                switch (filter)
                {
                    case 1: predictor = a; break;
                    case 2: predictor = b; break;
                    case 3: predictor = (a + b) >> 1; break;
                    case 4: predictor = Paeth(a, b, c); break;
                    default: predictor = 0; break;
                }
                byte value = (byte)(cur[i] - predictor);
                output[i] = value;
                sum += value < 128 ? value : 256 - value;
            }
            return sum;
        }

        private static int Paeth(int a, int b, int c)
        {
            int p = a + b - c;
            int pa = Math.Abs(p - a);
            int pb = Math.Abs(p - b);
            int pc = Math.Abs(p - c);
            if (pa <= pb && pa <= pc) return a;
            return pb <= pc ? b : c;
        }

        private static byte[] Zlib(byte[] data)
        {
            using (var ms = new MemoryStream())
            {
                ms.WriteByte(0x78);
                ms.WriteByte(0x9C);
                using (var deflate = new DeflateStream(ms, CompressionMode.Compress, true))
                {
                    deflate.Write(data, 0, data.Length);
                }
                uint adler = Adler32(data);
                ms.WriteByte((byte)(adler >> 24));
                ms.WriteByte((byte)(adler >> 16));
                ms.WriteByte((byte)(adler >> 8));
                ms.WriteByte((byte)adler);
                return ms.ToArray();
            }
        }

        private static uint Adler32(byte[] data)
        {
            const uint mod = 65521;
            uint a = 1, b = 0;
            int i = 0;
            while (i < data.Length)
            {
                // 5552 is the largest block size that can't overflow before the modulo
                int end = Math.Min(i + 5552, data.Length);
                for (; i < end; i++)
                {
                    a += data[i];
                    b += a;
                }
                a %= mod;
                b %= mod;
            }
            return (b << 16) | a;
        }

        private static void WriteChunk(Stream stream, string type, byte[] data)
        {
            byte[] header = new byte[8];
            WriteBigEndian(header, 0, (uint)data.Length);
            for (int i = 0; i < 4; i++) header[4 + i] = (byte)type[i];
            stream.Write(header, 0, 8);
            stream.Write(data, 0, data.Length);
            uint crc = 0xFFFFFFFF;
            for (int i = 4; i < 8; i++) crc = CrcTable[(crc ^ header[i]) & 0xFF] ^ (crc >> 8);
            for (int i = 0; i < data.Length; i++) crc = CrcTable[(crc ^ data[i]) & 0xFF] ^ (crc >> 8);
            byte[] crcBytes = new byte[4];
            WriteBigEndian(crcBytes, 0, crc ^ 0xFFFFFFFF);
            stream.Write(crcBytes, 0, 4);
        }

        private static void WriteBigEndian(byte[] buffer, int offset, uint value)
        {
            buffer[offset] = (byte)(value >> 24);
            buffer[offset + 1] = (byte)(value >> 16);
            buffer[offset + 2] = (byte)(value >> 8);
            buffer[offset + 3] = (byte)value;
        }

        private static uint[] BuildCrcTable()
        {
            var table = new uint[256];
            for (uint n = 0; n < 256; n++)
            {
                uint c = n;
                for (int k = 0; k < 8; k++)
                {
                    c = (c & 1) != 0 ? 0xEDB88320 ^ (c >> 1) : c >> 1;
                }
                table[n] = c;
            }
            return table;
        }
    }
}
