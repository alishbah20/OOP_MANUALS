using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace unsolveddtask1
{
    class MyPoint
    {
        public int x, y;

        public MyPoint() { x = 0; y = 0; }
        public MyPoint(int x, int y) { this.x = x; this.y = y; }

        public int getX() => x;
        public int getY() => y;
        public void setX(int x) => this.x = x;
        public void setY(int y) => this.y = y;
        public void setXY(int x, int y) { this.x = x; this.y = y; }

        public double distanceWithCords(int x, int y)
        {
            int dx = this.x - x;
            int dy = this.y - y;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        public double distanceWithObject(MyPoint another) => distanceWithCords(another.x, another.y);
        public double distanceFromZero() => distanceWithCords(0, 0);
    }
}
