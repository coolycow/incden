using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IncDen
{
    class TerraScan_Math
    {
        public Int32 DblToInt32(double D)
        {
            if (D < 0.0) return ( (Int32)(D - 0.5) );

            return ( (Int32)(D + 0.5) );
        }
        
        
        // Квадрат расстояния в 2D для Point3d
        public Int64 QDistance2(Point3d a, Point3d b)
        {
            Int32 dx = a.x - b.x;
            Int32 dy = a.y - b.y;
            return dx * dx + dy * dy;
        }

        // Квадрат расстояния в 3D для Point3d
        public Int64 QDistance3(Point3d a, Point3d b)
        {
            Int32 dx = a.x - b.x;
            Int32 dy = a.y - b.y;
            Int32 dz = a.z - b.z;
            return dx * dx + dy * dy + dz * dz;
        }

        // Интерполяция значений Int32
        public Int32 InterpolationCoordinateByTime(Int32 StartValue, Int32 EndValue, double NowPosition, double StartPosition, double EndPosition)
        {
            double b = EndPosition - StartPosition;

            if (b == 0) return StartValue;

            double a = (NowPosition - StartPosition) * (EndValue - StartValue);

            return DblToInt32(StartValue + a / b);
        }

        // Сдвинуть точку по вдоль по вектору (ab)
        // на L >0 -вперёд, <0 -назад
        // Rab - длина отрезка ab должна быть вычислена
        public void Move3dL(ref Point3d p, Point3d a, Point3d b, double L, double Rab)
        {
            if (Rab == 0) return;  // Отрезок нулевой длины
            double k = L / Rab;
            p = new Point3d(
                p.x + k * (b.x - a.x),
                p.y + k * (b.y - a.y),
                p.z + k * (b.z - a.z)
                );
        }

        // Угол между точками в пространстве
        public double OptenAngleBetweenPoint3d(Point3d a, Point3d b)
        {
            if (a.x == b.x && a.y == b.y && a.z == b.z) return 0;

            Point3d c = new Point3d(b.x, b.y, a.z);
            Point3d ab = new Point3d(b.x - a.x, b.y - a.y, b.z - a.z);
            Point3d ac = new Point3d(c.x - a.x, c.y - a.y, c.z - a.z);

            Int32 scal = ab.x * ac.x + ab.y * ac.y + ab.z * ac.z;
            double modulAB = Math.Sqrt(ab.x * ab.x + ab.y * ab.y + ab.z * ab.z);
            double modulAC = Math.Sqrt(ac.x * ac.x + ac.y * ac.y + ac.z * ac.z);

            double cosA = scal / (modulAB * modulAC);

            if (cosA < -1.0) cosA = -1.0;
            if (cosA > 1.0) cosA = 1.0;

            return Math.Acos(cosA);
        }

        // Возвращает направляющие косинусы по 3 осям для вектора ab
        public DPoint3d DirectionCosines(Point3d a, Point3d b)
        {
            Point3d ab = new Point3d();
            ab.x = b.x - a.x;
            ab.y = b.y - a.y;
            ab.z = b.z - a.z;

            double modulAB = Math.Sqrt(ab.x * ab.x + ab.y * ab.y + ab.z * ab.z);

            return new DPoint3d(ab.x / modulAB, ab.y / modulAB, ab.z / modulAB);
        }

        // Градусы в радианы
        public double DegToRad(double a)
        {
            return a * Math.PI / 180;
        }

        // Радианы в градусы
        public double RadToDeg(double a)
        {
            return a * 180 / Math.PI;
        }
    }
}
