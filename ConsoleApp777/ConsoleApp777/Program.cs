int[,] asd = new int[3, 3]
{
    {1, 2, 3 },
    {4, 5, 6 },
    {7, 8, 9 }
};
int a = asd.GetLength(0);
int s = asd.GetLength(1);

int d = asd[0, s - 1];

Console.WriteLine($"Элемент в правом верхнем углу: {d}");



int[,] qwe = new int[3, 3]
{
    {1, 2, 3 },
    {4, 5, 6 },
    {7, 8, 9 }
};
int q = qwe.GetLength(0);
int w = qwe.GetLength(1);

int e = qwe[0, w - 1];

Console.WriteLine($"Элемент в левом нижнем углу: {qwe[q - 1, 0]}");


int[,] iop = new int[3, 3]
{
    {1, 2, 3 },
    {4, 5, 6 },
    {7, 8, 9 }
};
int i = iop.GetLength(0);
int o = iop.GetLength(1);

int p = qwe[0, w - 1];

Console.WriteLine($"Элемент в правом нижнем углу: {iop[i - 1, o - 1]}");



int[,] zxc = new int[3, 3]
{
    {1, 2, 3 },
    {4, 5, 6 },
    {7, 8, 9 }
};
int z = zxc.GetLength(0);
int x = zxc.GetLength(1);

int c = zxc[0, w - 1];

Console.WriteLine($"Элемент в левом нижнем углу: {zxc[ 0, 0]}");


