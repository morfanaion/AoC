
using AoC._2026._05._1;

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

List<int> result = new List<int>();
foreach(IButton? button1 in buttons)
{
    foreach (IButton? button2 in buttons.Append(null))
    {
        if(button2 == null)
        {
            result.Add(button1.Press(0));
            continue;
        }
        foreach (IButton? button3 in buttons.Append(null))
        {
            if(button3 == null)
            {
                result.Add(button2.Press(button1.Press(0)));
                continue;
            }
            result.Add(button3.Press(button2.Press(button1.Press(0))));
        }
    }
}
Console.WriteLine(result.Distinct().Sum());