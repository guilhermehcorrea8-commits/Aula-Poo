using aula_13_05;
using aula_13_05.Models;

// Console.WriteLine("Digite a medidas do triângulo:");
// double triagulo1 = double.Parse(Console.ReadLine()!);
// double triagulo2= double.Parse(Console.ReadLine()!);
// double triagulo3 = double.Parse(Console.ReadLine()!);

// Console.WriteLine("Digite a medidas do 2ºtriângulo:");
// double triagulo4 = double.Parse(Console.ReadLine()!);
// double triagulo5 = double.Parse(Console.ReadLine()!);
// double triagulo6 = double.Parse(Console.ReadLine()!);

// double perimetrox = (triagulo1 + triagulo2 + triagulo3) / 2;
// double perimetroy = (triagulo4 + triagulo5 + triagulo6) / 2;

// Console.WriteLine($"O perímetro do 1º triângulo é: {perimetrox}");
// Console.WriteLine($"O perímetro do 2º triângulo é: {perimetroy}");


// double areax = Math.Sqrt((perimetrox / 2) * ((perimetrox / 2) - triagulo1) * ((perimetrox / 2) - triagulo2) * ((perimetrox / 2) - triagulo3));
// double areay = Math.Sqrt((perimetroy / 2) * ((perimetroy / 2) - triagulo4) * ((perimetroy / 2) - triagulo5) * ((perimetroy / 2) - triagulo6));

// if (areax > areay)
// {
//     Console.WriteLine("Maior área X: ");
// }
// else
// {
//     Console.WriteLine("Maior área Y: ");
// }


/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////




// Triangulo trianguloX = new Triangulo();
// Triangulo trianguloY = new Triangulo();

// Console.WriteLine("Digite a medidas do triângulo X:");
// trianguloX.Lado1 = double.Parse(Console.ReadLine()!);
// trianguloX.Lado2 = double.Parse(Console.ReadLine()!);
// trianguloX.Lado3 = double.Parse(Console.ReadLine()!);

// Console.WriteLine("Digite a medidas do triângulo Y:");
// trianguloY.Lado1 = double.Parse(Console.ReadLine()!);
// trianguloY.Lado2 = double.Parse(Console.ReadLine()!);
// trianguloY.Lado3 = double.Parse(Console.ReadLine()!);

// double areaX = trianguloX.CalcularArea();
// double areaY = trianguloY.CalcularArea();

// Console.WriteLine($"Área do triângulo X: {areaX}");
// Console.WriteLine($"Área do triângulo Y: {areaY}");

// if (areaX > areaY)
// {
//     Console.WriteLine("Maior área X: " + areaX);
// }
// else
// {
//     Console.WriteLine("Maior área Y: " + areaY);
// }

/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

// Produto produto1 = new Produto();
// Produto produto2 = new Produto();
// Produto produto3 = new Produto();

// produto1.Nome = "Produto 1";
// produto1.Preco = 0;
// produto1.Quantidade = 0;

// produto2.Nome = "Produto 2";
// produto2.Preco = 0;
// produto2.Quantidade = 0;

// produto3.Nome = "Produto 3";
// produto3.Preco = 0;
// produto3.Quantidade = 0;


// //-- Produto 1 --//
// Console.WriteLine("Digite o Nome do Produto 1");
// produto1.Nome = Console.ReadLine()!;

// Console.WriteLine("Digite o Preço do Produto 1");
// produto1.Preco = double.Parse(Console.ReadLine()!);

// Console.WriteLine("Digite a Quantidade do Produto 1");
// produto1.Quantidade = int.Parse(Console.ReadLine()!);

// //-- Produto 2 --//
// Console.WriteLine("Digite o Nome do Produto 2");
// produto2.Nome = Console.ReadLine()!;

// Console.WriteLine("Digite o Preço do Produto 2");
// produto2.Preco = double.Parse(Console.ReadLine()!);

// Console.WriteLine("Digite a Quantidade do Produto 2");
// produto2.Quantidade = int.Parse(Console.ReadLine()!);

// //-- Produto 3 --//
// Console.WriteLine("Digite o Nome do Produto 3");
// produto3.Nome = Console.ReadLine()!;

// Console.WriteLine("Digite o Preço do Produto 3");
// produto3.Preco = double.Parse(Console.ReadLine()!);

// Console.WriteLine("Digite a Quantidade do Produto 3");
// produto3.Quantidade = int.Parse(Console.ReadLine()!);

// ////// ---------- //////'   
// Console.WriteLine("Deseja ver o valor total de qual produto? (1, 2 ou 3)");
// string resposta = Console.ReadLine()!;

// Produto produtoSelecionado;

// if (resposta == "1")
// {
//     produtoSelecionado = produto1;
// }
// else if (resposta == "2")
// {
//     produtoSelecionado = produto2;
// }
// else
// {
//     produtoSelecionado = produto3;
// }

// Console.WriteLine($"O valor total do {produtoSelecionado.Nome} é: {produtoSelecionado.CalcularValorTotal()}");

// Console.WriteLine("Deseja adicionar ao estoque ou remover? (add/rem) ou (n)");
// string resposta1 = Console.ReadLine()!;

// if (resposta1 == "add")
// {
//     Console.WriteLine("Digite a quantidade a ser adicionada:");
//     int quantidade = int.Parse(Console.ReadLine()!);

//     produtoSelecionado.AdicionarEstoque(quantidade);

//     Console.WriteLine("Estoque atualizado: " + produtoSelecionado.Quantidade);
//     Console.WriteLine("Novo valor total: " + produtoSelecionado.CalcularValorTotal());
// }
// else if (resposta1 == "rem")
// {
//     Console.WriteLine("Digite a quantidade a ser removida:");
//     int quantidade = int.Parse(Console.ReadLine()!);

//     produtoSelecionado.RemoverEstoque(quantidade);

//     Console.WriteLine("Estoque atualizado: " + produtoSelecionado.Quantidade);
//     Console.WriteLine("Novo valor total: " + produtoSelecionado.CalcularValorTotal());
// }
// else if (resposta1 == "n")
// {
//     Console.WriteLine("Operação cancelada.");
// }
// else
// {
//     Console.WriteLine("Resposta inválida.");
// }

/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

// Pessoa pessoa = new Pessoa();

// Console.WriteLine("Digite o nome da pessoa:");
// pessoa.Nome = Console.ReadLine()!;

// Console.WriteLine("Digite a idade da pessoa:");
// pessoa.Idade = int.Parse(Console.ReadLine()!);

// pessoa.apresentar();

/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

// ContaCorrente conta = new ContaCorrente();


// Console.WriteLine("Digite o número da conta:");
// conta.Numero = int.Parse(Console.ReadLine()!);

// Console.WriteLine("Digite o saldo da conta:");
// decimal saldoInicial = decimal.Parse(Console.ReadLine()!);
// conta.Depositar(saldoInicial);

// Console.WriteLine("Deseja realizar um depósito ou saque? (dep/sac) ou (n)");
// string resposta = Console.ReadLine()!;

// if (resposta == "dep")
// {
//     Console.WriteLine("Digite o valor a ser depositado:");
//     decimal valor = decimal.Parse(Console.ReadLine()!);
//     conta.Depositar(valor);
//     Console.WriteLine("Depósito realizado com sucesso.");
// }
// else if (resposta == "sac")
// {
//     Console.WriteLine("Digite o valor a ser sacado:");
//     decimal valor = decimal.Parse(Console.ReadLine()!);
//     conta.Sacar(valor);
//     Console.WriteLine("Saque realizado com sucesso.");
// }
// else
// {
//     Console.WriteLine("Operação cancelada.");
// }

// conta.apresentar();

// ==================================================================================================================================================== //
// ==================================================================================================================================================== //


// ## 1. Classe Celular

// Crie uma classe **Celular** com os atributos:

// * Marca
// * Modelo
// * Bateria

// Crie métodos:

// * Ligar()
// * Carregar()
// * MostrarStatus()

// ---
// ## 2. Classe Filme

// Crie uma classe **Filme** com:

// * Título
// * Gênero
// * Duração

// Crie métodos:

// * ExibirInformacoes()
// * IniciarFilme()

// ---
// ## 3. Classe Jogo

// Crie uma classe **Jogo** com:

// * Nome
// * Plataforma
// * Pontuacao

// Crie métodos:

// * Jogar()
// * SalvarProgresso()
// * MostrarPontuacao()

// ---
// ## 4. Classe Carro

// Crie uma classe **Carro** com:

// * Marca
// * Modelo
// * VelocidadeAtual

// Crie métodos:

// * Acelerar()
// * Frear()
// * ExibirVelocidade()

// ---
// ## 5. Classe Aluno

// Crie uma classe **Aluno** com:

// * Nome
// * Nota1
// * Nota2

// Crie método para:

// * Calcular média
// * Verificar se aprovado (média >= 7)

// ---
// ## 6. Classe Retangulo

// Crie uma classe **Retangulo** com:

// * Base
// * Altura

// Crie métodos:

// * CalcularÁrea()
// * CalcularPerímetro()

// ---
// ## 7. Classe Funcionario

// Crie uma classe **Funcionario** com:

// * Nome
// * Salário

// Crie método para:

// * Aumentar salário em porcentagem
// * Exibir dados

// ---
// ## 8. Classe Livro

// Crie uma classe **Livro** com:

// * Título
// * Autor
// * Disponivel (true/false)

// Crie métodos:

// * Emprestar livro
// * Devolver livro

// ---
// ## 9. Classe Animal

// Crie uma classe **Animal** com:

// * Nome
// * Espécie

// Crie método:

// * EmitirSom()

// (Exemplo: Cachorro = Au Au, Gato = Miau)

// ---
// ## 10. Classe Pedido

// Crie uma classe **Pedido** com:

// * Número
// * Produto
// * Quantidade
// * PreçoUnitario

// Crie método:

// * CalcularTotal()

// --
// TESTE
// Crie uma classe **SistemaLoja** que permita cadastrar vários produtos em uma lista e mostrar todos eles.
// ---

// ==================================================================================================================================================== //
// ==================================================================================================================================================== //

/// --- Exercicio 1 --- ///

// Celular celular = new Celular();

// Console.WriteLine("Digite a marca do celular:");
// celular.Marca = Console.ReadLine()!;

// Console.WriteLine("Digite o modelo do celular:");
// celular.Modelo = Console.ReadLine()!;

// Console.WriteLine("Digite o nível da bateria do celular: \n");
// celular.Bateria = double.Parse(Console.ReadLine()!);

// celular.Apresentar();
// celular.Ligar();
// celular.MostrarStatus();

/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

/// --- Exercicio 2 --- ///

// Filme filme = new Filme();

// Console.WriteLine("Digite o título do filme:");
// filme.Titulo = Console.ReadLine()!;

// Console.WriteLine("Digite o gênero do filme:");
// filme.Genero = Console.ReadLine()!;

// Console.WriteLine("Digite a duração do filme (em minutos):");
// filme.Duracao = int.Parse(Console.ReadLine()!);

// filme.ExibirInformacoes();
// filme.IniciarFilme();

/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

/// --- Exercicio 3 --- ///

// Jogo jogo = new Jogo();

// Console.WriteLine("Digite o nome do jogo:");
// jogo.Nome = Console.ReadLine()!;

// Console.WriteLine("Digite a plataforma do jogo:");
// jogo.Plataforma = Console.ReadLine()!;

// Console.WriteLine("Digite a pontuação do jogo:");
// jogo.Pontuacao = double.Parse(Console.ReadLine()!);

// jogo.Jogar();
// jogo.SalvarProgresso();
// jogo.MostrarPontuacao();

//////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

/// --- Exercicio 4 --- ///

// Carro carro = new Carro();
// Console.WriteLine("Digite a marca do carro:");
// carro.Marca = Console.ReadLine()!;

// Console.WriteLine("Digite o modelo do carro:");
// carro.Modelo = Console.ReadLine()!;

// Console.WriteLine("Digite a velocidade do carro:");
// carro.Velocidade = double.Parse(Console.ReadLine()!);

// carro.ExibirVelocidade();

//////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

/// --- Exercicio 5 --- ///

// Aluno aluno = new Aluno();
// Console.WriteLine("Digite o nome do aluno:");
// aluno.Nome = Console.ReadLine()!;  

// Console.WriteLine("Digite a nota 1 do aluno:");
// aluno.Nota1 = double.Parse(Console.ReadLine()!);

// Console.WriteLine("Digite a nota 2 do aluno:");
// aluno.Nota2 = double.Parse(Console.ReadLine()!);

// double media = aluno.CalcularMedia();
// string resultado = aluno.VerificarAprovacao();

// Console.WriteLine($"Média: {media}");
// Console.WriteLine($"Resultado: {resultado}");

//////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

/// --- Exercicio 6 --- ///

// Retangulo retangulo = new Retangulo();

// Console.WriteLine("Digite a base do retângulo:");
// retangulo.Base = double.Parse(Console.ReadLine()!);

// Console.WriteLine("Digite a altura do retângulo:");
// retangulo.Altura = double.Parse(Console.ReadLine()!);

// double area = retangulo.CalcularArea();
// double perimetro = retangulo.CalcularPerimetro();

// Console.WriteLine($"Área: {area}");
// Console.WriteLine($"Perímetro: {perimetro}");

//////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

/// --- Exercicio 7 --- ///

// Funcionario funcionario = new Funcionario();

// Console.WriteLine("Digite o nome do funcionário:");
// funcionario.Nome = Console.ReadLine()!;

// Console.WriteLine("Digite o salário do funcionário:");
// funcionario.Salario = double.Parse(Console.ReadLine()!);

// Console.WriteLine("Digite o percentual de aumento salarial:");
// double percentual = double.Parse(Console.ReadLine()!);

// double novoSalario = funcionario.Salarioporcentagem(percentual);
// Console.WriteLine($"Novo salário: {novoSalario:C}");

// funcionario.ExibirDados();

//////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

/// --- Exercicio 8 --- ///

// Livro livro = new Livro();

// Console.WriteLine("Digite o título do livro:");
// livro.Titulo = Console.ReadLine()!;

// Console.WriteLine("Digite o autor do livro:");
// livro.Autor = Console.ReadLine()!;

// int opcao = 0;
// switch (opcao)
// {
//     case 1:
//         livro.Emprestar();
//         break;
//     case 2:
//         livro.Devolver();
//         break;
//     default:
//         Console.WriteLine("Opção inválida.");
//         break;
// }

// livro.ExibirDados();

//////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

/// --- Exercicio 9 --- ///

// Animal animal = new Animal();

// Console.WriteLine("Digite o nome do animal:");
// animal.Nome = Console.ReadLine()!;

// Console.WriteLine("Digite a espécie do animal:");
// animal.Especie = Console.ReadLine()!;

// animal.AnimalSom();
// animal.EmitirSom();

//////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

/// --- Exercicio 10 --- ///

// Pedido pedido = new Pedido();

// Console.WriteLine("Digite a descrição do pedido:");
// pedido.Descricao = Console.ReadLine()!;

// Console.WriteLine("Digite a quantidade do pedido:");
// pedido.Quantidade = int.Parse(Console.ReadLine()!);

// Console.WriteLine("Digite o preço unitário do pedido:");
// pedido.PrecoUnitario = double.Parse(Console.ReadLine()!);

// double valorTotal = pedido.CalcularValorTotal();
// Console.WriteLine($"Valor total do pedido: {valorTotal:C}");

//////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

/// --- Exercicio TESTE --- ///

// SistemaLoja sistemaLoja = new SistemaLoja();

// sistemaLoja.NomeLoja = "Loja Tech";

// Console.Write("Quantos produtos deseja cadastrar? ");
// int numeros = int.Parse(Console.ReadLine()!);

// for (int i = 0; i < numeros; i++)
// {
//     aula_13_05.Models.Produto produto = new aula_13_05.Models.Produto();

//     Console.WriteLine($"\nProduto {i + 1}");

//     Console.Write("Nome: ");
//     produto.Nome = Console.ReadLine()!;

//     Console.Write("Preço: ");
//     produto.Preco = double.Parse(Console.ReadLine()!);

//     Console.Write("Quantidade: ");
//     produto.Quantidade = int.Parse(Console.ReadLine()!);

//     sistemaLoja.CadastrarProduto(produto);
// }

// sistemaLoja.MostrarProdutos();

//////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
