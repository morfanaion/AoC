using System.Text;

string[] input = File.ReadAllLines("input.txt");
string seed = input[0].Substring(6);
int passwordStart = int.Parse(input[1].Substring(16));
int passwordLength = int.Parse(input[2].Substring(17));
int originalSeedLength = seed.Length;
int step = 1;
while (seed.Length < passwordStart + passwordLength)
{
    string toAppend = string.Join("", seed.Substring(step - 1, step).Reverse());
    seed = seed + toAppend;
    step++;
}
step--;
Console.WriteLine(step);
int stepWherePasswordReachesLength = (int)((-1 + Math.Sqrt(1 + 8 * (passwordStart + passwordLength - originalSeedLength))) / 2);
Console.WriteLine(stepWherePasswordReachesLength);