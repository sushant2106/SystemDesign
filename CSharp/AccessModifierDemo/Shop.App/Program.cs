Console.WriteLine("Hello, World!");


// var s=new SeasonalDiscount();
// s.Test();


// FestivalDiscount festival = new();
// festival.Test();

decimal subtotal = 49.99m;
decimal tax = subtotal * CheckoutConfig.TaxRate;
Console.WriteLine($"Tax: {tax:C}");
Console.WriteLine($"Currency: {CheckoutConfig.DefaultCurrencyCode}");