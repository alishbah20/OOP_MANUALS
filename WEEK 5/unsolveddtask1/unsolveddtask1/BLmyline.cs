using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace unsolveddtask1
{
    class MyLine
    {
        public MyPoint begin, end;

        public MyLine(MyPoint begin, MyPoint end)
        {
            this.begin = begin;
            this.end = end;
        }

        public MyPoint getBegin() => begin;
        public MyPoint getEnd() => end;
        public void setBegin(MyPoint b) => begin = b;
        public void setEnd(MyPoint e) => end = e;

        public double getLength() => begin.distanceWithObject(end);
        public double getGradient()
        {
            if (begin.x == end.x) return 0;
            return (double)(end.y - begin.y) / (end.x - begin.x);
        }
    }
}
