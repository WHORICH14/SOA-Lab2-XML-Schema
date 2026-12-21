using System;
using System.IO;
using System.Xml.Serialization;

namespace ConsoleApplication11
{
    class Program
    {
        static void Main(string[] args)
        {
            XmlSerializer serializer =
                new XmlSerializer(typeof(customer));

            string path = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                @"Downloads\lab2\customer-jaxb.xml");

            TextReader reader = new StreamReader(path);

            customer po = (customer)serializer.Deserialize(reader);

            Console.WriteLine(po.name);

            foreach (phoneNumber p in po.phonenumber)
            {
                Console.WriteLine(p.number);
            }

            reader.Close();
            Console.Read();
        }
    }
}