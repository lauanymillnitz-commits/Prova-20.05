using Prova;

//1
//  Aluno aluno = new Aluno();

//  aluno.Nome = "lauany";
//  aluno.Idade = 18;
//  aluno.Nota = 8;

//  Professor professor =new Professor ();
//  professor.Nome = "thiago";
//  professor.Idade = 50;
//  professor.Salario = 5000;

//  Diretor diretor = new Diretor ();
// diretor.Nome = "flexa";
// diretor.Idade = 54;
// diretor.Salario = 8000;

//  aluno.Apresentar();
//  professor.Apresentar();
//   diretor.Apresentar();


//2
// Gerente gerente = new Gerente();
// gerente.Nome = "Ana";
// gerente.Salario = 5000;

// Desenvolvedor desenvolvedor = new Desenvolvedor();
// desenvolvedor.Nome = "Carlos";
// desenvolvedor.Salario = 3000;

// Estagiario estagiario = new Estagiario();
// estagiario.Nome = "Lia";
// estagiario.Salario = 1000;

// Console.WriteLine(gerente.Nome + " Bonus: " + gerente.CalcularBonus());
// Console.WriteLine(desenvolvedor.Nome + " Bonus: " + desenvolvedor.CalcularBonus());
// Console.WriteLine(estagiario.Nome + " Bonus: " + estagiario.CalcularBonus());



//3
// ContaCorrente contacorrente = new ContaCorrente();
// contacorrente.Numero = 1;
// contacorrente.Titular = "Lauany";
// contacorrente.TaxaSaque = 5;
// contacorrente.Depositar(1000);
// Console.WriteLine("Saldo Conta Corrente: " + contacorrente.Saldo);
// contacorrente.Sacar(100);
// Console.WriteLine("Saldo após saque: " + contacorrente.Saldo);

// ContaPoupanca contapoupanca = new ContaPoupanca();
// contapoupanca.Numero = 2;
// contapoupanca.Titular = "Thiago";
// contapoupanca.RendimentoMensal = 0.10;

// contapoupanca.Depositar(2000);
// Console.WriteLine("\nSaldo Poupança: " + contapoupanca.Saldo);
// contapoupanca.AplicarRendimento();
// Console.WriteLine("Saldo após rendimento: " + contapoupanca.Saldo);



//4
// Guerreira guerreira = new Guerreira();
// guerreira.Nome = "Athena";
// guerreira.Vida = 100;
// guerreira.Ataque = 50;
// guerreira.espada = "Ferro";
// Console.WriteLine("O nome da guerreira é " + guerreira.Nome);
// Console.WriteLine("A vida dela é " + guerreira.Vida);
// Console.WriteLine("O ataque dela é " + guerreira.Ataque);
// Console.WriteLine("A espada dela é " + guerreira.espada);


// Mago mago = new Mago();
// mago.Nome = "Aurora";
// mago.Vida = 80;
// mago.Ataque = 70;
// mago.mana = 100;
// Console.WriteLine("\nO nome da maga é " + mago.Nome);
// Console.WriteLine("A vida dela é " + mago.Vida);
// Console.WriteLine("O ataque dela é " + mago.Ataque);
// Console.WriteLine("A mana dela é " + mago.mana);


// Arqueira arqueira = new Arqueira();
// arqueira.Nome = "Luna";
// arqueira.Vida = 90;
// arqueira.Ataque = 60;
// arqueira.flechas = 30;
// Console.WriteLine("\nO nome da arqueira é " + arqueira.Nome);
// Console.WriteLine("A vida dela é " + arqueira.Vida);
// Console.WriteLine("O ataque dela é " + arqueira.Ataque);
// Console.WriteLine("A quantidade de flechas é " + arqueira.flechas);



//5
// PedidoNormal pedidoNormal = new PedidoNormal();
// pedidoNormal.valorTotal = 100;
// Console.WriteLine("Pedido normal");
// Console.WriteLine("Valor do pedido: " + pedidoNormal.valorTotal);
// Console.WriteLine("Valor da entrega: " + pedidoNormal.CalcularEntrega());

// PedidoExpresso pedidoExpresso = new PedidoExpresso();
// pedidoExpresso.valorTotal = 200;
// Console.WriteLine("\nPedido expresso");
// Console.WriteLine("Valor do pedido: " + pedidoExpresso.valorTotal);
// Console.WriteLine("Valor da entrega: " + pedidoExpresso.CalcularEntrega());

// PedidoInternacional pedidoInternacional = new PedidoInternacional();
// pedidoInternacional.valorTotal = 500;
// Console.WriteLine("\nPedido internacional");
// Console.WriteLine("Valor do pedido: " + pedidoInternacional.valorTotal);
// Console.WriteLine("Valor da entrega: " + pedidoInternacional.CalcularEntrega());