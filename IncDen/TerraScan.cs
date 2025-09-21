using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

namespace IncDen
{
    // Глобальные структуры
    /*
     * 30.10.2018 Изменен алгоритм считывания и записи. Считывание ускорилось примерно в 6 раз.
     */

    // Заголовок файла
    [StructLayout(LayoutKind.Sequential)]
    public struct ScanHdr
    {
        public Int32 HdrSize;                       // sizeof(ScanHdr)
        public Int32 HdrVersion;                    // Version 20020715, 20010712, 20010129 or 970404
        public Int32 RecogVal;                      // Always 970401

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public char[] RecogStr;                     // CXYZ

        public Int32 PntCnt;                          // Number of points stored. В оригинале long, но должен быть 32-битный
        public Int32 Units;                         // Units per meter = subpermast * uorpersub
        public double OrgX;                       // Coordinate system origin
        public double OrgY;
        public double OrgZ;
        public Int32 Time;                          // 32 bit integer time stamps appended to points
        public Int32 Color;                         // Color values appended to points

        // Возвращает ScanHdr в виде байтового массива для последующей записи в файл
        public byte[] getBytesArray()
        {
            byte[] buff = new byte[Marshal.SizeOf(this)];
            GCHandle handle = GCHandle.Alloc(buff, GCHandleType.Pinned);
            Marshal.StructureToPtr(this, handle.AddrOfPinnedObject(), false);
            handle.Free();
            return buff;
        }

        public void setPntCnt(Int32 pntcnt)
        {
            PntCnt = pntcnt;
        }

        // Считывает хедер из бинарного файла
        public ScanHdr(BinaryReader binaryReader)
        {
            HdrSize = binaryReader.ReadInt32();
            HdrVersion = binaryReader.ReadInt32();
            RecogVal = binaryReader.ReadInt32();

            RecogStr = binaryReader.ReadChars(4);

            PntCnt = binaryReader.ReadInt32();
            Units = binaryReader.ReadInt32();

            OrgX = binaryReader.ReadDouble();
            OrgY = binaryReader.ReadDouble();
            OrgZ = binaryReader.ReadDouble();

            Time = binaryReader.ReadInt32();
            Color = binaryReader.ReadInt32();
        }
    }

    // Базовые парамеры точки (время и цвет описываются и хранятся отдельно!)
    [StructLayout(LayoutKind.Sequential)]
    public struct ScanPnt
    {
        public Point3d Pnt; // Coordinates
        public byte Code; // Classification code
        public byte Echo; // Echo information
        public byte Flag; // Runtime flag (view visibility)
        public byte Mark; // Runtime flag
        public ushort Line; // Flightline number
        public ushort Intensity; // Intensity value

        // Отдает точку в виде байтового массива для последующей записи в файл
        public byte[] getBytesArray()
        {
            byte[] buff = new byte[Marshal.SizeOf(this)];
            GCHandle handle = GCHandle.Alloc(buff, GCHandleType.Pinned);
            Marshal.StructureToPtr(this, handle.AddrOfPinnedObject(), false);
            handle.Free();
            return buff;
        }

        public void setCode(byte code)
        {
            Code = code;
        }

        public ScanPnt(ScanPnt p)
        {
            Pnt = p.Pnt;
            Code = p.Code;
            Echo = p.Echo;
            Flag = p.Flag;
            Mark = p.Mark;
            Line = p.Line;
            Intensity = p.Intensity;
        }

        // Считывает точку из бинарного файла
        public ScanPnt(BinaryReader binaryReader)
        {
            Pnt = new Point3d(binaryReader);

            Code = binaryReader.ReadByte();
            Echo = binaryReader.ReadByte();
            Flag = binaryReader.ReadByte();
            Mark = binaryReader.ReadByte();
            Line = binaryReader.ReadUInt16();
            Intensity = binaryReader.ReadUInt16();
        }
    }

    // Координаты точки в виде структуры, содержащей методы для пересчета в double
    [StructLayout(LayoutKind.Sequential)]
    public struct Point3d
    {
        public Int32 x, y, z;

        public double double_X(ScanHdr scanHdr) {
            return (x - scanHdr.OrgX) / (double) scanHdr.Units;
        }

        public double double_Y(ScanHdr scanHdr)
        {
            return (y - scanHdr.OrgY) / (double)scanHdr.Units;
        }

        public double double_Z(ScanHdr scanHdr)
        {
            return (z - scanHdr.OrgZ) / (double)scanHdr.Units;
        }

        public Point3d(Int32 X, Int32 Y, Int32 Z)
        {
            x = X;
            y = Y;
            z = Z;
        }

        public Point3d(Point3d p)
        {
            x = p.x;
            y = p.y;
            z = p.z;
        }

        public Point3d(double X, double Y, double Z)
        {
            TerraScan_Math math = new TerraScan_Math();
            x = math.DblToInt32(X);
            y = math.DblToInt32(Y);
            z = math.DblToInt32(Z); 
        }

        // Считывает координаты из бинарного файла
        public Point3d(BinaryReader binaryReader)
        {
            x = binaryReader.ReadInt32();
            y = binaryReader.ReadInt32();
            z = binaryReader.ReadInt32();
        }

        // Отдает координаты в виде байтового массива для последующей записи в бинарный файл
        public byte[] getBytesArray()
        {
            byte[] buff = new byte[Marshal.SizeOf(this)];
            GCHandle handle = GCHandle.Alloc(buff, GCHandleType.Pinned);
            Marshal.StructureToPtr(this, handle.AddrOfPinnedObject(), false);
            handle.Free();
            return buff;
        }
    }

    // Цвет точки в виде структуры
    [StructLayout(LayoutKind.Sequential)]
    public struct ScanColor
    {
        public byte r, g, b, a;

        public ScanColor(byte R, byte G, byte B, byte A)
        {
            r = R;
            g = G;
            b = B;
            a = A;
        }

        // Считывает цвет из бинарного файла
        public ScanColor(BinaryReader binaryReader)
        {
            r = binaryReader.ReadByte();
            g = binaryReader.ReadByte();
            b = binaryReader.ReadByte();
            a = binaryReader.ReadByte();
        }

        // Отдает цвет в виде байтового массива для последующей записи в файл
        public byte[] getBytesArray()
        {
            byte[] buff = new byte[Marshal.SizeOf(this)];
            GCHandle handle = GCHandle.Alloc(buff, GCHandleType.Pinned);
            Marshal.StructureToPtr(this, handle.AddrOfPinnedObject(), false);
            handle.Free();
            return buff;
        }

        public ScanColor(ScanColor Color)
        {
            r = Color.r;
            g = Color.g;
            b = Color.b;
            a = Color.a;
        }
    }

    // Время точки в виде структуры, содержащей функцию пересчета
    [StructLayout(LayoutKind.Sequential)]
    public struct ScanTime
    {
        public UInt32 time;

        public double getDouble()
        {
            return time * 0.0002;
        }

        public ScanTime(UInt32 t)
        {
            time = t;
        }

        public ScanTime(double t)
        {
            time = Convert.ToUInt32(t / 0.0002);
        }

        public ScanTime(ScanTime Time)
        {
            time = Time.time;
        }

        // Считывает время из бинарного файла
        public ScanTime(BinaryReader binaryReader)
        {
            time = binaryReader.ReadUInt32();
        }

        // Отдает время в виде байтового массива для последующей записи в файл
        public byte[] getBytesArray()
        {
            byte[] buff = new byte[Marshal.SizeOf(this)];
            GCHandle handle = GCHandle.Alloc(buff, GCHandleType.Pinned);
            Marshal.StructureToPtr(this, handle.AddrOfPinnedObject(), false);
            handle.Free();
            return buff;
        }
    }

    public struct DPoint3d
    {
        public double x;
        public double y;
        public double z;

        public DPoint3d(double X, double Y, double Z)
        {
            x = X;
            y = Y;
            z = Z;
        }
    }

    public class TSize
    {
        public int ScanHdrSize;
        public int ScanPntSize;
        public int ScanColorSize;
        public int ScanTimeSize;

        public TSize()
        {
            ScanHdrSize = Marshal.SizeOf(typeof(ScanHdr));
            ScanPntSize = Marshal.SizeOf(typeof(ScanPnt));
            ScanColorSize = Marshal.SizeOf(typeof(ScanColor));
            ScanTimeSize = Marshal.SizeOf(typeof(ScanTime));
        }
    }

    class TerraScan
    {
        // Обнуляем все массивы и любые вспомогательные значения
        public ScanHdr scanHdr = new ScanHdr();
        public List<ScanTime> scanTimes = new List<ScanTime>();
        public List<ScanColor> scanColors = new List<ScanColor>();
        public List<ScanPnt> scanPoints = new List<ScanPnt>();

        // Ускорения считывания за счет статического хранения размеров структур
        private static int ScanHdrSize = Marshal.SizeOf(typeof(ScanHdr));
        private static int ScanPntSize = Marshal.SizeOf(typeof(ScanPnt));
        private static int ScanColorSize = Marshal.SizeOf(typeof(ScanColor));
        private static int ScanTimeSize = Marshal.SizeOf(typeof(ScanTime));

        // Считывание хэдера
        public Int32 readScanHdr(string file_name)
        {
            try
            {
                using (BinaryReader reader = new BinaryReader(File.Open(file_name, FileMode.Open)))
                {
                    scanHdr = new ScanHdr(reader);
                    reader.Close();
                }
                return 1;
            }
            catch
            {
                return 0;
            }
        }

        // Считывание точек из файла. Заранее считывать хэдер не нужно.
        public Int32 readScanPnt(string file_name)
        {           
            scanHdr = new ScanHdr();
            scanTimes = new List<ScanTime>();
            scanColors = new List<ScanColor>();
            scanPoints = new List<ScanPnt>();

            if (readScanHdr(file_name) == 0)
            {
                return -1;
            }

            if (scanHdr.PntCnt == 0)
            {
                return -2;
            }

            try
            {
                Console.WriteLine(DateTime.Now + " Start read " + file_name);

                using (BinaryReader reader = new BinaryReader(File.Open(file_name, FileMode.Open)))
                {
                    scanHdr = new ScanHdr(reader);

                    // Длина потока хранится в отдельной переменной, т.к. значение reader.BaseStream.Length не кешируется
                    // Позиция в файле рассчитывается отдельно, т.к. значение reader.BaseStream.Position не кешируется
                    long Length = reader.BaseStream.Length;
                    long Position = reader.BaseStream.Position;

                    while (Position != Length)
                    {
                        scanPoints.Add(new ScanPnt(reader));
                        Position += ScanPntSize;

                        if (scanHdr.Time != 0)
                        {
                            scanTimes.Add(new ScanTime(reader));
                            Position += ScanTimeSize;
                        }

                        if (scanHdr.Color != 0)
                        {
                            scanColors.Add(new ScanColor(reader));
                            Position += ScanColorSize;
                        }
                    }
                        
                    reader.Close();
                }

                Console.WriteLine(DateTime.Now + " End read " + file_name);
                return scanPoints.Count;
            }
            catch
            {
                return -3;
            }
        }

        // Запись нового файла
        public Int32 saveScanPnt(string file_name)
        {
            if (scanHdr.HdrSize == 0) return -1;
            if (scanPoints.Count == 0) return -2;
            if (scanHdr.Time > 0 && scanTimes.Count == 0) return -3;
            if (scanHdr.Color > 0 && scanColors.Count == 0) return -4;
            if (scanHdr.Time > 0 && scanTimes.Count != scanPoints.Count) return -5;
            if (scanHdr.Color > 0 && scanColors.Count != scanPoints.Count) return -6;

            Console.WriteLine(DateTime.Now + " Start write " + file_name);
            using (FileStream fileStream = new FileStream(file_name, FileMode.Create, FileAccess.Write, FileShare.ReadWrite))
            {
                using (BinaryWriter writer = new BinaryWriter(fileStream, Encoding.Default))
                {
                    scanHdr.setPntCnt(scanPoints.Count);
                    
                    writer.Write(scanHdr.getBytesArray());

                    for (int i = 0; i < scanPoints.Count; i++)
                    {
                        writer.Write(scanPoints[i].getBytesArray());

                        if (scanHdr.Time != 0)
                        {
                            writer.Write(scanTimes[i].getBytesArray());
                        }

                        if (scanHdr.Color != 0)
                        {
                            writer.Write(scanColors[i].getBytesArray());
                        }
                    }

                    writer.Close();
                }

                fileStream.Close();
            }

            Console.WriteLine(DateTime.Now + " End write " + file_name);
            return 1;
        }

        // Мусорная функция для возврата точки
        public Int32 getScanPnt(int index, ref ScanPnt scanPnt) 
        {
            if (scanPoints.Count == 0) return -1;

            if (index < 0) index = 0;
            if (index >= scanPoints.Count) index = scanPoints.Count - 1;

            scanPnt = scanPoints[index];

            return 1;
        }

        public Int32 classifyDangerPoint(double maxDistance, byte fromClass, byte toClass)
        {
            if (scanHdr.HdrSize == 0) return -1;
            if (scanPoints.Count == 0) return -2;
            if (scanTimes.Count == 0) return -3;
            if (scanHdr.Time > 0 && scanTimes.Count == 0) return -4;
            if (scanHdr.Color > 0 && scanColors.Count == 0) return -5;
            if (scanHdr.Time > 0 && scanTimes.Count != scanPoints.Count) return -6;
            if (scanHdr.Color > 0 && scanColors.Count != scanPoints.Count) return -7;
            if (fromClass == toClass) return -8;
            if (maxDistance == 0) return -9;

            maxDistance = Math.Abs(maxDistance);



            return 1;
        }

        // Увеличение плотности
        // maxDistance - 3D-расстояние между двумя соседними точками в одной линии сканирования
        // maxAngle - угол между двумя соседними точками в одной линии сканирования
        // distanceAngle - 
        // pCount - количество точек, необходимых для добавления между двумя соседними точками в одной линии сканирования
        // pCls - номер класса для новых точек
        public Int32 increaseDensity(double maxDistance, double maxAngle, double distanceAngle, double timeDifference, byte pCount, ushort pCls, bool testMode, string ignoreClasses)
        {
            if (scanHdr.HdrSize == 0) return -1;
            if (scanPoints.Count == 0) return -2;
            if (scanTimes.Count == 0) return -3;
            if (scanHdr.Time > 0 && scanTimes.Count == 0) return -4;
            if (scanHdr.Color > 0 && scanColors.Count == 0) return -5;
            if (scanHdr.Time > 0 && scanTimes.Count != scanPoints.Count) return -6;
            if (scanHdr.Color > 0 && scanColors.Count != scanPoints.Count) return -7;

            byte[] ignore = new byte[256];

            for (Int32 i = 0; i < ignore.Length; i++)
            {
                ignore[i] = 0;
            }

            if (ignoreClasses.Length > 0)
            {
                string[] numbers = Regex.Split(ignoreClasses, @"\D+");
                foreach (string value in numbers)
                {
                    if (!string.IsNullOrEmpty(value))
                    {
                        byte i = byte.Parse(value);
                        ignore[i] = 1;
                        Console.WriteLine(DateTime.Now + " Ignore class: {0}", i);
                    }
                }
            }

            TerraScan_Math math = new TerraScan_Math();

            // На всякий случай абсолютим полученные значения
            distanceAngle = Math.Abs(distanceAngle);
            maxDistance = Math.Abs(maxDistance);
            maxAngle = Math.Abs(maxAngle);

            // Возводим в квадрат полученные значения и переводи в целочисленные значения для ускорения расчетов
            Int64 QmaxDistance = math.DblToInt32(maxDistance * maxDistance * scanHdr.Units * scanHdr.Units);
            Int64 QdistanceAngle = math.DblToInt32(distanceAngle * distanceAngle * scanHdr.Units * scanHdr.Units);

            Int32 partsCount = pCount + 1;

            // Максимальный угол переводим в радианы и вычитаем его из PI/2
            // Т.е. направляющий косинус у нас идет от начала вектора, то нам нужен обратный угол
            // Например, если у нас максимальный угол = 60 градусов, то реально нужно брать 30 и считать его как минимальный угол
            double radAngle = Math.PI / 2 - math.DegToRad(maxAngle);

            // Массивы для хранения новых точек
            List<ScanPnt> newPoints = new List<ScanPnt>();
            List<ScanTime> newTimes = new List<ScanTime>();
            List<ScanColor> newColors = new List<ScanColor>();

            // Сортируем имеющиеся точки по увеличению времени
            Console.WriteLine(DateTime.Now + " Sort by time stamp - START ");
            QuicksortByTime(0, scanPoints.Count - 1);
            Console.WriteLine(DateTime.Now + " Sort by time stamp - END ");

            // Сортируем имеющиеся точки с одинаковым временем по расстоянию от точки с предыдущим временем
            Console.WriteLine(DateTime.Now + " Sort points with same times - START ");
            SortWithSameTime();
            Console.WriteLine(DateTime.Now + " Sort points with same times - END ");

            // Проводим уплотнение
            for (Int32 i = 0; i < scanPoints.Count - 1; i++)
            {
                if (ignore[scanPoints[i].Code] == 1 || ignore[scanPoints[i + 1].Code] == 1) continue;

                if (scanPoints[i].Line != scanPoints[i + 1].Line) continue;

                if (Math.Abs(scanTimes[i].getDouble() - scanTimes[i + 1].getDouble()) > timeDifference) continue;

                // Проверяем, что квадрат расстояния между текущими точками меньше или равен квадрату максимального расстояния между точками
                Int64 QnowDistance = math.QDistance3(scanPoints[i].Pnt, scanPoints[i + 1].Pnt);

                if (QnowDistance < 0)
                {
                    //Console.WriteLine("QnowDistance = " + QnowDistance.ToString());
                    //Console.WriteLine(scanPoints[i].Pnt.x + " " + scanPoints[i].Pnt.y + " " + scanPoints[i].Pnt.z + " " + scanPoints[i].Line + " " + scanTimes[i].getDouble());
                    //Console.WriteLine(scanPoints[i + 1].Pnt.x + " " + scanPoints[i + 1].Pnt.y + " " + scanPoints[i + 1].Pnt.z + " " + scanPoints[i + 1].Line + " " + scanTimes[i + 1].getDouble());
                    continue;
                }

                if (QnowDistance > QmaxDistance)
                {
                    // Помечаем точки-остановки по расстоянию классом 110 в тестовом режиме
                    if (testMode)
                    {
                        ScanPnt reclass_1 = new ScanPnt(scanPoints[i]);
                        reclass_1.Code = 110;
                        scanPoints[i] = new ScanPnt(reclass_1);

                        ScanPnt reclass_2 = new ScanPnt(scanPoints[i + 1]);
                        reclass_2.Code = 110;
                        scanPoints[i + 1] = new ScanPnt(reclass_2);
                    }

                    continue;
                }

                // Угол должен быть больше заданного или же меньше, но и с меньшим расстоянием между точками
                double Angle = Math.Abs(Math.Acos(math.DirectionCosines(scanPoints[i].Pnt, scanPoints[i + 1].Pnt).z));
                if (Angle < radAngle && QnowDistance > QdistanceAngle)
                {
                    // Помечаем точки-остановки классом 111 в тестовом режиме
                    if (testMode)
                    {
                        ScanPnt reclass_1 = new ScanPnt(scanPoints[i]);
                        reclass_1.Code = 111;
                        reclass_1.Line = (ushort)math.RadToDeg(Angle);
                        scanPoints[i] = new ScanPnt(reclass_1);

                        ScanPnt reclass_2 = new ScanPnt(scanPoints[i + 1]);
                        reclass_2.Code = 111;
                        reclass_2.Line = (ushort)math.RadToDeg(Angle);
                        scanPoints[i + 1] = new ScanPnt(reclass_2);
                    }

                    continue;
                }

                // whileCount - просто счетчик
                // nowDistance - реальное расстояние, между двумя соседними точками
                // deltaDistance - сдвиг каждой новой точки, в дальнейшем домножается на количество сгенерированных точек
                // deltaTime - сдвиг по времени для каждой новой точки, в дальнейшем домножается на количество сгенерированных точек
                Int32 whileCount = 1;
                double nowDistance = Math.Sqrt(QnowDistance);
                double deltaDistance = nowDistance / partsCount;
                double deltaTime = Math.Abs(scanTimes[i].getDouble() - scanTimes[i + 1].getDouble()) / partsCount;

                while (whileCount < partsCount)
                {
                    double time = scanTimes[i].getDouble() + deltaTime * whileCount;
                    ScanPnt newScanPnt = new ScanPnt(scanPoints[i]);
                    ScanTime newScanTime = new ScanTime(time);

                    if (pCls < 256) newScanPnt.setCode((byte)pCls);

                    math.Move3dL(ref newScanPnt.Pnt, scanPoints[i].Pnt, scanPoints[i + 1].Pnt, deltaDistance * whileCount, nowDistance);

                    newPoints.Add(newScanPnt);
                    newTimes.Add(newScanTime);

                    if (scanHdr.Color > 0)
                    {
                        newColors.Add(scanColors[i]);
                    }

                    whileCount++;
                }
            }

            // Копируем новые точки в старые точки
            for (Int32 i = 0; i < newPoints.Count; i++)
            {
                scanPoints.Add(newPoints[i]);
                scanTimes.Add(newTimes[i]);

                if (scanHdr.Color > 0)
                {
                    scanColors.Add(newColors[i]);
                }
            }

            Int32 addCount = newPoints.Count;

            newColors.Clear();
            newTimes.Clear();
            newPoints.Clear();

            scanHdr.setPntCnt(scanPoints.Count);

            return addCount;
        }



        public Int32 getPointsCount() {
            return scanPoints.Count;
        }

        public void Clear()
        {
            scanHdr = new ScanHdr();
            scanTimes = new List<ScanTime>();
            scanColors = new List<ScanColor>();
            scanPoints = new List<ScanPnt>();
        }

        // Сортировка точек с одинаковой отметкой времени
        // 29.10.2018 - многократное ускорение за счет того, что теперь нам нужно только зафиксировать участок точек с одинаковым временем
        // Далее вместо выноса точек в отдельные массивы, их сортировки и подменой в старых используется просто QSORT основных массивов
        public void SortWithSameTime()
        {
            Int32 i = 0;
            TerraScan_Math math = new TerraScan_Math();

            while (i < scanPoints.Count() - 1)
            {
                if (scanTimes[i].time == scanTimes[i + 1].time && i != 0)
                {
                    // Контрольной точкой для рассчета расстояний будет предыдущая точка списка
                    ScanPnt checkPnt = new ScanPnt(scanPoints[i - 1]);

                    Int32 j = 0;
                    for (j = i; j < scanPoints.Count; j++)
                    {
                        if (scanTimes[i].time != scanTimes[j].time)
                        {
                             break;
                        }
                    }

                    QuickSortByDistance(i, j - 1, ref checkPnt);

                    // Присваиваем i == j - 1, а дальше он еще раз увеличится на 1.
                    // Делаем это потому что после break у нас j будет равна первой точке с другим временем
                    i = j - 1;
                }

                i++;
            }
        }

        private void QuickSortByDistance(int left, int right, ref ScanPnt checkPnt)
        {
            int i = left, j = right;
            TerraScan_Math math = new TerraScan_Math();

            ScanPnt pointPivot = scanPoints[(left + right) / 2];
            Int64 distPivot = math.QDistance2(checkPnt.Pnt, pointPivot.Pnt);

            while (i <= j)
            {
                while (math.QDistance2(scanPoints[i].Pnt, checkPnt.Pnt).CompareTo(distPivot) < 0)
                {
                    i++;
                }

                while (math.QDistance2(scanPoints[j].Pnt, checkPnt.Pnt).CompareTo(distPivot) > 0)
                {
                    j--;
                }

                if (i <= j)
                {
                    // Swap
                    ScanPnt tempPoint = scanPoints[i];
                    ScanTime tempTime = scanTimes[i];

                    scanPoints[i] = new ScanPnt(scanPoints[j]);
                    scanTimes[i] = new ScanTime(scanTimes[j]);

                    scanPoints[j] = new ScanPnt(tempPoint);
                    scanTimes[j] = new ScanTime(tempTime);

                    if (scanColors.Count > 0)
                    {
                        ScanColor tempColor = scanColors[i];
                        scanColors[i] = new ScanColor(scanColors[j]);
                        scanColors[j] = new ScanColor(tempColor);
                    }

                    i++;
                    j--;
                }
            }

            // Recursive calls
            if (left < j)
            {
                QuickSortByDistance(left, j, ref checkPnt);
            }

            if (i < right)
            {
                QuickSortByDistance(i, right, ref checkPnt);
            }
        }


        // left = 0
        // right = list.count - 1
        public void QuicksortByTime(int left, int right)
        {
            int i = left, j = right;
            ScanTime timePivot      = scanTimes[(left + right) / 2];

            while (i <= j)
            {
                while (scanTimes[i].time.CompareTo(timePivot.time) < 0)
                {
                    i++;
                }

                while (scanTimes[j].time.CompareTo(timePivot.time) > 0)
                {
                    j--;
                }

                if (i <= j)
                {
                    // Swap
                    ScanPnt tempPoint = scanPoints[i];
                    ScanTime tempTime = scanTimes[i];

                    scanPoints[i] = new ScanPnt(scanPoints[j]);
                    scanTimes[i] = new ScanTime(scanTimes[j]);

                    scanPoints[j] = new ScanPnt(tempPoint);
                    scanTimes[j] = new ScanTime(tempTime);

                    if (scanColors.Count > 0)
                    {
                        ScanColor tempColor = scanColors[i];
                        scanColors[i] = new ScanColor(scanColors[j]);
                        scanColors[j] = new ScanColor(tempColor);
                    }

                    i++;
                    j--;
                }
            }

            // Recursive calls
            if (left < j)
            {
                QuicksortByTime(left, j);
            }

            if (i < right)
            {
                QuicksortByTime(i, right);
            }
        }
    }
}
