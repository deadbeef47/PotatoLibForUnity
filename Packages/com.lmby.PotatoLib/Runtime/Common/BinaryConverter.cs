using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace PotatoLib.Common
{
    public static class BinaryConverter
    {
        public static byte[] ClassToByte<T>(T data)
        {
            using (MemoryStream ms = new())
            {
                BinaryFormatter bf = new();
                bf.Serialize(ms, data);
                return ms.ToArray();
            }
        }

        public static string ClassToString<T>(T data)
        {
            var bytes = ClassToByte(data);
            return Convert.ToBase64String(bytes, 0, bytes.Length);
        }
        public static T ByteToClass<T>(byte[] bytes)
        {
            using (MemoryStream ms = new(bytes))
            {
                BinaryFormatter bf = new();
                return (T)bf.Deserialize(ms);
            }
        }

        public static T StringToClass<T>(string data)
        {
            var byteData = Convert.FromBase64String(data);
            return ByteToClass<T>(byteData);
        }
    }
}
