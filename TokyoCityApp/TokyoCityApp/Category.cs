using System.IO;

namespace TokyoCityApp.Models
{
    public struct Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public void Write(BinaryWriter writer)
        {
            writer.Write(Id);
            writer.Write(Name);
            writer.Write(Description);
        }

        public static Category Read(BinaryReader reader)
        {
            return new Category
            {
                Id = reader.ReadInt32(),
                Name = reader.ReadString(),
                Description = reader.ReadString()
            };
        }
    }
}