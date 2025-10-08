using System;
using System.Drawing;

namespace InventoryManagementApp
{
    internal class Product
    {
        // Private fields
        private int id;
        private string name;
        private string category;
        private int quantity;
        private decimal price;
        private decimal weight;
        private string description;
        private Image image;

        // Constructor
        public Product(int id, string name, string category, int quantity, decimal price, decimal weight, string description, Image image)
        {
            Id = id;
            Name = name;
            Category = category;
            Quantity = quantity;
            Price = price;
            Weight = weight;
            Description = description;
            Image = image;
        }

        // Properties with validation
        public int Id
        {
            get { return id; }
            set
            {
                if (value > 0)
                    id = value;
                else
                    throw new ArgumentException("ID must be a positive integer.");
            }
        }
                        
        public string Name
        {
            get { return name; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    name = value;
                else
                    throw new ArgumentException("Name cannot be empty.");
            }
        }

        public string Category
        {
            get { return category; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    category = value;
                else
                    throw new ArgumentException("Category cannot be empty.");
            }
        }

        public int Quantity
        {
            get { return quantity; }
            set
            {
                if (value >= 0)
                    quantity = value;
                else
                    throw new ArgumentException("Quantity cannot be negative.");
            }
        }

        public decimal Price
        {
            get { return price; }
            set
            {
                if (value >= 0)
                    price = value;
                else
                    throw new ArgumentException("Price cannot be negative.");
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value >= 0)
                    weight = value;
                else
                    throw new ArgumentException("Weight cannot be negative.");
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                // Description is optional, no validation required
                description = value;
            }
        }

        public Image Image
        {
            get { return image; }
            set
            {
                if (value != null)
                    image = value;
                else
                    throw new ArgumentException("Image cannot be null.");
            }
        }

        // ToString override
        public override string ToString()
        {
            return $"{Id} | {Name} | {Category} | Qty: {Quantity} | Price: ${Price} | Weight: {Weight}kg | {Description}";
        }
    }
}
