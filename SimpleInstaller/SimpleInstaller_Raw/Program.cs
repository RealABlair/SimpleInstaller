using System;
using System.IO;
using System.Text;
using ABSoftware;

namespace SimpleInstaller_Raw
{
    class Program
    {
        static byte[] split = new byte[] { 0x00, 0x00, 0x41, 0x54, 0x41, 0x44, 0x00, 0x00 };

        static void Main(string[] args)
        {
            System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

            Array.Reverse(split);
            ByteBuilder b = new ByteBuilder();
            byte[] data = File.ReadAllBytes(System.Reflection.Assembly.GetExecutingAssembly().Location);
            b.Append(data);
            if (!b.Contains(split))
            {
                Console.WriteLine("The setup program is broken!");
                Console.ReadKey();
                return;
            }
            int currentReadIndex = b.IndexOf(split) + split.Length;
            uint fileCount = BitConverter.ToUInt32(ReadShift(ref b, ref currentReadIndex, 4), 0);
            for (int i = 0; i < fileCount; i++)
            {
                int fileNameLength = BitConverter.ToInt32(ReadShift(ref b, ref currentReadIndex, 4), 0);
                string fileName = Encoding.UTF8.GetString(ReadShift(ref b, ref currentReadIndex, fileNameLength));
                Console.WriteLine("Unpacking {0}...", fileName);
                int fileDataLength = BitConverter.ToInt32(ReadShift(ref b, ref currentReadIndex, 4), 0);
                byte[] fileData = ReadShift(ref b, ref currentReadIndex, fileDataLength);
                string folder = Path.GetDirectoryName(fileName);
                if (folder != null && folder != string.Empty)
                    Directory.CreateDirectory(folder);
                File.WriteAllBytes(fileName, fileData);
            }
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }

        static byte[] ReadShift(ref ByteBuilder builder, ref int index, int length)
        {
            byte[] data = builder.GetRange(index, length);
            index += length;
            return data;
        }
    }
}
