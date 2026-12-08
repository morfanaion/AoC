string[] input = File.ReadAllLines("input.txt");

string seed = input[0].Substring(6);
long passwordStart = long.Parse(input[1].Substring(16)) + 100000000000000;
long passwordLength = long.Parse(input[2].Substring(17));

long originalSeedLength = seed.Length;

char[] password = new char[passwordLength];
for(long idx = passwordStart - 1; idx < passwordStart + passwordLength - 1; idx++)
{
    long targetIdx = idx;
    while (targetIdx >= originalSeedLength)
    {
        targetIdx = GetPreviousIndex(targetIdx, originalSeedLength);
        
    }
    password[idx - (passwordStart - 1)] = seed[(int)targetIdx];
}
Console.WriteLine(string.Join("", password));

long GetPreviousIndex(long currentIndex, long seedLength)
{
    long stepWherePasswordReachesLength = (long)Math.Ceiling((-1 + Math.Sqrt(1 + 8 * (currentIndex - seedLength + 1))) / 2);
    long previousLength = seedLength + (stepWherePasswordReachesLength - 1) * stepWherePasswordReachesLength / 2;
    return previousLength + 2 * stepWherePasswordReachesLength - 2 - currentIndex;
}