using System.IO;

namespace TokyoCityApp.Models
{
    public struct Dish
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }
        public int CategoryId { get; set; }
        public string Description { get; set; }

        public void Write(BinaryWriter writer)
        {
            writer.Write(Id);
            writer.Write(Name);
            writer.Write(Price);
            writer.Write(CategoryId);
            writer.Write(Description);
        }

        public static Dish Read(BinaryReader reader)
        {
            return new Dish
            {
                Id = reader.ReadInt32(),
                Name = reader.ReadString(),
                Price = reader.ReadDouble(),
                CategoryId = reader.ReadInt32(),
                Description = reader.ReadString()
            };
        }
    }
}