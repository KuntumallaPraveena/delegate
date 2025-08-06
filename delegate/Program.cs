using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace @delegate
{
    class Calculate      //Defining class
    {
        internal int Add(int x,int y)     //defining method
        {
            return x + y;
        }
    }
    internal delegate int Mydelegate(int x, int y);   //defining delegate
    internal class Program
    {
        static void Main(string[] args)
        {
            Calculate obj = new Calculate();
            Mydelegate dobj = new Mydelegate(obj.Add);//creating object for delegate and initializing method name
            int result = dobj(100, 200);              //invoking the method using the delegate object
            Console.WriteLine("Addition result is:" + result);
        }
    }
}
