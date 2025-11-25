using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace hotel.Models
{
  public class Reserva
  {
  public List<Pessoa> Hospedes { get; set; }
  public Suite Suite { get; set; }
  public int DiasReservados { get; set; }
  public Reserva() { }
  public Reserva(int diasReservados)
  {
    DiasReservados = diasReservados;
  }
  public void CadastrarHospedes(List<Pessoa> hospedes)
  {
  
  // TODO: Verificar se a capacidade é maior ou igual ao número de hóspedes sendo recebido
  // *IMPLEMENTADO*
    if (Suite != null && hospedes.Count <= Suite.Capacidade)
    {
      Hospedes = hospedes;
    }
    else
    {
    // TODO: Retornar uma exception caso a capacidade seja menor que o número de hóspedes recebido
    // *IMPLEMENTADO*
    throw new Exception("Número de hóspedes maior que a capacidade da suíte.");
    }
  }
  
  public void CadastrarSuite(Suite suite)
  {
    Suite = suite;
  }

  public int ObterQuantidadeHospedes()
  {
  // TODO: Retorna a quantidade de hóspedes (propriedade Hospedes)
  // *IMPLEMENTADO*
  return Hospedes != null ? Hospedes.Count : 0;
  }

  public decimal CalcularValorDiaria()
  {
  // TODO: Retorna o valor da diária
  // Cálculo: DiasReservados X Suite.ValorDiaria
  // *IMPLEMENTADO*
  if(Suite == null)
  {
    throw new Exception("Nenhuma suíte cadastrada para a reserva.");
  }

  decimal valor = DiasReservados * Suite.ValorDiaria;
  // Regra: Caso os dias reservados forem maior ou igual a 10, conceder um desconto de 10%
  // *IMPLEMENTE AQUI*
  
  if(DiasReservados >= 10)
  {
    valor *= 0.9m;
  }
  return valor;
  }
  }
}