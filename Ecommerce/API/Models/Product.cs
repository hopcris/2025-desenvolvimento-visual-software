namespace API.Models;

public class Product
{

    public Product()
    {
        Id = Guid.NewGuid().ToString();
        CriandoEm = DateTime.Now;
    }

    public string Nome { get; set; }
    public string Id { get; set; }
    public int Quantidade { get; set; }
    public double Preco { get; set; }
    public DateTime CriandoEm { get; set; }

}
