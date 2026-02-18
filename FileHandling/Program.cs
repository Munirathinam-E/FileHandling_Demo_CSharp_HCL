using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
namespace FileHandling
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // File.Create(@"C:\FileHandling\test.txt").Close();
            // File.WriteAllText(@"C:\FileHandling\test.txt", "Hello everyone");


            // string data = File.ReadAllText(@"C:\FileHandling\test.txt");
            // Console.WriteLine(data);


            // File.AppendAllText(@"C:\FileHandling\test.txt", "\nWelcome");
            // string[] lines = File.ReadAllLines(@"C:\FileHandling\test.txt");
            // Console.WriteLine(lines);


            // File.Copy(@"C:\FileHandling\test.txt", @"C:\FileHandling\copy.txt",true);

            //// File.Move(@"C:\FileHandling\copy.txt", @"C:\FileHandling\moved.txt");

            // File.Delete(@"C:\FileHandling\moved.txt");

            // if (File.Exists(@"C:\FileHandling\test.txt"))
            //     Console.WriteLine("File Exists");



            // Directory.CreateDirectory(@"C:\MyFolder");
            // if(Directory.Exists(@"C:\MyFolder"))
            //     Console.WriteLine("Directory Exists");

            // string[] files = Directory.GetFiles(@"C:\MyFolder");

            // Directory.Delete(@"C:\MyFolder", true);


            // FileInfo file = new FileInfo(@"C:\FileHandling\info.txt");
            // file.Create().Close();
            // File.WriteAllText(file.FullName,"Using FileInfo");
            // Console.WriteLine(file.Length);
            // Console.WriteLine(file.CreationTime);






            //FileStream fs = new FileStream(@"C:\FileHandling\file.txt", FileMode.Create, FileAccess.Write);
            //byte[] datas = System.Text.Encoding.UTF8.GetBytes("Hello");
            //fs.Write(datas, 0, datas.Length);
            //fs.Close();


            //StreamWriter sw = new StreamWriter(@"C:\FileHandling\streamfile.txt");
            //sw.WriteLine("Hello");
            //sw.Close();


            //StreamReader sr = new StreamReader(@"C:\FileHandling\streamfile.txt");
            //string content = sr.ReadToEnd();
            //Console.WriteLine(content);
            //sr.Close();


            //BinaryWriter bw = new BinaryWriter(
            //    File.Open(@"C:\FileHandling\data.bin", FileMode.Create)

            //);
            //bw.Write(10);
            //bw.Write(5.5);
            //bw.Write(true);
            //bw.Write("CSharp");
            //bw.Close();


            BinaryReader br = null;
            try
            {
                FileStream fs = new FileStream(@"C:\FileHandling\data.bin", FileMode.Open);
                br = new BinaryReader(fs);

                int a = br.ReadInt32();
                double b = br.ReadDouble();
                bool c = br.ReadBoolean();
                string d = br.ReadString();

                Console.WriteLine(a);
                Console.WriteLine(b);
                Console.WriteLine(c);
                Console.WriteLine(d);
                Console.WriteLine(Console.ReadLine());
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                if (br != null)
                    br.Close();
            }


        }
    }
}
