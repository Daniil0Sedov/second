using System.IO;

namespace TokyoCityApp.Models
{
    public struct Order
    {
        public int Id { get; set; }
        public int DishId { get; set; }
        public int Quantity { get; set; }
        public DateTime OrderDate { get; set; }
        public string CustomerName { get; set; }

        public void Write(BinaryWriter writer)
        {
            writer.Write(Id);
            writer.Write(DishId);
            writer.Write(Quantity);
            writer.Write(OrderDate.Ticks);
            writer.Write(CustomerName);
        }

        public static Order Read(BinaryReader reader)
        {
            return new Order
            {
                Id = reader.ReadInt32(),
                DishId = reader.ReadInt32(),
                Quantity = reader.ReadInt32(),
                OrderDate = new DateTime(reader.ReadInt64()),
                CustomerName = reader.ReadString()
            };
        }
    }
}