
using System;

namespace singleresponsible
{
    class reports
    {
        public void getreports()
        {
            Console.WriteLine("reports content");
        }
        public void printreports()
        {
            Console.WriteLine("print printed");
        }
        public void billreports()
        {
            Console.WriteLine("bill generated");
        }
    }
    class getreport
    {
        public void getreports()
        { 
            Console.WriteLine("reports content");
        }

    }
    class printreports
    {
        public void billreports()
        {
            Console.WriteLine("print reports");
        }
        public void msword()
        {
            Console.WriteLine("ms word document");
        }
        public void pdfprint()
        {
            Console.WriteLine("pdf print");

        }
    }
    class billreports
    {
        public void billreport()
        {
            Console.WriteLine("bill generated");
        }
    }
       
    internal class Program
    {
        static void Main(string[] args)
        {
            reports r = new reports();
            r.getreports();
            r.printreports();
            r.billreports();
        }
    }
}
