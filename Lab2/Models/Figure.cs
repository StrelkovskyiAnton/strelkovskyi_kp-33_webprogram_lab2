using System.ComponentModel.DataAnnotations;

namespace Lab2.Models
{
    public class Figure
    {
        public int Id { get; set; }
        public string Shape { get; set; }
        public float? XCoordinate { get; set; }
        public float? YCoordinate { get; set; }
        public string Color { get; set; }
		public float Height { get; set; }
		public float Width { get; set; }
    }
}
