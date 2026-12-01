using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.ProcenkoVA.Sprint2.Task7.V8.Lib
{
    public class DataService : ISprint2Task7V8
    {
        public bool CheckDotInShadedArea(double x, double y)
        {
            bool res;

            if ((y <= Math.Pow(x, 2)) && (y <= 4) && (x >= 0) && (y >= 0))
            {
                res = true;
            }
            else
            {
                res = false;
            }

            return res;
        }
    }
}
