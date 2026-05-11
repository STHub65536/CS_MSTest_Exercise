using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TargetProject.Practice
{
    public class Calculator
    {
        /// <summary>
    /// 加算した結果を返す
    /// </summary>
    /// <param name="x">加算する値またはnull</param>
    /// <param name="y">加算する値またはnull</param>
    /// <returns>加算結果またはnull</returns>
    public int? Add(int? x , int? y)
    {
        return x + y;
    }
    }
}