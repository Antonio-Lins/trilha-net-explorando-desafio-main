using System.Text;
using DesafioProjetoHospedagem.Models;

Console.OutputEncoding = Encoding.UTF8;

// Cria os hóspedes
List<Pessoa> hospedes = new List<Pessoa>()
{
    new Pessoa(nome: "Hóspede 1", sobrenome: "Silva"),
    new Pessoa(nome: "Hóspede 2", sobrenome: "Souza")
};

// Cria a suíte
Suite suite = new Suite(tipoSuite: "Premium", capacidade: 2, valorDiaria: 30);

// Cria a reserva passando os dias reservados
Reserva reserva = new Reserva(diasReservados: 10); // usei 12 para testar o desconto
reserva.CadastrarSuite(suite);
reserva.CadastrarHospedes(hospedes);


// Exibe a quantidade de hóspedes e o valor total da reserva
Console.WriteLine($"Hóspedes: {reserva.ObterQuantidadeHospedes()}");
Console.WriteLine($"Valor da reserva: {reserva.CalcularValorDiaria():C}");
