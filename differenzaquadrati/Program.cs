namespace differenzaquadrati
{
    internal class Program
    {
        static int SQ(int a, int b)
        {
            int s = 0;
            int q = 0;
            for (int i = a; i <= b; i++)
            {

                q = i * i;
                s = s + q;

            }
            return s;
        }
        static int QS(int a, int b)
        {
           int  m = 0;
            int S = 0;
            for (int i = a; i <= b; ++i)
            {
                S = S + i;

            }
            m = S * S;
            return m;
        }
        static int diff(int a, int b)
        {
            int diff = 0;
            int c=SQ(a, b);
            int c2=QS(a, b);
            if (c2 < c)
            {
                diff = c-c2;
               
            }
            else
            {
                diff =c2 - c;
            }
            return diff;
        }
        static void Main(string[] args)
        {
          
            int risultato = diff(7, 3);
            Console.WriteLine("il risultato è " + risultato );
        }
    }
}
