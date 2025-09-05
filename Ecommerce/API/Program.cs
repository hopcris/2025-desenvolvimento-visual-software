using API.Models;

Console.Clear();
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

List<Product> produtos = new List<Product>
    {
        new Product { Nome = "Mouse Gamer", Quantidade = 10, Preco = 99.90 },
        new Product { Nome = "Teclado Mecânico", Quantidade = 5, Preco = 199.90 },
        new Product { Nome = "Monitor 24\"", Quantidade = 8, Preco = 899.00 },
        new Product { Nome = "Cadeira Gamer", Quantidade = 3, Preco = 1200.00 },
        new Product { Nome = "Headset", Quantidade = 12, Preco = 149.99 }
    };

//Funcionalidades
//Requisições
// - Endereço/URL
// - Método HTTP
app.MapGet("/", () => "API de produtos");

app.MapGet("/api/produtos/listar", () =>
{
    return produtos;
});

app.MapPost("/api/produto/cadastrar", () =>
{
    Product produto = new Product();
    produto.Nome = "Mouse";
    produto.Quantidade = 18;
    produto.Preco = 100.25;
    produtos.Add(produto);
});

app.Run();

