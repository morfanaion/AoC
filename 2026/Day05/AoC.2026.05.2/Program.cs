
using AoC._2026._05._2;
using System.Collections;

List<IButton> buttons = new List<IButton>();
foreach (string buttonDefinition in File.ReadAllText("input.txt").Split(' '))
{
    switch (buttonDefinition[1])
    {
        case '*':
            buttons.Add(new MultiplierButton(int.Parse(buttonDefinition.Substring(2, buttonDefinition.Length - 3))));
            break;
        case '/':
            buttons.Add(new DividerButton(int.Parse(buttonDefinition.Substring(2, buttonDefinition.Length - 3))));
            break;
        case 'o':
            buttons.Add(new OctalButton());
            break;
        case 'b':
            buttons.Add(new BackspaceButton());
            break;
        case '0': 
        case '1': 
        case '2': 
        case '3': 
        case '4': 
        case '5': 
        case '6': 
        case '7': 
        case '8': 
        case '9': 
            string strippedButtonDefinition = buttonDefinition.Substring(1, buttonDefinition.Length - 2);
            if (strippedButtonDefinition.Contains("->"))
            {
                string[] parts = strippedButtonDefinition.Split("->");
                buttons.Add(new ReplacementButton(int.Parse(parts[0]), int.Parse(parts[1])));
            }
            else
            {
                buttons.Add(new AppendButton(int.Parse(strippedButtonDefinition)));
            }
            break;

    }
}

HashSet<int> result = new HashSet<int> { 0 };
Queue<int> numbersToTry = new Queue<int>();
numbersToTry.Enqueue(0);
while(numbersToTry.Count > 0)
{
    int numberToTry = numbersToTry.Dequeue();
    foreach (IButton button in buttons)
    {
        int pressReult = button.Press(numberToTry);
        if (result.Add(pressReult))
        {
            numbersToTry.Enqueue(pressReult);
        }
    }
}
Console.WriteLine("Found " + result.Count + " unique numbers.");
Console.WriteLine(result.Sum());