using System;

class Matrix
{
    public int rows, cols;
    public int[,] data = new int[100, 100];

    public void Input()
    {
        Console.Write("Введите размер матрицы (строки столбцы): ");
        string[] size = Console.ReadLine().Split();
        rows = int.Parse(size[0]);
        cols = int.Parse(size[1]);

        Console.WriteLine("Введите элементы матрицы:");
        for (int i = 0; i < rows; i++)
        {
            string[] line = Console.ReadLine().Split();
            for (int j = 0; j < cols; j++)
            {
                data[i, j] = int.Parse(line[j]);
            }
        }
    }

    public void Print()
    {
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                Console.Write(data[i, j] + " ");
            }
            Console.WriteLine();
        }
    }

    public Matrix Add(Matrix other)
    {
        Matrix result = new Matrix();
        result.rows = rows;
        result.cols = cols;

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                result.data[i, j] = data[i, j] + other.data[i, j];
            }
        }
        return result;
    }

    public Matrix Subtract(Matrix other)
    {
        Matrix result = new Matrix();
        result.rows = rows;
        result.cols = cols;

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                result.data[i, j] = data[i, j] - other.data[i, j];
            }
        }
        return result;
    }

    public Matrix Multiply(Matrix other)
    {
        Matrix result = new Matrix();
        result.rows = rows;
        result.cols = other.cols;

        for (int i = 0; i < result.rows; i++)
        {
            for (int j = 0; j < result.cols; j++)
            {
                result.data[i, j] = 0;
                for (int k = 0; k < cols; k++)
                {
                    result.data[i, j] += data[i, k] * other.data[k, j];
                }
            }
        }
        return result;
    }

    public int Determinant()
    {
        if (rows != cols)
        {
            Console.WriteLine("Матрица не квадратная");
            return 0;
        }

        if (rows == 1)
        {
            return data[0, 0];
        }
        else if (rows == 2)
        {
            return data[0, 0] * data[1, 1] - data[0, 1] * data[1, 0];
        }
        else if (rows == 3)
        {
            return data[0, 0] * (data[1, 1] * data[2, 2] - data[1, 2] * data[2, 1])
                 - data[0, 1] * (data[1, 0] * data[2, 2] - data[1, 2] * data[2, 0])
                 + data[0, 2] * (data[1, 0] * data[2, 1] - data[1, 1] * data[2, 0]);
        }
        else
        {
            Console.WriteLine("Определитель только до 3x3");
            return 0;
        }
    }
}

class Program
{
    static void Main()
    {
        Matrix A = new Matrix();
        Matrix B = new Matrix();
        Matrix C;

        Console.WriteLine("Первая матрица:");
        A.Input();

        Console.WriteLine("Вторая матрица:");
        B.Input();

        Console.WriteLine("Выберите действие:");
        Console.WriteLine("1 - Сложение");
        Console.WriteLine("2 - Вычитание");
        Console.WriteLine("3 - Умножение");
        Console.WriteLine("4 - Определитель первой матрицы");

        int choice = int.Parse(Console.ReadLine());

        if (choice == 1)
        {
            if (A.rows == B.rows && A.cols == B.cols)
            {
                C = A.Add(B);
                C.Print();
            }
            else
            {
                Console.WriteLine("Размеры не совпадают");
            }
        }
        else if (choice == 2)
        {
            if (A.rows == B.rows && A.cols == B.cols)
            {
                C = A.Subtract(B);
                C.Print();
            }
            else
            {
                Console.WriteLine("Размеры не совпадают");
            }
        }
        else if (choice == 3)
        {
            if (A.cols == B.rows)
            {
                C = A.Multiply(B);
                C.Print();
            }
            else
            {
                Console.WriteLine("Нельзя умножить");
            }
        }
        else if (choice == 4)
        {
            Console.WriteLine("Определитель = " + A.Determinant());
        }
        else
        {
            Console.WriteLine("Ошибка");
        }
    }
}