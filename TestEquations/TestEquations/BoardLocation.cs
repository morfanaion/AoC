namespace TestEquations
{
    internal class BoardLocation
    {
        public static BoardLocation[][] TheBoard = new BoardLocation[0][];
        public int PrintCost
        {
            get
            {
                return Character switch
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
            }
        }

        private int LocationFactor => X * 1000 + Y + 1;
        const char BottomRightCorner = 'F';
        const char BottomLeftCorner = '7';
        const char TopLeftCorner = 'J';
        const char TopRightCorner = 'L';
        const char TopBottomStraight = '|';
        const char LeftRightStraight = '-';
        const char Damaged = '.';
        const char Blocked = '#';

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
        public bool Set => Character != Damaged;
        public char Character { get; set; }

        public void AddRequired(ConnectionDirection direction)
        {
            RequiredConnections |= direction;
            Character = RequiredConnections switch
            {
                ConnectionDirection.TopLeft => TopLeftCorner,
                ConnectionDirection.TopRight => TopRightCorner,
                ConnectionDirection.BottomLeft => BottomLeftCorner,
                ConnectionDirection.BottomRight => BottomRightCorner,
                ConnectionDirection.TopBottom => TopBottomStraight,
                ConnectionDirection.LeftRight => LeftRightStraight,
                _ => Character
            };
            if(Set)
            {
                AvailableConnections = RequiredConnections;
            }
        }

        public void RemoveAvailable(ConnectionDirection direction)
        {
            if ((AvailableConnections & direction) == direction)
            {
                AvailableConnections ^= direction;
                Character = AvailableConnections switch
                {
                    ConnectionDirection.TopLeft => TopLeftCorner,
                    ConnectionDirection.TopRight => TopRightCorner,
                    ConnectionDirection.BottomLeft => BottomLeftCorner,
                    ConnectionDirection.BottomRight => BottomRightCorner,
                    ConnectionDirection.TopBottom => TopBottomStraight,
                    ConnectionDirection.LeftRight => LeftRightStraight,
                    _ => Character
                };
            }
            if(Set)
            {
                RequiredConnections = AvailableConnections;
            }
        }

        public void AddAvailable(ConnectionDirection direction)
        {
            AvailableConnections |= direction;
            Character = AvailableConnections switch
            {
                ConnectionDirection.TopLeft => TopLeftCorner,
                ConnectionDirection.TopRight => TopRightCorner,
                ConnectionDirection.BottomLeft => BottomLeftCorner,
                ConnectionDirection.BottomRight => BottomRightCorner,
                ConnectionDirection.TopBottom => TopBottomStraight,
                ConnectionDirection.LeftRight => LeftRightStraight,
                _ => Character == Blocked ? Blocked : Damaged
            };

            if (Set)
            {
                RequiredConnections = AvailableConnections;
            }
        }

        public BoardLocation? End1 { get; set; }
        public BoardLocation? End2 { get; set; }

        public ConnectionDirection AvailableConnections { get; set; }
        public ConnectionDirection RequiredConnections
        {
            get;
            set
            {
                field = value;
                switch(field)
                {
                    case ConnectionDirection.Top:
                    case ConnectionDirection.Bottom:
                    case ConnectionDirection.Left:
                    case ConnectionDirection.Right:
                        Connect(GetNeighbour(field), true);
                        // first connection, check other. If it points to me in End1, set it to End 2 and vice versa. If it doesn't know me, set it to End1
                        break;
                    case ConnectionDirection.TopRight:
                    case ConnectionDirection.TopLeft:
                    case ConnectionDirection.BottomRight:
                    case ConnectionDirection.BottomLeft:
                    case ConnectionDirection.TopBottom:
                    case ConnectionDirection.LeftRight:
                        Connect(GetNeighbour(GetFirstDirection(field)), true);
                        Connect(GetNeighbour(GetSecondDirection(field)), false);
                        // now one of my ends should already be set, identify which and look to set the other. This time, if the one I need to set is the exact same one as the other I need to set it to, loop through them to the end and swap End1 and End2 for each of them
                        break;
                }
                // here I want to set End1 and or End2
            }
        }

        private ConnectionDirection GetFirstDirection(ConnectionDirection connectionDirection)
        {
            if ((connectionDirection & ConnectionDirection.Top) == ConnectionDirection.Top)
            {
                return ConnectionDirection.Top;
            }
            if ((connectionDirection & ConnectionDirection.Right) == ConnectionDirection.Right)
            {
                return ConnectionDirection.Right;
            }
            if ((connectionDirection & ConnectionDirection.Bottom) == ConnectionDirection.Bottom)
            {
                return ConnectionDirection.Bottom;
            }
            if ((connectionDirection & ConnectionDirection.Left) == ConnectionDirection.Left)
            {
                return ConnectionDirection.Left;
            }

            return ConnectionDirection.None;
        }

        private ConnectionDirection GetSecondDirection(ConnectionDirection connectionDirection)
        {
            if ((connectionDirection & ConnectionDirection.Top) == ConnectionDirection.Top)
            {
                if ((connectionDirection & ConnectionDirection.Right) == ConnectionDirection.Right)
                {
                    return ConnectionDirection.Right;
                }
                if ((connectionDirection & ConnectionDirection.Bottom) == ConnectionDirection.Bottom)
                {
                    return ConnectionDirection.Bottom;
                }
                if ((connectionDirection & ConnectionDirection.Left) == ConnectionDirection.Left)
                {
                    return ConnectionDirection.Left;
                }
                return ConnectionDirection.None;
            }
            if ((connectionDirection & ConnectionDirection.Right) == ConnectionDirection.Right)
            {
                if ((connectionDirection & ConnectionDirection.Bottom) == ConnectionDirection.Bottom)
                {
                    return ConnectionDirection.Bottom;
                }
                if ((connectionDirection & ConnectionDirection.Left) == ConnectionDirection.Left)
                {
                    return ConnectionDirection.Left;
                }
                return ConnectionDirection.None;
            }
            if ((connectionDirection & ConnectionDirection.Bottom) == ConnectionDirection.Bottom)
            {
                if ((connectionDirection & ConnectionDirection.Left) == ConnectionDirection.Left)
                {
                    return ConnectionDirection.Left;
                }
                return ConnectionDirection.None;
            }

            return ConnectionDirection.None;
        }

        private BoardLocation? GetNeighbour(ConnectionDirection direction)
        {
            switch (direction)
            {
                case ConnectionDirection.Top:
                    {
                        if (Y > 0)
                        {
                            return TheBoard[Y - 1][X];
                        }
                        break;
                    }
                case ConnectionDirection.Right:
                    {
                        if (X < TheBoard[Y].Length - 1)
                        {
                            return TheBoard[Y][X + 1];
                        }
                        break;
                    }
                case ConnectionDirection.Bottom:
                    {
                        if (Y < TheBoard.Length - 1)
                        {
                            return TheBoard[Y + 1][X];
                        }
                        break;
                    }
                case ConnectionDirection.Left:
                    {
                        if (X > 0)
                        {
                            return TheBoard[Y][X - 1];
                        }
                        break;
                    }
            }

            return null;
        }

        private void Connect(BoardLocation other, bool first)
        {
            if (other.End1 == this)
            {
                if(End2 is not null)
                {
                    End1 = other;
                    BoardLocation? current = this;
                    while(current.End1 is not null && current.End1 != this)
                    {
                        current = current.End1;
                        (current.End1, current.End2) = (current.End2, current.End1);
                    }
                }
                else
                {
                    End2 = other;
                }
            }
            else if (other.End2 == this)
            {
                if (End1 is not null)
                {
                    End2 = other;
                    BoardLocation? current = this;
                    while (current.End2 is not null && current.End2 != this)
                    {
                        current = current.End2;
                        (current.End1, current.End2) = (current.End2, current.End1);
                    }
                }
                else
                {
                    End1 = other;
                }
            }
            else
            {
                if(End1 is null)
                {
                    End1 = other;
                }
                else
                {
                    End2 = other;
                }
            }
        }
    }
}
