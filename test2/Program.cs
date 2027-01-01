using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
/*Lab Exam 5: Document Parser & Automated Folder Organizer
Coverage: Chapter 5 (StringWriter, StringReader, DirectoryInfo, FileInfo, File.Copy, File.Move, File.Delete)
Application Type: C# Console Application
Total Marks: 20
Scenario
Develop a Workspace Organizer & Log Formatter Utility that cleans up messy text notes in memory and organizes files across directories on disk.
Tasks
1.	Create a multi-line raw string containing at least 4 log entries separated by \n. Use StringWriter (backed by StringBuilder) to add a header and footer to the text in memory, calling Flush() and Close().
2.	Read the StringBuilder content using StringReader (while (reader.Peek() > -1)), count each non-empty line, and format them as "Line 1: ...", "Line 2: ...".
3.	Use DirectoryInfo to create two directories: D:\Workspace\Incoming and D:\Workspace\Archive (checking .Exists first).
4.	Write the formatted lines to D:\Workspace\Incoming\report.txt, inspect its metadata using FileInfo (FullName, DirectoryName, CreationTime, LastAccessTime), then:
o	Copy it to report_backup.txt using File.Copy.
o	Move the original file to D:\Workspace\Archive\report_final.txt using File.Move.
o	Ask the user whether to delete report_backup.txt using File.Delete.
Marking Scheme (20 Marks)
•	StringWriter (StringBuilder, Flush) and StringReader (Peek, ReadLine) line numbering: 4 Marks
•	DirectoryInfo creation/checks and FileInfo metadata inspection: 5 Marks
•	Working File.Copy, File.Move, and conditional File.Delete: 4 Marks
•	Exception handling (DirectoryNotFoundException, IOException) and clean resource disposal: 4 Marks
•	Demonstration of actual disk changes and group Q&A: 3 Marks

*/
namespace test2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string rawData = "Hello world \nHello world \nHello world \nHello world";
            StringBuilder f = new StringBuilder();
            StringWriter s = new StringWriter(f);
            s.WriteLine(rawData);
            s.Flush();
            s.Close();

            StringReader reader = new StringReader(f.ToString());
            int count = 0;
            while (reader.Peek() > -1)
            {
                count++;
                Console.WriteLine("Line"+count+": " +reader.ReadLine());
            }


            DirectoryInfo incoming = new DirectoryInfo(@"D:\Workspace\Incoming");
            DirectoryInfo archive = new DirectoryInfo(@"D:\Workspace\Archive");

            if (!incoming.Exists)
            {
                incoming.Create();
                Console.WriteLine("Incoming folder created.");
            }
            else
            {
                Console.WriteLine("Incoming folder already exists.");
            }

            if (!archive.Exists)
            {
                archive.Create();
                Console.WriteLine("Archive folder created.");
            }
            else
            {
                Console.WriteLine("Archive folder already exists.");
            }


            string source = @"D:\Workspace\Incoming\report.txt";

            string destination = @"D:\Workspace\Incoming\report_backup.txt";

            string final = @"D:\Workspace\Archive\report_final.txt";

            File.Copy(source, destination, true);
            Console.WriteLine("File copied successfully!");

            File.Move(source, final);
            Console.WriteLine("File moved successfully!");

            Console.WriteLine("Do you want to delete backup file? (yes/no)");
            string answer = Console.ReadLine();

            if (answer == "yes")
            {
                File.Delete(destination);
                Console.WriteLine("Backup file deleted!");
            }
            else
            {
                Console.WriteLine("Backup file kept.");
            }
        }
    }
}
