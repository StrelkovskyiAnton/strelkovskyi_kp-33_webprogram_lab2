namespace Lab2.Models
{
    public class Arrow
    {
        public int Id { get; set; }
        public float Thickness { get; set; }
        public string Type { get; set; }
        public float? FirstEndXCoordinate { get; set; }
        public float? FirstEndYCoordinate { get; set; }
        public float? SecondEndXCoordinate { get; set; }
        public float? SecondEndYCoordinate { get; set; }
    }
}
