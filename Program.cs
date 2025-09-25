// Write a C# Sharp program to find the sum of the right diagonals of a matrix.

Console.Write("Enter the size of square matrix: ");
int.TryParse(Console.ReadLine(), out int rowAndColumnSize);
int[,] matrix = new int[rowAndColumnSize, rowAndColumnSize];

for (int i = 0; i < rowAndColumnSize; i++)
{
    for (int j = 0; j < rowAndColumnSize; j++)
    {
        Console.Write($"Enter the element at position [{i},{j}]: ");
        int.TryParse(Console.ReadLine(), out int element);
        matrix[i, j] = element;
    }
}

Console.WriteLine("The matrix is:");
for (int i = 0; i < rowAndColumnSize; i++)
{
    for (int j = 0; j < rowAndColumnSize; j++)
    {
        Console.Write($"{matrix[i, j]} ");
    }
    Console.WriteLine();
}
Console.WriteLine($"The sum of the right diagonal elements is: {SumOfRightDiagonal(matrix, rowAndColumnSize)}");

static int SumOfRightDiagonal(int[,] matrix, int size)
{
    int sum = 0;
    for (int i = 0; i < size; i++)
    {
        sum += matrix[i, size - 1 - i];
    }
    return sum;
}
