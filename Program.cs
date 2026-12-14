using System;

namespace Atividade;

class Program
{
	static void Main(string[] args)
	{
		Console.WriteLine("Informar Nome");
		string var_nome = Console.ReadLine();

		Console.WriteLine("Informar Endereço");
		string var_endereco = Console.ReadLine();

		string var_tipo;
		do
		{
			Console.WriteLine("Pessoa Física (f) ou Jurídica (j) ?");
			var_tipo = Console.ReadLine().Trim().ToLower();
		} 
		while (var_tipo != "f" && var_tipo != "j");

		Clientes cliente;
		string titulo;
		string dado_identificacao_1;
		string dado_identificacao_2;

		if (var_tipo == "f")
		{
			PessoaFisica pessoa_fisica = new PessoaFisica();
			pessoa_fisica.nome = var_nome;
			pessoa_fisica.endereco = var_endereco;

			Console.WriteLine("Informar CPF:");
			pessoa_fisica.cpf = Console.ReadLine();
			Console.WriteLine("Informar RG:");
			pessoa_fisica.rg = Console.ReadLine();

			cliente = pessoa_fisica;
			titulo = "Pessoa Física";
			dado_identificacao_1 = "CPF ...........: " + pessoa_fisica.cpf;
			dado_identificacao_2 = "RG ............: " + pessoa_fisica.rg;
		}
		else
		{
			PessoaJuridica pessoa_juridica = new PessoaJuridica();
			pessoa_juridica.nome = var_nome;
			pessoa_juridica.endereco = var_endereco;

			Console.WriteLine("Informar CNPJ:");
			pessoa_juridica.cnpj = Console.ReadLine();
			Console.WriteLine("Informar IE:");
			pessoa_juridica.ie = Console.ReadLine();

			cliente = pessoa_juridica;
			titulo = "Pessoa Jurídica";
			dado_identificacao_1 = "CNPJ ..........: " + pessoa_juridica.cnpj;
			dado_identificacao_2 = "IE ............: " + pessoa_juridica.ie;
		}

		Console.WriteLine("Informar Valor de Compra:");
		float val_pag = float.Parse(Console.ReadLine());

		cliente.pagarImposto(val_pag);

		Console.WriteLine($"-------- {titulo} ---------");
		Console.WriteLine("Nome ..........: " + cliente.nome);
		Console.WriteLine("Endereço ......: " + cliente.endereco);
		Console.WriteLine(dado_identificacao_1);
		Console.WriteLine(dado_identificacao_2);
		Console.WriteLine("Valor de Compra: " + cliente.valor.ToString("C"));
		Console.WriteLine("Imposto .......: " + cliente.valor_imposto.ToString("C"));
		Console.WriteLine("Total a Pagar : " + cliente.total.ToString("C"));
	}
}
