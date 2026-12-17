//24
Console.Write("Enter a number:");
bool ValidNum = int.TryParse(Console.ReadLine(), out int num);

string OutPut = "";
if (!ValidNum) OutPut = "Invalid";
else
{
    for (int i = 1; i < 11; i++)
    {
        OutPut += $"{num} * {i} = {num * i}\n";
    }
}

Console.WriteLine(OutPut);

//26

string OutPut26 = "";
for (int i = 1; i < 11; i++)
{
    for (int j = 1; j < 11; j++)
    {
        OutPut26 += $"{j}x{i} = {j * i}";

        if (j < 10)
        {
            OutPut26 += ", ";
        }
        else if (j == 10)
        {
            OutPut26 += "\n";
        }
    }

}

Console.WriteLine(OutPut26);

//25
Console.WriteLine("      1    2    3   4    5    6    7    8    9    10\n" +
    "--------------------------------------------------------------------\n");

string OutPut25 = "";

int res = 0;
int n = 10;

int spaceMax = (n * n).ToString().Length + 1;

for (int i = 1; i <= n; i++) //zoli
{
    if (i == 10) OutPut25 += $"{i} |";
    else OutPut25 += $" {i} |";

    for (int j = 1; j <= n; j++) //dabla
    {
        res = i * j;
        int spaces = spaceMax - res.ToString().Length;

        for (int k = 1; k <= n; k++)
        {
            OutPut25 += " ";
        } 
        OutPut25 += res;
    }
    OutPut25 += "\n";
}

Console.Write($" {OutPut25} ");
