namespace Atividade;

class PessoaJuridica : Clientes
{
	public string cnpj { get; set; }
	public string ie { get; set; }

	public override void pagarImposto(float v)
	{
		this.valor = v;
		this.valor_imposto = this.valor * 20 / 100;
		this.total = this.valor + this.valor_imposto;
	}
}
