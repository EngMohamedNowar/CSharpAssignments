namespace TicketingSystem.Models
{
    public struct Seat
    {
        public char Row { get; set; }
        public int Number { get; set; }

        public Seat(char row, int number)
        {
            Row = row;
            Number = number;
        }

        public override string ToString()
        {
            return $"{Row}{Number}";
        }
    }
}
public struct Seat
{
    public char Row { get; set; }
    public int Number { get; set; }

    public Seat(char row, int number)
    {
        Row = row;
        Number = number;
    }

    public override string ToString()
    {
        return $"{Row}{Number}";
    }
}