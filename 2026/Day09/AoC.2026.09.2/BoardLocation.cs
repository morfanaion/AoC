namespace AoC._2026._09._2
{
    internal class BoardLocation
    {
        public static BoardLocation[][] TheBoard = [];

        private const char BottomRightCorner = 'F';
        private const char BottomLeftCorner = '7';
        private const char TopLeftCorner = 'J';
        private const char TopRightCorner = 'L';
        private const char TopBottomStraight = '|';
        private const char LeftRightStraight = '-';
        private const char Damaged = '.';
        private const char Blocked = '#';

        public BoardLocation(char c, int x, int y)
        {
            X = x;
            Y = y;
            Character = c;
            AvailableConnections = c switch
            {
                BottomRightCorner => ConnectionDirection.BottomRight,
                BottomLeftCorner => ConnectionDirection.BottomLeft,
                TopLeftCorner => ConnectionDirection.TopLeft,
                TopRightCorner => ConnectionDirection.TopRight,
                TopBottomStraight => ConnectionDirection.TopBottom,
                LeftRightStraight => ConnectionDirection.LeftRight,
                Damaged => ConnectionDirection.All,
                Blocked => ConnectionDirection.None,
                _ => throw new InvalidDataException($"{c} not allowed")
            };
            RequiredConnections = ConnectionDirection.None;
        }

        public int X { get; }
        public int Y { get; }
        public char Character { get; set; }
        public bool Set => Character != Damaged;
        public bool IsBlocked => Character == Blocked;
        public bool IsTrace => Set && !IsBlocked;

        private int LocationFactor => X * 1000 + Y + 1;

        public long PrintCost => Character switch
        {
            BottomLeftCorner => 7,
            BottomRightCorner => 5,
            TopLeftCorner => 13,
            TopRightCorner => 11,
            TopBottomStraight => 2,
            LeftRightStraight => 3,
            Blocked => 0,
            Damaged => 0,
            _ => throw new InvalidDataException()
        } * LocationFactor;

        public ConnectionDirection AvailableConnections { get; set; }
        public ConnectionDirection RequiredConnections { get; set; }

        public void AddRequired(ConnectionDirection direction)
        {
            if (IsBlocked)
            {
                return;
            }

            RequiredConnections |= direction;
            UpdateCharacterFromConnections(RequiredConnections, keepCurrentOnUnknown: true);

            if (Set)
            {
                AvailableConnections = RequiredConnections;
            }
        }

        public void RemoveAvailable(ConnectionDirection direction)
        {
            ConnectionDirection next = AvailableConnections & ~direction;
            if (next != AvailableConnections)
            {
                AvailableConnections = next;
                UpdateCharacterFromConnections(AvailableConnections, keepCurrentOnUnknown: true);
            }

            if (Set)
            {
                RequiredConnections = AvailableConnections;
            }
        }

        public void AddAvailable(ConnectionDirection direction)
        {
            if (IsBlocked)
            {
                return;
            }

            AvailableConnections |= direction;
            UpdateCharacterFromConnections(
                AvailableConnections,
                keepCurrentOnUnknown: false);

            if (Set)
            {
                RequiredConnections = AvailableConnections;
            }
        }

        private void UpdateCharacterFromConnections(ConnectionDirection connections, bool keepCurrentOnUnknown)
        {
            char next = connections switch
            {
                ConnectionDirection.TopLeft => TopLeftCorner,
                ConnectionDirection.TopRight => TopRightCorner,
                ConnectionDirection.BottomLeft => BottomLeftCorner,
                ConnectionDirection.BottomRight => BottomRightCorner,
                ConnectionDirection.TopBottom => TopBottomStraight,
                ConnectionDirection.LeftRight => LeftRightStraight,
                _ => keepCurrentOnUnknown
                    ? Character
                    : (Character == Blocked ? Blocked : Damaged)
            };

            Character = next;
        }
    }
}
