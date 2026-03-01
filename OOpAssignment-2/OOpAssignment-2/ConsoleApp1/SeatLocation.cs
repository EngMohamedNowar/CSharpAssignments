#region Q1 - SeatLocation Struct
struct SeatLocation
{
    public char Row;
    public int Number;

    public SeatLocation(char row, int number)
    {
        Row = row;
        Number = number;
    }

    public override string ToString()
    {
        return $"{Row}-{Number}";
    }
}
#endregion
