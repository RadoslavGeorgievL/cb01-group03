namespace EntityClasses
{
    public class Products
    {
        private int _id;
        private string model;
        private string brand;
        private int price;
        private string des;
        private int weight;
        private int hight;
        private int depth;
        private string category;
        private int stock;
        private int neededstock;

        public Products(int id, string model, string brand, int price, string des, int weight, int hight, int depth, string category, int stock, int neededstock)
        {
            _id = id;
            this.model = model;
            this.brand = brand;
            this.price = price;
            this.des = des;
            this.weight = weight;
            this.hight = hight;
            this.depth = depth;
            this.category = category;
            this.stock = stock;
            this.neededstock = neededstock;
        }

        public int Pid { get { return _id; } }
        public string Model { get { return model; } }
        public string Brand { get { return brand; } }
        public int Price { get { return price; } }
        public string Des { get { return des; } }
        public int Hight { get { return hight; } }
        public int Weight { get { return weight; } }
        public int Depth { get { return depth; } }
        public string Category { get { return category; } }
        public int Stock { get { return stock; } set { stock = value; } }
        public int Neededstock { get { return neededstock; } set { neededstock = value; } }
    }
}
