Console.WriteLine("Digite o nome do evento: ");
string nomeEvento = Console.ReadLine(); 

List<string> listaConvidados = new List<string>();

string nomeConvidado = "";

while (nomeConvidado.ToLower() != "sair")
{
    Console.WriteLine($"Digite o nome do convidado(ou digite 'sair' para encerrar): ");
    nomeConvidado = Console.ReadLine();

if (nomeConvidado.ToLower() != "sair")
    {
    listaConvidados.Add(nomeConvidado);
    }
}
Console.WriteLine($"Lista de convidados do Evento: {nomeEvento}   ");
for (int i = 0; i < listaConvidados.Count; i ++)
{
    Console.WriteLine($"Convidado [{i +1}]: {listaConvidados[i]}  ");
    
}
