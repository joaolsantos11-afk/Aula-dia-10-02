using aula_dia_10._02;

// Triangulo triangulo = new Triangulo();

// Console.WriteLine("Digite os lados do triângulo X:");
// Console.Write("Lado A: ");
// triangulo.LadoAx = int.Parse(Console.ReadLine());
// Console.Write("Lado B: ");      
// triangulo.LadoBx = int.Parse(Console.ReadLine());
// Console.Write("Lado C: ");
// triangulo.LadoCx = int.Parse(Console.ReadLine());

// Console.WriteLine("Digite os lados do triângulo Y:");
// Console.Write("Lado A: ");
// triangulo.LadoAy = int.Parse(Console.ReadLine());
// Console.Write("Lado B: ");
// triangulo.LadoBy = int.Parse(Console.ReadLine());
// Console.Write("Lado C: ");
// triangulo.LadoCy = int.Parse(Console.ReadLine());

// Console.WriteLine($"Área do triângulo 1: {triangulo.CalcularAreaX():F2}");
// Console.WriteLine($"Área do triângulo 2: {triangulo.CalcularAreaY():F2}");

// triangulo.VerificarMaior();

// List<Alunos> alunos = new List<Alunos>();
// int opcao;

// do
// {
//     Console.WriteLine("1 - Cadastrar aluno");
//     Console.WriteLine("2 - Listar alunos");
//     Console.WriteLine("3 - Editar aluno");
//     Console.WriteLine("4 - Remover aluno");
//     Console.Write("Opção: ");
//     opcao = int.Parse(Console.ReadLine());

//     switch (opcao)
//     {
//         case 1:
//     Alunos a = new Alunos();

//     Console.Write("CPF: ");
//     a.CPF = Console.ReadLine();

//     Console.Write("Nome: ");
//     a.Nome = Console.ReadLine();

//     Console.Write("Idade: ");
//     a.Idade = int.Parse(Console.ReadLine());

//     alunos.Add(a);
//     Console.WriteLine("Aluno cadastrado!");
//     break;

//         case 2:
//             foreach (var aluno in alunos)
//             {
//                 Console.WriteLine($"CPF: {aluno.CPF} | Nome: {aluno.Nome} | Idade: {aluno.Idade}");
//             }
//             break;


//         case 3:
//     Console.Write("Digite o CPF do aluno para editar: ");
//     string CPFEditar = Console.ReadLine();

//     Alunos alunoEditar = alunos.Find(a => a.CPF == CPFEditar);

//     if (alunoEditar != null)
//     {
//         Console.Write("Novo nome: ");
//         alunoEditar.Nome = Console.ReadLine();

//         Console.Write("Nova idade: ");
//         alunoEditar.Idade = int.Parse(Console.ReadLine());

//         Console.WriteLine("Aluno atualizado!");
//     }
//     else
//     {
//         Console.WriteLine("Aluno não encontrado.");
//     }
//     break;
        
//         case 4:
//     Console.Write("Digite o CPF do aluno que deseja remover: ");
//     string CPFRemover = Console.ReadLine();

//     int qtdRemovidos = alunos.RemoveAll(a => a.CPF == CPFRemover);

//     if (qtdRemovidos > 0)
//     {
//         Console.WriteLine("Aluno removido com sucesso!");
//     }
//     else
//     {
//         Console.WriteLine("Nenhum aluno encontrado com este CPF.");
//     }
//     break;
        
//             break;
//     }

// } while (opcao != 0);
