using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks.Dataflow;

namespace MyFirst
{
    internal class Program
    {
        static void Main(string[] args)
        {
           person obj = new person();
            obj.Show();

            child c = new child();
            c.Show();

            person p = new child2();
            p.Show();

            
        }
        public  class person
        {
          public virtual void Show()
            {
                Console.WriteLine("person class");
            }
        }
        public class child : person
        {
            public override void Show()
            {
                Console.WriteLine("child class");
              }
        }
        public class child2 : child
        {
            public override void Show()
            {
                Console.WriteLine("child2 class");
            }
        }
    }
}
