using back_BurgerByte.Model;
using back_BurgerByte.Repository;

IEnumerable<Produto> lista = ProdutoRepository.ListarTodos();

foreach(var p in lista)
{
    Console.WriteLine("------------------------------------------------");
    Console.WriteLine($"Nome: {p.Nome}");
}
