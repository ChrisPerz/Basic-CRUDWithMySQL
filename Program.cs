using Models;

using var context = new ApplicationDbContext();


//CRUD Operations

// Create
context.Products.Add(new Product { Name = "Sample Product", Price = 19.99M });
context.Products.Add(new Product { Name = "Other Product", Price = 9.99M });
context.SaveChanges();
Console.WriteLine("Product added successfully.");

// Read
var products = context.Products.ToList();
// Console.WriteLine("Products in database:");
// ShowProducts(products);
Console.WriteLine("Displaying a specific product:");
ShowSpecificProduct(products.First());

// Update
var product = context.Products.Find(4);
if (product is null)
{
    Console.WriteLine("Product with ID 4 not found.");
}
else
{
    product.Price = 24.99M;
    context.SaveChanges();
    Console.WriteLine("Product updated successfully.");
    ShowProducts(context.Products.ToList());
}

// Delete
var productToDelete = context.Products.Find(1);
if (productToDelete is null)
{
    Console.WriteLine("Product with ID 1 not found.");
}
else
{
    context.Products.Remove(productToDelete);
    context.SaveChanges();
    Console.WriteLine("Product deleted successfully.");
    ShowProducts(context.Products.ToList());
}

static void ShowProducts(List<Product> products)
{
    foreach (var prod in products)
    {
        Console.WriteLine($"ID: {prod.Id}, Name: {prod.Name}, Price: {prod.Price}");
    }
}

static void ShowSpecificProduct(Product prod)
{
    Console.WriteLine($"The selected product has \n ID: {prod.Id}, Name: {prod.Name}, Price: {prod.Price}");
}